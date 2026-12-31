using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 点赞实体
    /// </summary>
    public class LaudModel : RequestModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MID { get; set; }

        /// <summary>
        ///用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        ///类型
        /// </summary>
        public LaudType Type { get; set; }

        /// <summary>
        /// 关联id
        /// </summary>
        public long RID { get; set; }

        /// <summary>
        ///创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }

    public class GetIsLaudModel :RequestModel
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 关联ID
        /// </summary>
        public long RID { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public LaudType Type { get; set; }
    }

    public class GetIsLaudData
    {
        /// <summary>
        /// 当前用户是否已经点赞
        /// </summary>
        public bool IsLaud { get; set; }
        /// <summary>
        /// 已点赞数量
        /// </summary>
        public long LaudCount { get; set; }

    }

}
