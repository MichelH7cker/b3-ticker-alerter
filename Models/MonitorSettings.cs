namespace B3Monitor.Models {
    public class MonitorSettings {
        public string Ticker { get; set; } = string.Empty;
        public decimal SellPrice { get; set; }
        public decimal BuyPrice { get; set; }
        public MonitorState CurrentState { get; set; } = MonitorState.None;
    }
}
