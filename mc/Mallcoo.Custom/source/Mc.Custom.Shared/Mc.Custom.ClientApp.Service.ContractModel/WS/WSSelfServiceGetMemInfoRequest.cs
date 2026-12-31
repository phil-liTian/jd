namespace Mc.Custom.ClientApp.Service.ContractModel.WS
{
    /// <summary>
    /// 
    /// </summary>
    public class WSSelfServiceGetMemInfoRequest : UserinfoRequest
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return MallID + " " + Mobile;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class WSSelfServiceGetMemInfoModel
    {
        /// <summary>
        /// 
        /// </summary>
        public bool IsBind { get; set; }
    }
}
