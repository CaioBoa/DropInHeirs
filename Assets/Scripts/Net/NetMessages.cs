namespace Autobattler2D.Net
{
    /// <summary>
    /// Define os nomes das mensagens customizadas enviadas através do
    /// CustomMessagingManager do Netcode for GameObjects.  Utilizamos
    /// strings constantes para evitar erros de digitação.
    /// </summary>
    public static class NetMessages
    {
        public const string EvStateSnapshot = "EvStateSnapshot";
        public const string EvTurnStarted = "EvTurnStarted";
        public const string EvActionResult = "EvActionResult";
        public const string EvMatchEnded = "EvMatchEnded";
        public const string EvClientReady = "EvClientReady";
        public const string EvMatchInfo = "EvMatchInfo";
        public const string EvReadinessAdvance = "EvReadinessAdvance";
    }
}
