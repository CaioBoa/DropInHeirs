using System;
using System.Collections.Generic;
using Unity.Netcode;
using Autobattler2D.Core;
using UnityEngine;

namespace Autobattler2D.Net
{
    public static class NetSerialization
    {
        private static readonly StatType[] TooltipStats =
        {
            StatType.Attack,
            StatType.Defense,
            StatType.CriticalChance,
            StatType.CriticalDamage,
            StatType.Effectiveness,
            StatType.EffectResistance,
            StatType.Speed,
            StatType.LifeSteal,
            StatType.Penetration,
            StatType.EnergyRegeneration,
            StatType.Accuracy,
            StatType.Dodge
        };

        public static void WriteBoardState(ref FastBufferWriter writer, BoardState state)
        {
            writer.WriteValueSafe(state.Round);

            for (int i = 0; i < BoardState.CellCount; i++)
            {
                var unit = state.LeftBoard[i];
                bool hasUnit = unit != null;
                writer.WriteValueSafe(hasUnit);
                if (hasUnit)
                    WriteUnit(ref writer, unit);
            }

            for (int i = 0; i < BoardState.CellCount; i++)
            {
                var unit = state.RightBoard[i];
                bool hasUnit = unit != null;
                writer.WriteValueSafe(hasUnit);
                if (hasUnit)
                    WriteUnit(ref writer, unit);
            }
        }

        public static BoardState ReadBoardState(ref FastBufferReader reader)
        {
            var state = new BoardState();

            reader.ReadValueSafe(out state.Round);

            for (int i = 0; i < BoardState.CellCount; i++)
            {
                reader.ReadValueSafe(out bool hasUnit);
                state.LeftBoard[i] = hasUnit ? ReadUnit(ref reader) : null;
            }

            for (int i = 0; i < BoardState.CellCount; i++)
            {
                reader.ReadValueSafe(out bool hasUnit);
                state.RightBoard[i] = hasUnit ? ReadUnit(ref reader) : null;
            }

            return state;
        }

        private static void WriteUnit(ref FastBufferWriter writer, UnitState unit)
        {
            writer.WriteValueSafe((byte)unit.Owner);
            writer.WriteValueSafe((byte)unit.ActorCell.Cell.Row);
            writer.WriteValueSafe((byte)unit.ActorCell.Cell.Col);

            writer.WriteValueSafe(unit.ActorCell.UnitTypeKey ?? string.Empty);
            writer.WriteValueSafe(unit.Id ?? string.Empty);

            WriteStatPair(ref writer, unit, StatType.HP, sendMax: true);
            WriteStatPair(ref writer, unit, StatType.Energy, sendMax: true);
            WriteStatPair(ref writer, unit, StatType.Readiness, sendMax: true);
            WriteStatPair(ref writer, unit, StatType.Speed, sendMax: false);

            var activeStatuses = unit.Status?.Active;
            ushort statusCount = (ushort)(activeStatuses?.Count ?? 0);
            writer.WriteValueSafe(statusCount);

            if (statusCount > 0)
            {
                for (int i = 0; i < statusCount; i++)
                {
                    var inst = activeStatuses[i];
                    string statusId = inst?.Def != null ? inst.Def.Id : string.Empty;
                    writer.WriteValueSafe(statusId ?? string.Empty);
                    writer.WriteValueSafe(inst?.Stacks ?? 0);
                    writer.WriteValueSafe(inst?.RemainingTurns ?? 0);
                    writer.WriteValueSafe(inst?.Power ?? 0f);
                }
            }

            writer.WriteValueSafe((byte)TooltipStats.Length);
            for (int i = 0; i < TooltipStats.Length; i++)
            {
                var stat = TooltipStats[i];
                writer.WriteValueSafe((byte)stat);
                float current = (float)unit.Stats.GetCurrent(stat);
                writer.WriteValueSafe(current);
                float max = (float)unit.Stats.GetMax(stat);
                writer.WriteValueSafe(float.IsPositiveInfinity(max) ? -1f : max);
            }
        }

        private static UnitState ReadUnit(ref FastBufferReader reader)
        {
            reader.ReadValueSafe(out byte ownerB);
            reader.ReadValueSafe(out byte rowB);
            reader.ReadValueSafe(out byte colB);

            reader.ReadValueSafe(out string unitTypeKey);
            reader.ReadValueSafe(out string id);

            var u = new UnitState
            {
                Id = id,
                Owner = (Seat)ownerB,
                ActorCell = new ActorCell(rowB, colB, unitTypeKey),
            };

            ReadStatPair(ref reader, u, StatType.HP, sendMax: true);
            ReadStatPair(ref reader, u, StatType.Energy, sendMax: true);
            ReadStatPair(ref reader, u, StatType.Readiness, sendMax: true);
            ReadStatPair(ref reader, u, StatType.Speed, sendMax: false);

            reader.ReadValueSafe(out ushort statusCount);
            if (statusCount > 0)
            {
                var snapshots = new List<StatusManager.Snapshot>(statusCount);
                for (int i = 0; i < statusCount; i++)
                {
                    reader.ReadValueSafe(out string statusId);
                    reader.ReadValueSafe(out int stacks);
                    reader.ReadValueSafe(out int remainingTurns);
                    reader.ReadValueSafe(out float power);

                    var def = StatusRegistry.Resolve(statusId);
                    snapshots.Add(new StatusManager.Snapshot(def, stacks, remainingTurns, power));
                }

                u.Status ??= new StatusManager();
                u.Status.ReplaceWithSnapshots(u, snapshots);
            }
            else
            {
                u.Status ??= new StatusManager();
                u.Status.ReplaceWithSnapshots(u, null);
            }

            reader.ReadValueSafe(out byte statCount);
            for (int i = 0; i < statCount; i++)
            {
                reader.ReadValueSafe(out byte statByte);
                reader.ReadValueSafe(out float current);
                reader.ReadValueSafe(out float max);

                var statType = (StatType)statByte;
                float resolvedMax = max < 0f ? float.PositiveInfinity : max;
                u.Stats.SetFromNetwork(statType, current, resolvedMax);
            }

            return u;
        }

        private static void WriteStatPair(ref FastBufferWriter writer, UnitState u, StatType t, bool sendMax)
        {
            var cur = Mathf.RoundToInt((float)u.Stats.GetCurrent(t));
            writer.WriteValueSafe(cur);

            if (sendMax)
            {
                var max = Mathf.RoundToInt((float)u.Stats.GetMax(t));
                writer.WriteValueSafe(max);
            }
        }

        private static void ReadStatPair(ref FastBufferReader reader, UnitState u, StatType t, bool sendMax)
        {
            reader.ReadValueSafe(out int cur);

            float max = float.PositiveInfinity;
            if (sendMax)
            {
                reader.ReadValueSafe(out int maxInt);
                max = maxInt;
            }

            u.Stats.SetFromNetwork(t, cur, max);
        }
    }
}


