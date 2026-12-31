using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
    /// <summary>
    /// 新品推荐列表
    /// </summary>
    public class NewProductPageRequest : BaseMallIdRequest
    {
        /// <summary>
        /// pageindex
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// pagesize
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return base.GetSearchKey();
        }

    }
    /// <summary>
    /// 新品推荐详情
    /// </summary>
    public class NewProductApplyDetailRequest : BaseMallIdRequest
    {

        /// <summary>
        /// pageindex
        /// </summary>
        public long ID { get; set; }
        /// key
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"ID:{ID}" + base.GetSearchKey();
        }
    }
}
