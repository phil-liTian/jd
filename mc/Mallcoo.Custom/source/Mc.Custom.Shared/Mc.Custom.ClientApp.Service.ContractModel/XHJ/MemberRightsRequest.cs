using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XHJ
{
    /// <summary>
    /// 定制会员权益
    /// </summary>
    public class MemberRightsRequest : BaseMallIdUIDRequest
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 卡等级
        /// </summary>
        public int CardLevel { get; set; }

        /// <summary>
        /// 关键字
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"Mallid:{Mallid},UID:{UID},mobile:{Mobile}";
        }
    }

    /// <summary>
    /// 会员卡权益列表
    /// </summary>
    public class MemberRightsResponse : ResponseModel<List<MemberCardRightsModel>>
    {

    }
    /// <summary>
    /// 卡权益
    /// </summary>
    public class MemberCardRightsModel
    {
        public string CardTitle { get; set; }
        public int CardLevel { get; set; }
        public string CardPhoto { get; set; }
        public string CardID { get; set; }
        public List<CardRightsModel> RightsList { get; set; }
    }
    /// <summary>
    /// 卡权益列表
    /// </summary>
    public class CardRightsModel
    {
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string Describe { get; set; }
        public string Image { get; set; }
        public bool IsShop { get; set; }
    }


    /// <summary>
    /// 商户理遇
    /// </summary>
    public class ShopCategoryResponse : ResponseModel<List<ShopCategoryModel>>
    {
    }
    /// <summary>
    /// 商户礼遇
    /// </summary>
    public class ShopCategoryModel
    {
        public string CategoryTitle { get; set; }
        public int CategoryCode { get; set; }
        public string CategoryIcon { get; set; }
        public List<ShopModel> ShopList { get; set; }
    }

    public class ShopModel
    {
        public string ShopID { get; set; }
        public string ShopName { get; set; }
        public string ShopIcon { get; set; }
        public string Describe { get; set; }
        public string AddressExt { get; set; }
    }


}
