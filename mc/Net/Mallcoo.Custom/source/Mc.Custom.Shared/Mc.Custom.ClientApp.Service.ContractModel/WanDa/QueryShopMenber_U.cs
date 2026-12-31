using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WanDa
{
    /// <summary>
    /// 当前商户下，已授权用户会员列表的请求参数
    /// </summary>
    public class QueryShopMenber_U: BaseMallIdRequest
    {
        /// <summary>
        /// 分页信息
        /// </summary>
        public PageModel PageInfo { get; set; }
        /// <summary>
        /// 商户id
        /// </summary>
        public long ShopId { get; set; }
        public override string verify()
        {
            if (ShopId <= 0)
            {
                return "商铺id必须大于0";
            }
            return base.verify();
        }
    }
    /// <summary>
    /// 商户的会员信息
    /// </summary>
    public class QueryShopMenber_UResponse
    {
        /// <summary>
        /// 卡名称
        /// </summary>
        public string CardName { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }
    }

    public class QueryShopMenber_SResponse
    {
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商户logo
        /// </summary>
        public string ShopLogo { get; set; }
        /// <summary>
        /// 商户id
        /// </summary>
        public long ShopId { get; set; }
    }
}
