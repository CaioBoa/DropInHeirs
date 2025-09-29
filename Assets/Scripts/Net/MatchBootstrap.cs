using UnityEngine;
using Unity.Netcode;
using System;

namespace Autobattler2D.Net
{
    /// <summary>
    /// Componente simples para inicializar a rede.  Quando a cena inicia,
    /// se a flag StartAsHost estiver habilitada, a instância atual chamará
    /// StartHost() no NetworkManager.  Caso contrário, chamará
    /// StartClient() e tentará conectar ao host disponível na mesma LAN.
    /// </summary>
    public class MatchBootstrap : MonoBehaviour
    {
        [Tooltip("Se verdadeiro, esta instância inicia como Host; caso contrário, inicia como Client.")]
        public bool StartAsHost = true;

        private void Start()
        {
            if (StartAsHost)
            {
                NetworkManager.Singleton.StartHost();
            }
            else
            {
                NetworkManager.Singleton.StartClient();
            }
        }
    }
}