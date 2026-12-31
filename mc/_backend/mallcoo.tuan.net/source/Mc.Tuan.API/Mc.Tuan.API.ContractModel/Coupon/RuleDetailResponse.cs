using Mc.Tuan.API.ContractModel.Dto;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Coupon
{

    /// <summary>
    /// 券规则详情查询结果
    /// </summary>
    public class RuleDetailModel
    {
        /// <summary>
        /// 券详情
        /// </summary>
        public TuanGoodDetailDto TuanGoodDetail { get; set; }
        ///// <summary>
        ///// 标题
        ///// </summary>
        //public string Title { get; set; }
        ///// <summary>
        ///// 副标题
        ///// </summary>
        //public string SubTitle { get; set; }
        ///// <summary>
        ///// 类型
        ///// 1   代金券
        ///// 2   折扣券
        ///// 3   兑换券
        ///// 4   优惠券
        ///// 5   停车券
        ///// 6   团购券
        ///// </summary>
        //public int Type { get; set; }
        ///// <summary>
        ///// 描述
        ///// </summary>
        //public string Description { get; set; }
        ///// <summary>
        ///// 有效期
        ///// </summary>
        //public string LifeTime { get; set; }
        ///// <summary>
        ///// 使用时段
        ///// </summary>
        //public string UsingTime { get; set; }
        ///// <summary>
        ///// 商户电话
        ///// </summary>
        //public string ShopMobile { get; set; }
        ///// <summary>
        ///// 使用须知
        ///// </summary>
        //public string Readme { get; set; }
        ///// <summary>
        ///// 适用商户
        ///// </summary>
        //public List<string> Shops { get; set; }
    }
    
    public class RuleDetailResponse : ResponseModel<RuleDetailModel>
    {
    }
}
