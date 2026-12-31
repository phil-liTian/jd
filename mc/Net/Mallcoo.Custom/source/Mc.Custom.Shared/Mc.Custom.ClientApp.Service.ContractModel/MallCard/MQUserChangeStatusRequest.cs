using Raven.Rpc.IContractModel;
using System;

namespace Mc.Custom.ClientApp.Service.ContractModel.MallCard
{
    /// <summary>
    /// 用户冻结解冻发布订阅Request
    /// </summary>
    public class MQUserChangeStatusRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public string MallType { get; set; }
        /// <summary>
        /// 消息体
        /// </summary>
        public MQUserChangeStatusModel Data { get; set; }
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
    /// 
    /// </summary>
    public class MQUserChangeStatusModel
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
        /// 状态（冻结/解冻状态）
        /// </summary>
        public Mc.Mall.Enum.Status UpdateStatus { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 冻结/解冻时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 操作人ID
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Updator { get; set; }
    }
}
