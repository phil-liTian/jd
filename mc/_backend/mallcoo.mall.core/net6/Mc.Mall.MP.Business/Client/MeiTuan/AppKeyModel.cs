namespace Mc.MeiTuan.ContractModel
{
    public class AppKeyModel
    {
        public long ID { get; set; }

        public long MallID { get; set; }

        public string PublicKey { get; set; }

        public string CallbackSession { get; set; }

        public string RefreshSession { get; set; }

        public int SessionStatus { get; set; }

        public Status Status { get; set; }

        public int RemainRefreshCount { get; set; }

        public string BID { get; set; }

        public bool IsExpired { get; set; }
    }
}