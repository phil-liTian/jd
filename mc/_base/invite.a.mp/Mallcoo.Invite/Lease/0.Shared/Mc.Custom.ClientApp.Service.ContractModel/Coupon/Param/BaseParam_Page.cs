using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Param
{
    /// <summary>
    /// 基础参数
    /// </summary>
    public class BaseParam_Page : BaseParam
    {
        /// <summary>
        /// 每页显示数据的数量
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 当前页最小ID[因为是倒序](首页则填写0)
        /// </summary>
        public long MinID { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public BaseParam_Page()
        {
            MinID = 0;
            PageSize = 10;
        }
    }

    /// <summary>
    /// 基础参数
    /// </summary>
    public class BaseParam_Index_Page : BaseParam
    {
        /// <summary>
        /// 每页显示数据的数量
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 页数
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public BaseParam_Index_Page()
        {
            PageIndex = 1;
            PageSize = 10;
        }
    }
}
