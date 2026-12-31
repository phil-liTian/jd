using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.Client
{
    /// <summary>
    /// 接口路径
    /// </summary>
    internal class APIUrl
    {
        /// <summary>
        /// 根据UserID + TPSTID + UserType.SP_Lapp（默认）获取其对应的OpenUser
        /// 如果没有，则新增一条，并将新赠的返回
        /// </summary>
        internal const string GetOpenUserByCreateV1 = "User/OAuth/v1/GetOpenUser/ByTPSTID";

        /// <summary>
        /// 根据UserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）获取其对应的OpenUser
        /// 如果没有，则新增一条，并将新增的OpenUser返回
        /// </summary>
        internal const string GetOpenUserByDevIDV1 = "User/OAuth/v1/GetOpenUser/ByDevID";

        /// <summary>
        /// 根据APPID + PublicKey来获取对应的应用信息
        /// </summary>
        internal const string GetAppByPubKeyV1 = "User/OAuth/v1/GetApp/ByPubKey";

        /// <summary>
        /// 根据用户账号信息 + 第三方商户外部编号 获取其对应的猫酷商户ID
        /// </summary>
        internal const string GetShopIDByThirdCode = "Third/v1/GetShopID/ByThirdCode";

        /// <summary>
        /// 根据第三方平台ID获取商户列表
        /// </summary>
        internal const string GetShopIDListByThird = "Third/v1/GetShopIDList/ByThird";

        /// <summary>
        /// 根据OpenUserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）获取其对应的User
        /// </summary>
        internal const string GetUserByOpenUID = "User/OAuth/v1/GetUser/ByOpenUID";

        /// <summary>
        /// 【接口地址】检查接口权限
        /// </summary>
        internal const string CheckAPIAuthority = "User/OAuth/v1/Check/Authority";

        /// <summary>
        /// 【接口地址】
        /// 根据UserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）生成临时票据
        /// 如果用户不存在，则新增一条，同时新增Ticket返回
        /// </summary>
        internal const string GetTicketByDevID = "User/OAuth/v1/GetTicket/ByDevID";

        /// <summary>
        /// 【接口地址】
        /// 根据UserID + DevID + MallID检查对应的用户是否已做过授权
        /// </summary>
        internal const string CheckIsUserAuthored = "User/OAuth/v1/Check/IsUserAuthored";

        /// <summary>
        /// 开放平台认证鉴权
        /// </summary>
        internal const string GetCheckOpenAuth = "Identity/v1/CheckOpenAuth";

        /// <summary>
        /// 根据第三方平台ID获取商户列表
        /// </summary>
        internal const string GetThirdCodeByShopID = "Third/v1/GetThirdCode/ByShopID";

        /// <summary>
        /// 根据商户ShopID获取第三方商户信息集合
        /// </summary>
        internal const string GetThirdPartyShopListByShopID = "Third/v1/GetThirdShopList/ByShopID";

        /// <summary>
        /// 根据商场ID，商户平台ID，商户外部ID获取其对应的猫酷商户ID
        /// </summary>
        internal const string GetShopIDByThirdCodeAndTPSID = "Third/v1/GetShopID/ByThirdCodeAndTPSID";

        /// <summary>
        /// 获取商户信息(shopID、crmShopID、devShopID)
        /// </summary>
        internal const string GetShopInfo = "Third/v1/GetShopInfo";

        /// <summary>
        /// 新增第三方商户关系
        /// </summary>
        internal const string AddThirdPartyShopCode = "Third/v1/AddThirdPartyShopCode";

        /// <summary>
        /// 获取第三方平台信息
        /// </summary>
        internal const string GetThirdPartyInfoList = "Third/v1/GetThirdPartyInfoList";
    }
}
