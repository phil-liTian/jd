using Mc.ClientUser.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.Custom.ClientApp.Service.ContractModel.LvJClique
{
    /// <summary>
    /// 
    /// </summary>
    public class GetUserInfoRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GetVipSalesTotalBonusRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public string CardNO { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},cardno:{CardNO}";
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class GetVipSalesTotalBonusResponse : ResponseModel<VipSalesTotalBonusModel>
    {

    }
    /// <summary>
    /// 
    /// </summary>
    public class VipSalesTotalBonusModel
    {
        public string vipcode { get; set; }

        public string totalbonus { get; set; }

        public string totalamount { get; set; }
        /// <summary>
        /// 保级金额
        /// </summary>
        public string keepamount { get; set; }
        /// <summary>
        /// 消费升级金额
        /// </summary>
        public string grandallamont { get; set; }
        /// <summary>
        /// 升级标准金额
        /// </summary>
        public string upgradeallamount { get; set; }

    }
    /// <summary>
    /// 
    /// </summary>
    public class GetUserInfoResponse : ResponseModel<UserInfoModel>
    {

    }
    /// <summary>
    /// 
    /// </summary>
    public class UserInfoModel
    {
        //public long MallID { get; set; }
        //public long UID { get; set; }
        public string RefID { get; set; }
        public CardLevel CardLevel { get; set; }
        public string CardTitle { get; set; }
        public double Bonus { get; set; }
        public string Mobile { get; set; }
        public string UserName { get; set; }
        public string CardNo { get; set; }
        public ClientUser.Enum.SyncState SyncState { get; set; }
    }
}
