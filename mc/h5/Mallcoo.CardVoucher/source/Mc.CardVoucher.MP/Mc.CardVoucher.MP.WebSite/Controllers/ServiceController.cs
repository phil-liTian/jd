using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.Service.Basic;
using Mc.CardVoucher.MP.WebSite.Core;
using Mc.Web.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ZXing.QrCode.Internal;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    public class ServiceController : Controller
    {

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            #region 解决跨域问题
            WebConfig.CrossDomain(filterContext.HttpContext.Request, filterContext.HttpContext.Response);
            #endregion
            base.OnActionExecuting(filterContext);
        }

        /// <summary>
        /// CMS相关服务
        /// </summary>
        private static CMSService cmsService = new CMSService();

        /// <summary>
        /// 根据ID查询商家
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetShopList(long mid)
        {
            var ShopList = await cmsService.GetShopVerificationData(mid);
            if (ShopList.Item1 != null && ShopList.Item2 != null && ShopList.Item3 != null)
            {
                return Json(new { success = true, data = ShopList.Item1, data2 = ShopList.Item2, HaveCustCommercial = Convert.ToBoolean(ShopList.Item3) });
            }
            else
            {
                return Json(new { success = false, data = "无数据" });
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public JsonResult GetMallUserList(long mid)
        {
            var userList = Core.CheckLoginUtil.GetMallUserByMID(mid: mid, perName: "");
            if (userList != null)
            {
                return Json(new { success = true, data = userList });
            }
            else
            {
                return Json(new { success = false, data = "无数据" });
            }
        }

        #region QR生成二维码图片

        /// <summary>
        /// 生成二维码图片
        /// </summary>
        /// <param name="qr"></param>
        /// <param name="w"></param>
        /// <param name="h"></param>
        /// <param name="l"></param>
        /// <returns></returns>
        public FileContentResult QrCode(string qr, int w, int h, ErrorCorrectionLevel l = null)
        {
            l ??= ErrorCorrectionLevel.M;
            //MemoryStream strem = QRCode.CreateQrStream(qr, new System.Drawing.Point(w, h), l);
            var file = Web.Util.QRCode.CreateQrCodeImg(qr, w, h, errorCorrectionLevel: l);

            return File(file, "image/png");
        }
        #endregion

        #region 获取自动完成的提示内容
        /// <summary>
        /// 获取自动完成的提示内容
        /// </summary>
        /// <param name="fieldName">字段名</param>
        /// <param name="fieldValue">字段值</param>
        /// <param name="maxSelectSize">显示最长</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="groupID">集团ID</param>
        /// <param name="isOnlyValidData"> 是否仅获取有效可用的数据</param>
        /// <param name="blevelType">所属方类别（查询用）</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> AutoCompleteSuggestForCVR(long mallID, string fieldName, string fieldValue
            , int maxSelectSize, int? platformType, CardVoucherType ruleType = CardVoucherType.None
            , bool isOnlyValidData = false, long groupID = 0, BlevelType blevelType = BlevelType.Mall)
        {
            if (string.IsNullOrEmpty(fieldName)) { fieldName = ""; }
            if (string.IsNullOrEmpty(fieldValue)) { fieldValue = ""; }

            List<object> resList = new List<object>();

            #region 基础数据验证
            if (!(maxSelectSize < 100 && maxSelectSize > 0))
            {
                return Json(new { code = Code.Success, data = resList });
            }

            if (fieldName != "RuleNo" && fieldName != "Name")
            {
                return Json(new { code = Code.Success, data = resList });
            }

            #endregion

            #region 获取券模板数据

            var param = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.GetRulesParam()
            {
                MallID = mallID,
                GroupID = groupID,
                PlatformType = (platformType.HasValue && platformType > 0) ? platformType.Value : 1,//默认猫酷券
                Name = fieldName == "Name" ? fieldValue : "",
                PlatformRuleNo = fieldName == "RuleNo" ? fieldValue : "",
                pageSize = 10,
                isOnlyValidData = isOnlyValidData,
                BlevelType = (Mc.Coupon.API.ContractModel.Enum.BlevelType)blevelType
            };

            if (ruleType != CardVoucherType.None)
            {
                param.Type = string.Join(",", ruleType.ToString());
            }
            else
            {
                param.Type = "1,2,3,4,5,7";
            }

            var res = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRulesAsync(param);

            #endregion

            if (res.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && res.Data != null)
            {
                var tempRules = from c in res.Data.GetRulesList
                                select new { id = c.ID, ruleno = c.RuleNo, name = c.Name };
                resList = tempRules.ToList<Object>();
            }

            resList.Insert(0, new { id = -1, ruleno = fieldValue, name = fieldValue });//加默认值，默认值是id=-1

            return Json(new { code = Code.Success, data = resList });
        }
        #endregion

        /// <summary>
        /// 获取集团下所有的商场集合（包括子集团）
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetMallListVerify(long groupID)
        {
            var mgData = await cmsService.GetMallListVerify(groupID);
            return Json(new { data = mgData });
        }

        #region 获取集团下所有商场基本信息（商场搜索条件用）
        /// <summary>
        /// 获取集团下所有商场基本信息（商场搜索条件用）
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <returns></returns>
        public async Task<JsonResult> GetMallSearch(long groupID)
        {
            var mallList = await cmsService.GetMallBaseInfoList(groupID, 0);

            var mallsJson = mallList != null ? Newtonsoft.Json.JsonConvert.SerializeObject(mallList) : "";

            return Json(new { model = mallsJson });
        }
        #endregion


        #region 券模板 编号/名称 自动补全
        /// <summary>
        /// 券模板 编号/名称 自动补全
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ruleNo">券模板编号</param>
        /// <param name="name">券模板</param>
        /// <param name="platformType">券渠道类别</param>
        /// <param name="groupID">集团ID</param>
        /// <param name="blevelType">所属方类别查询</param>
        /// <param name="shopID">商户ID（商户券有值）</param>
        /// <returns></returns>
        public async Task<JsonResult> AutoCompleteSuggestForRuleAll(long mallID, string fieldName, string fieldValue
            , int maxSelectSize, int platformType = 0, long groupID = 0, BlevelType blevelType = BlevelType.Mall, long shopID = 0)
        {
            if (string.IsNullOrEmpty(fieldName)) { fieldName = ""; }
            if (string.IsNullOrEmpty(fieldValue)) { fieldValue = ""; }

            string ruleNo = fieldName == "RuleNo" ? fieldValue : "";
            string name = fieldName == "Name" ? fieldValue : "";
            var data = await AutoCompleteSuggestService.GetInstance.AutoCompleteSuggestForRuleAll(mallID, ruleNo, name, platformType, groupID, blevelType, shopID);

            var tempRules = from c in data
                            select new { id = c.ID, ruleno = c.RuleNo, name = c.Name };
            List<object> resList = tempRules.ToList<Object>();

            resList.Insert(0, new { id = -1, ruleno = fieldValue, name = fieldValue });//加默认值，默认值是id=-1

            return Json(new { code = Code.Success, data = resList });
        }
        #endregion

        #region 商户名自动补全
        /// <summary>
        /// 商户名自动补全
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="name">商户名</param>
        /// <returns></returns>
        public async Task<JsonResult> AutoCompleteShop(long mallID, string name)
        {
            List<Mall.Entity.Shop> shopList = await cmsService.AutoCompleteShop(mallID, name);

            var tempShops = from shop in shopList select new { id = shop.ID, name = shop.Name };
            var resList = tempShops.ToList<object>();

            //注：实际列表支持根据名称搜索，所以此处没必要加
            //resList.Insert(0, new { id = -1, name = name });//加默认值，默认值是id=-1

            return Json(new { code = Code.Success, data = resList });
        }
        #endregion
    }
}