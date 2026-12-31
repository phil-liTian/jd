using Raven.Rpc.IContractModel;
using System;

namespace Mc.Custom.ClientApp.Service.ContractModel.MallCard
{
    /// <summary>
    /// 用户注销发布订阅Param
    /// </summary>
    public class MQUserLoginOffRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public string MallType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public MQUserLoginOffModel Data { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return string.Format("MallID:{0},UserID:{1}", Data?.MallID, Data?.UserID);
        }
    }

    /// <summary>
    /// 用户注销发布订阅Model
    /// </summary>
    public class MQUserLoginOffModel
    {
        /// <summary>
        /// 项目ID
        /// </summary>
        public long ProjectType { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 注销类型
        /// </summary>
        public Mc.ClientUser.Enum.UserLoginOffType LoginOffType { get; set; }
        /// <summary>
        /// 注销方式
        /// </summary>
        public Mc.ClientUser.Enum.UserLoginOffWays LoginOffWays { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
        /// <summary>
        /// 注销时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 会员ID
        /// </summary>
        public long MallCardID { get; set; }
        /// <summary>
        /// 会员卡上外部ID
        /// </summary>
        public string MallCardRefID { get; set; }
        /// <summary>
        /// 会员卡卡号
        /// </summary>
        public string MallCardNo { get; set; }
    }
}
