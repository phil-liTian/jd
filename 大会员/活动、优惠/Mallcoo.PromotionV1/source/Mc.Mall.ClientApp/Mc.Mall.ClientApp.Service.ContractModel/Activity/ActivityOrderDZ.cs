using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 定制
    /// </summary>
    public class ActivityOrderDZReqeust : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 一级分类
        /// </summary>
        public long CategoryID { get; set; }
        /// <summary>
        /// 二级分类
        /// </summary>
        public long? SubCategoryID { get; set; }
        /// <summary>
        /// 查询条件(0:全部；1:待审核；2:报名成功；3:报名失败；4:待支付)
        /// </summary>
        public int SearchType { get; set; }
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; } = 10;
        /// <summary>
        /// 版本【2：修改实名配置】
        /// </summary>
        public int Version { get; set; } = 1;
    }

    /// <summary>
    /// 券码查询入参
    /// </summary>
    public class ActivityOrderVCodeDZRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 一级分类
        /// </summary>
        public long CategoryID { get; set; }
        /// <summary>
        /// 二级分类
        /// </summary>
        public long? SubCategoryID { get; set; }
        /// <summary>
        /// vcode集合
        /// </summary>
        public List<long> CouponIDList { get; set; }
        /// <summary>
        /// 查询条件(0:全部；1:待审核；2:报名成功；3:报名失败；4:待支付)
        /// </summary>
        public int SearchType { get; set; }
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; } = 10;
        /// <summary>
        /// 版本【2：修改实名配置】
        /// </summary>
        public int Version { get; set; } = 1;

    }
}
