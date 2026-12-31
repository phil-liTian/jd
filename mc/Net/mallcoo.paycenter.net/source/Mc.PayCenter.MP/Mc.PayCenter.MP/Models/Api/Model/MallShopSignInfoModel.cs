using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{

    public class MallShopSignInfoResponse : ResponseModel<MallShopSignInfoModel>
    {

    }


    public class MallShopSignInfoModel
    {

        /// <summary>
        /// 账户Id
        /// </summary>
        public long AccountId { get; set; }


        /// <summary>
        /// 商户名称
        /// </summary>
        public string MerchantName { get; set; }


        /// <summary>
        /// 微信商户状态
        /// </summary>
        public MerchantState WxMerchantState { get; set; }


        /// <summary>
        /// 超级管理员姓名		 
        /// </summary>
        public string ContactName { get; set; }


        /// <summary>
        /// 主体类型
        /// </summary>
        public OrganizationType OrganizationType { get; set; }


        /// <summary>
        /// 签约地址		 
        /// </summary>
        public string SignUrl { get; set; }
    }
}