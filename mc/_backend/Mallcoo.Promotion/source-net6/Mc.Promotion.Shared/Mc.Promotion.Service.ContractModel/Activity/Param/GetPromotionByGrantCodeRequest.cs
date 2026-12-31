using System;
using System.Collections.Generic;
using System.Text;
using Raven.Rpc.IContractModel;

namespace Mc.Promotion.Service.ContractModel.Activity.Param
{
    /// <summary>
    /// 根据优惠发放口令查询优惠入参
    /// </summary>
    public class GetPromotionByGrantCodeRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 优惠发放口令
        /// </summary>
        public string GrantCode { get; set; }
    }

    /// <summary>
    /// 根据优惠发放口令查询优惠返回
    /// </summary>
    public class GetPromotionByGrantCodeResponse : ResponseModel<List<GetPromotionByGrantCodeItem>> { }

    /// <summary>
    /// 优惠基本信息项
    /// </summary>
    public class GetPromotionByGrantCodeItem
    {
        /// <summary>
        /// 优惠ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 优惠名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 有效期开始时间
        /// </summary>
        public string StartTime { get; set; }

        /// <summary>
        /// 有效期结束时间
        /// </summary>
        public string EndTime { get; set; }

        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long? CategoryID { get; set; }

        /// <summary>
        /// 一级分类名称
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long? SubCategoryID { get; set; }

        /// <summary>
        /// 二级分类名称
        /// </summary>
        public string SubCategoryName { get; set; }
    }
}
