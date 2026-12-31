using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 默认券分页查询条件父类
    /// </summary>
    public class BaseCouponPagingModel : RequestModel
    {
        /// <summary>
        /// 当前页最小ID[因为是倒序](首页则填写0)
        /// </summary>
        public long minID { get; set; }

        /// <summary>
        /// 每页显示的数量
        /// </summary>
        public int pageSize { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }

        /// <summary>
        /// 券分类
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public BaseCouponPagingModel()
        {
            minID = 0;
            pageSize = 20;
            mallID = 0;
        }
    }

    /// <summary>
    /// 券分类查询条件
    /// </summary>
    public class TypeCouponPagingModel : BaseCouponPagingModel
    {
        /// <summary>
        /// 券分类ID
        /// </summary>
        public int type { get; set; }

        /// <summary>
        /// 使用状态（单券状态）0：不使用 1：代表正常状态的券 2：代表非正常状态的券
        /// </summary>
        public int _UseState { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public TypeCouponPagingModel()
        {
            minID = 0;
            pageSize = 20;
            mallID = 0;
            type = 0;
            _UseState = 0;
        }
    }
}
