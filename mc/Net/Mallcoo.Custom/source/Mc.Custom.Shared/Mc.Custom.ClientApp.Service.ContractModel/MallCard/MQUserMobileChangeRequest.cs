using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MallCard
{
    public class MQUserMobileChangeRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 类型
        /// </summary>
        public string MallType { get; set; }
        /// <summary>
        /// 数据
        /// </summary>
        public MQUserMobileChangeModel Data { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{Data.MallID},uid:{Data.UserID}";
        }
    }
    public class MQUserMobileChangeResponse : ResponseModel
    {
        public MQUserMobileChangeResponse()
        {
            Code = 1;
        }

    }
    /// <summary>
    /// 用户手机号变更事件
    /// </summary>
    public class MQUserMobileChangeModel
    {
        /// <summary>
        /// 项目ID
        /// </summary>
        public long ProjectType { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        ///修改之前手机号
        /// </summary>
        public string OldMobile { get; set; }
        /// <summary>
        /// 修改之后手机号
        /// </summary>
        public string NewMobile { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
}
