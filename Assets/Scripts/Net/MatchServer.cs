using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using Unity.Collections;
using Autobattler2D.Core;
using Autobattler2D.Logic;
using Unity.VisualScripting;

namespace Autobattler2D.Net
{
    /// <summary>
    /// Servidor autoritativo do combate com DOIS tabuleiros 3×3 (um por assento).
    /// Usa TurnOrder e CombatRules (modulares) para decidir e executar turnos.
    /// Envia snapshot já na PERSPECTIVA do cliente (meu board à esquerda).
    ///
    /// NOVO: só inicia o loop principal quando 'minimumPlayers' clientes
    /// sinalizam "ClientReady". Cada cliente que fica pronto recebe um snapshot
    /// inicial individual para já ver o tabuleiro antes do loop começar.
    /// </summary>
    public class MatchServer : NetworkBehaviour
    {
        [SerializeField] private UnitDataProvider mySOStatsProvider;
        [SerializeField] private StatusCatalog statusCatalog;
        [SerializeField] private int minimumPlayers = 1;

        private BoardState _state;
        private System.Random _rng;
        private Coroutine _loop;

        private readonly List<ReadinessAdvance> _readinessAdvances = new List<ReadinessAdvance>();

        // rastreia quem j� ficou pronto
        private readonly HashSet<ulong> _readyClients = new HashSet<ulong>();

        private const float ReadinessSecondsPerStep = 0.15f;
        private const float ReadinessMinDelay = 0.1f;
        private const float ReadinessMaxDelay = 1.5f;

        [SerializeField] private string leftPlayerNickname = "Faggotino";
        [SerializeField] private string rightPlayerNickname = "Gulivan";

        public override void OnNetworkSpawn()
        {
            if (!IsServer) return;

            StatusRegistry.Initialize(statusCatalog);

            _rng = new System.Random();
            _state = WorldFactory.CreateInitialBoard(mySOStatsProvider);

            // Handler para "client ready"
            NetworkManager.CustomMessagingManager.RegisterNamedMessageHandler(NetMessages.EvClientReady, OnClientReadyReceived);

            // Se desejar, considere o host pronto imediatamente (útil no modo Host)
            MarkClientReady(NetworkManager.ServerClientId);
            SendSnapshotTo(NetworkManager.ServerClientId);
            SendMatchInfoTo(NetworkManager.ServerClientId);

            // Também reage a desconexões para remover do conjunto de prontos
            NetworkManager.OnClientDisconnectCallback += OnClientDisconnected;
        }

        public override void OnNetworkDespawn()
        {
            if (!IsServer) return;

            NetworkManager.CustomMessagingManager.UnregisterNamedMessageHandler(NetMessages.EvClientReady);
            NetworkManager.OnClientDisconnectCallback -= OnClientDisconnected;
        }

        private void OnClientReadyReceived(ulong senderClientId, FastBufferReader reader)
        {
            MarkClientReady(senderClientId);
            SendSnapshotTo(senderClientId);
            SendMatchInfoTo(senderClientId);

            MaybeStartLoop();
        }

        private void MarkClientReady(ulong clientId)
        {
            if (_readyClients.Add(clientId))
            {
                Debug.Log($"[Server] Client {clientId} READY ({_readyClients.Count}/{minimumPlayers}).");
            }
        }

        private void OnClientDisconnected(ulong clientId)
        {
            if (_readyClients.Remove(clientId))
            {
                Debug.Log($"[Server] Client {clientId} DISCONNECTED. Ready now: {_readyClients.Count}/{minimumPlayers}.");
            }

            // Opcional: parar o loop caso caia abaixo do mínimo
            if (_readyClients.Count < minimumPlayers && _loop != null)
            {
                StopCoroutine(_loop);
                _loop = null;
                Debug.Log("[Server] Match loop paused due to insufficient ready players.");
            }
        }

        private void MaybeStartLoop()
        {
            if (_loop == null && _readyClients.Count >= minimumPlayers)
            {
                Debug.Log("[Server] All required players ready. Starting match loop.");
                _loop = StartCoroutine(MatchLoop());
            }
        }

        private IEnumerator MatchLoop()
        {
            ActivatePassives();
            yield return new WaitForSeconds(5.0f);
            
            while (true)
            {
                bool leftAlive = HasAlive(_state.LeftBoard);
                bool rightAlive = HasAlive(_state.RightBoard);
                if (!leftAlive || !rightAlive)
                {
                    var winner = leftAlive ? Seat.Left : Seat.Right;
                    SendMatchEnded(winner);
                    yield break;
                }

                // Próximo ator via TurnOrder (modular)
                float readinessSteps = TurnOrder.StepUntilNextActor(_state, _rng, _readinessAdvances, out Seat actorSeat, out int actorIndex);

                float readinessDuration = readinessSteps > 0f
                    ? Mathf.Clamp(readinessSteps * ReadinessSecondsPerStep, ReadinessMinDelay, ReadinessMaxDelay)
                    : 0f;

                SendReadinessAdvance(_readinessAdvances, readinessDuration);

                if (readinessDuration > 0f)
                    yield return new WaitForSeconds(readinessDuration);

                // Início do turno (seat + row/col do ator)
                var (ar, ac) = BoardState.CoordsOf(actorIndex);
                SendTurnStarted(actorSeat, ar, ac);
                
                // Executa o turno via CombatRules (modular)
                CombatRules.ExecuteTurn(
                    _state,
                    actorSeat,
                    actorIndex,
                    _rng,
                    out var action
                );
                SendActionResult(action, actorSeat, ar, ac);

                // Envia snapshot atualizado
                _state.Round++;
                SendSnapshot();
                yield return new WaitForSeconds(2f);
            }
        }

        private void ActivatePassives()
        {
            // copia os 18 slots
            UnitState[] all = new UnitState[BoardState.CellCount * 2];
            _state.LeftBoard.CopyTo(all, 0);
            _state.RightBoard.CopyTo(all, BoardState.CellCount);

            // ordena por SPD desc (se essa ordem for regra do game)
            System.Array.Sort(all, (a, b) =>
            {
                if (a == null && b == null) return 0;
                if (a == null) return 1;
                if (b == null) return -1;
                return b.Stats.GetCurrent(StatType.Speed)
                        .CompareTo(a.Stats.GetCurrent(StatType.Speed));
            });

            // dispara OnBattleStart de cada passiva
            foreach (var unit in all)
            {
                if (unit == null) continue;

                unit.Skills?.Passive?.OnBattleStart(
                    unit,
                    Allies(unit),
                    Enemies(unit)
                );

                unit.Skills?.Base?.OnBattleStart(
                    unit,
                    Allies(unit),
                    Enemies(unit)
                );

                unit.Skills?.Supreme?.OnBattleStart(
                    unit,
                    Allies(unit),
                    Enemies(unit)
                );
            }
        }

        private UnitState[] Allies(UnitState u)
            => u.Owner == Seat.Left ? _state.LeftBoard : _state.RightBoard;

        private UnitState[] Enemies(UnitState u)
            => u.Owner == Seat.Left ? _state.RightBoard : _state.LeftBoard;

        // --- Utilitários locais ---

        private static bool HasAlive(UnitState[] board)
        {
            for (int i = 0; i < board.Length; i++)
            {
                var u = board[i];
                if (u != null && u.Alive) return true;
            }
            return false;
        }

        // --- Envio de mensagens (snapshot por perspectiva) ---

        private Seat SeatFor(ulong clientId)
        {
            return clientId == NetworkManager.ServerClientId ? Seat.Left : Seat.Right;
        }

        private void SendReadinessAdvance(IList<ReadinessAdvance> advances, float duration)
        {
            ushort count = (ushort)(advances?.Count ?? 0);

            foreach (var clientId in _readyClients)
            {
                var viewerSeat = SeatFor(clientId);
                using var writer = new FastBufferWriter(1024, Allocator.Temp);
                writer.WriteValueSafe(duration);
                writer.WriteValueSafe(count);

                if (advances != null)
                {
                    for (int i = 0; i < advances.Count; i++)
                    {
                        var adv = advances[i];
                        Seat seatToSend = adv.Seat;
                        if (viewerSeat == Seat.Right)
                            seatToSend = adv.Seat == Seat.Left ? Seat.Right : Seat.Left;

                        writer.WriteValueSafe((byte)seatToSend);
                        writer.WriteValueSafe((byte)adv.Index);
                        writer.WriteValueSafe(adv.UnitId ?? string.Empty);
                        writer.WriteValueSafe(adv.Start);
                        writer.WriteValueSafe(adv.End);
                    }
                }

                NetworkManager.CustomMessagingManager.SendNamedMessage(NetMessages.EvReadinessAdvance, clientId, writer, NetworkDelivery.ReliableSequenced);
            }
        }

        private void SendMatchInfoTo(ulong clientId)
        {
            var writer = new FastBufferWriter(256, Allocator.Temp);
            try
            {
                writer.WriteValueSafe(leftPlayerNickname ?? string.Empty);
                writer.WriteValueSafe(rightPlayerNickname ?? string.Empty);
                NetworkManager.CustomMessagingManager.SendNamedMessage(NetMessages.EvMatchInfo, clientId, writer, NetworkDelivery.ReliableSequenced);
            }
            finally
            {
                writer.Dispose();
            }
        }

        private void SendSnapshotTo(ulong clientId)
        {
            var viewerSeat  = SeatFor(clientId);
            var perspective = _state.PerspectiveFor(viewerSeat);

            var writer = new FastBufferWriter(16384, Allocator.Temp);
            try
            {
                NetSerialization.WriteBoardState(ref writer, perspective);
                NetworkManager.CustomMessagingManager.SendNamedMessage(NetMessages.EvStateSnapshot, clientId, writer, NetworkDelivery.ReliableFragmentedSequenced);
            }
            finally
            {
                writer.Dispose();
            }
        }

        private void SendSnapshot()
        {
            foreach (var clientId in _readyClients)
            {
                SendSnapshotTo(clientId);
            }
        }

        private void SendTurnStarted(Seat actorSeat, int actorRow, int actorCol)
        {
            var writer = new FastBufferWriter(16, Allocator.Temp);
            try
            {
                writer.WriteValueSafe((byte)actorSeat);
                writer.WriteValueSafe((byte)actorRow);
                writer.WriteValueSafe((byte)actorCol);

                foreach (var clientId in _readyClients)
                {
                    NetworkManager.CustomMessagingManager.SendNamedMessage(NetMessages.EvTurnStarted, clientId, writer);
                }
            }
            finally
            {
                writer.Dispose();
            }
        }

        private void SendActionResult(string action,
                                      Seat actorSeat, int actorRow, int actorCol)
        {
            var writer = new FastBufferWriter(64, Allocator.Temp);
            try
            {
                writer.WriteValueSafe(action ?? string.Empty);
                writer.WriteValueSafe((byte)actorSeat);
                writer.WriteValueSafe((byte)actorRow);
                writer.WriteValueSafe((byte)actorCol);

                foreach (var clientId in _readyClients)
                {
                    NetworkManager.CustomMessagingManager.SendNamedMessage(NetMessages.EvActionResult, clientId, writer);
                }
            }
            finally
            {
                writer.Dispose();
            }
        }

        private void SendMatchEnded(Seat winner)
        {
            var writer = new FastBufferWriter(8, Allocator.Temp);
            try
            {
                writer.WriteValueSafe((byte)winner);
                foreach (var clientId in _readyClients)
                {
                    NetworkManager.CustomMessagingManager.SendNamedMessage(NetMessages.EvMatchEnded, clientId, writer);
                }
            }
            finally
            {
                writer.Dispose();
            }
        }
    }
}






