using Mc.Tuan.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.Tuan.API.ContractModel.TuanList
{
    /// <summary>
    /// 获取团购列表请求
    /// </summary>
    public class GetTuanList : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 团购名称
        /// </summary>
        public string TuanName { get; set; }
        /// <summary>
        /// 团购类型
        /// </summary>
        public string TuanType { get; set; }

        /// <summary>
        /// 是否分页
        /// </summary>
        public bool paging { get; set; }

        /// <summary>
        /// 分类编号
        /// </summary>
        public long? CategoryID { get; set; }

        /// <summary>
        /// pageIndex
        /// </summary>
        public int? pageIndex { get; set; }
        /// <summary>
        /// pageSize
        /// </summary>
        public int? pageSize { get; set; }

        /// <summary>
        /// 对展示进行过滤
        /// 团购存在展示时间区间，如果设置为true，会过滤掉当前无法展示的团购。
        /// 一般来说后台查询的时候，不需要过滤，前端展示的时候需要过滤
        /// </summary>
        public bool? ShowLimit { get; set; }

        /// <summary>
        /// 团购排序查询条件，默认最热
        /// </summary>
        public TuanSort TuanSort { get; set; }

        /// <summary>
        /// 展示隐藏的团购
        /// </summary>
        public bool? ShowHide { get; set; }

        /// <summary>
        /// 构造参数
        /// </summary>
        public GetTuanList()
        {
            pageIndex = 1;
            pageSize = 10;
            paging = true;//默认分页
        }
    }
}
