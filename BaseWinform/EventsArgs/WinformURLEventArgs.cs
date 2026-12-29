namespace BaseWinform.EventsArgs
{
    public class WinformURLEventArgs : EventArgs
    {
        public string WinformURL { get; set; } = string.Empty;
        public bool Annuler { get; set; } = false;  
    }
}
