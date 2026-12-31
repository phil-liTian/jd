using Mc.Tuan.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.TuanList
{
    /// <summary>
    /// 团购列表查询请求
    /// </summary>
    public class TuanListRequest : DiagRequest, ICacheKey
    {
        /// <summary>
        /// 商场编号
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 分类编号
        /// </summary>
        public long? CategoryId { get; set; }
        ///// <summary>
        ///// 最后一个团购编号
        ///// </summary>
        //public long LastTuanId { get; set; }
        /// <summary>
        /// 分页查询页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 团购查询数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 是否查询团购分类
        /// </summary>
        public bool QueryCategory { get; set; }
        /// <summary>
        /// 是否查询列表浏览模式
        /// </summary>
        public bool QueryListType { get; set; }

        /// <summary>
        /// 排序【0、默认；1、权重倒叙id倒序；2、权重正序id倒序；】
        /// </summary>
        public int SortType { get; set; } = 0;

        /// <summary>
        /// 团购类型
        /// </summary>
        public TuanType? TuanType { get; set; }

        public string GetCacheKey()
        {
            long cid = CategoryId.HasValue ? CategoryId.Value : 0;
            return $"tuanList:{MallId}:{cid}:{PageIndex}:{Count}:{QueryCategory}:{TuanType}:{SortType}";
        }
    }
}
