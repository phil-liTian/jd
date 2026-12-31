using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class FavoriteModel : RequestModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        ///类型
        /// </summary>
        public FavoriteType Type { get; set; }

        /// <summary>
        /// 关联id
        /// </summary>
        public long RID { get; set; }

        /// <summary>
        ///创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }

    /// <summary>
    /// 查询是否已经收藏
    /// </summary>
    public class GetIsCollectionModel : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MID { get; set; }

        /// <summary>
        /// 关联ID
        /// </summary>
        public long RID { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public FavoriteType Type { get; set; }
    }

    public class FavouriteRequest : RequestModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MID { get; set; }

        /// <summary>
        ///类型
        /// </summary>
        public FavoriteType Type { get; set; }

        /// <summary>
        /// 关联id
        /// </summary>
        public long RID { get; set; }

        /// <summary>
        /// true：取消；false：收藏
        /// </summary>
        public bool IsCancel { get; set; }

    }
}
