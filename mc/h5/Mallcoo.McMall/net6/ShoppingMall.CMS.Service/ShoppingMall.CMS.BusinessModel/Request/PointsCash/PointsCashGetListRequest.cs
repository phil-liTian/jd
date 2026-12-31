using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request.PointsCash
{
    /// <summary>
    /// 积分抵扣活动列表
    /// </summary>
    public class PointsCashGetListRequest:PageBase
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name {  get; set; }

        /// <summary>
        /// 上架状态 0 全部 1 上架 2 下架
        /// </summary>
        public int OnlineStatus {  get; set; }


    }
}
