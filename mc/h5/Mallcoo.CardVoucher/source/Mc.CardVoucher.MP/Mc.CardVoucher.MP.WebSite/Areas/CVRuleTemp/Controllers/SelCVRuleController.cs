using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.Service.Common;
using Mc.CardVoucher.MP.Service.DICT;
using Mc.CardVoucher.MP.WebSite.Core;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.CardVoucher.MP.WebSite.Areas.CVRuleTemp.Controllers
{
    [ApiController]
    [Area("CVRuleTemp")]
    [Route("[area]/[controller]/[action]")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class SelCVRuleController : Controller
    {
        #region 初始化
        /// <summary>
        /// 卡券模板信息服务
        /// </summary>
        private static CardVoucherRuleService cvrService = new CardVoucherRuleService();

        /// <summary>
        /// CMS系统相关服务
        /// </summary>
        private static CMSService cmsService = new CMSService();

        #endregion

        #region 支持跨域
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            #region 解决跨域问题
            WebConfig.CrossDomain(filterContext.HttpContext.Request, filterContext.HttpContext.Response);
            #endregion
            base.OnActionExecuting(filterContext);
        }
        #endregion

        #region 券渠道导航组件
        /// <summary>
        /// 券渠道导航组件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="platformType">当前的渠道</param>
        /// <returns></returns>
        public async Task<ActionResult> PlatformNavigation(long mallID, int platformType)
        {
            //商场所有可用券渠道
            ViewBag.PlatformTypes = await PlatformService.GetInstance.GetPTIntByMall(mallID);

            ViewBag.MallID = mallID;
            //当前渠道
            ViewBag.PlatformType = platformType;

            return View();
        }

        /// <summary>
        /// 获取当前商场所有可用券渠道
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetPTIntByMall(long mallID)
        {
            List<int> ptIntList = await PlatformService.GetInstance.GetPTIntByMall(mallID);
            return Json(new { m = 1, d = ptIntList });
        }
        #endregion

        #region 选券控件

        #region 模板List页面

        #region 模板List页面【支持html + ajax方式访问】
        /// <summary>
        /// 模板List【支持html + ajax方式访问】【单选】
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="platformsToShow">指定展示的券模块,逗号隔开，如"1,3"，则表示仅展示猫酷券和微信券</param>
        /// <param name="applyChannel">适用业务，多个用逗号隔开，如"1,3"</param>
        /// <param name="verification">核销方</param>
        /// <returns></returns>
        public async Task<ActionResult> List(long mallID, long? shopID, string type, string platformsToShow
            , long mgroupID = 0, string applyChannel = "", int verification = 0, bool isOnlyValidData = true)
        {
            ViewBag.SelectType = 1; //单选
            return await ListPub(mallID, shopID, type, platformsToShow, mgroupID, applyChannel, verification, isOnlyValidData);
        }

        /// <summary>
        /// 模板List【支持html + ajax方式访问】【多选】
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="platformsToShow">指定展示的券模块,逗号隔开，如"1,3"，则表示仅展示猫酷券和微信券</param>
        /// <param name="applyChannel">适用业务，多个用逗号隔开，如"1,3"</param>
        /// <param name="verification">核销方</param>
        /// <returns></returns>
        public async Task<ActionResult> ListMultiple(long mallID, long? shopID, string type, string platformsToShow
            , long mgroupID = 0, string applyChannel = "", int verification = 0, bool isOnlyValidData = true)
        {
            ViewBag.SelectType = 2; //多选
            return await ListPub(mallID, shopID, type, platformsToShow, mgroupID, applyChannel, verification, isOnlyValidData);
        }
        #endregion

        #region 模板List页面【完整页面，支持iframe方式嵌入访问】
        /// <summary>
        /// 模板List【完整页面，支持iframe方式嵌入访问】【单选】
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="platformsToShow">指定展示的券模块,逗号隔开，如"1,3"，则表示仅展示猫酷券和微信券</param>
        /// <param name="applyChannel">适用业务，多个用逗号隔开，如"1,3"</param>
        /// <param name="verification">核销方</param>
        /// <returns></returns>
        public async Task<ActionResult> ListWhole(long mallID, long? shopID, string type, string platformsToShow
            , long mgroupID = 0, string applyChannel = "", int verification = 0, bool isOnlyValidData = true)
        {
            ViewBag.IsWhole = 1; //完整页面
            return await List(mallID, shopID, type, platformsToShow, mgroupID, applyChannel, verification, isOnlyValidData);
        }

        /// <summary>
        /// 模板List【完整页面，支持iframe方式嵌入访问】【多选】
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="platformsToShow">指定展示的券模块,逗号隔开，如"1,3"，则表示仅展示猫酷券和微信券</param>
        /// <param name="applyChannel">适用业务，多个用逗号隔开，如"1,3"</param>
        /// <param name="verification">核销方</param>
        /// <returns></returns>
        public async Task<ActionResult> ListMultipleWhole(long mallID, long? shopID, string type, string platformsToShow
            , long mgroupID = 0, string applyChannel = "", int verification = 0, bool isOnlyValidData = true)
        {
            ViewBag.IsWhole = 1; //完整页面
            return await ListMultiple(mallID, shopID, type, platformsToShow, mgroupID, applyChannel, verification, isOnlyValidData);
        }
        #endregion

        #endregion

        #region 选券控件公用
        /// <summary>
        /// 选券控件公用
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="type">券类别</param>
        /// <param name="platformsToShow">指定展示的券模块,逗号隔开，如"1,3"，则表示仅展示猫酷券和微信券</param>
        /// <param name="mgroupID">集团ID</param>
        /// <param name="applyChannel">适用业务，多个用逗号隔开，如"1,3"</param>
        /// <param name="verification">核销方</param>
        /// <returns></returns>
        private async Task<ActionResult> ListPub(long mallID, long? shopID, string type, string platformsToShow
            , long mgroupID = 0, string applyChannel = "", int verification = 0, bool isOnlyValidData = true)
        {
            ViewBag.mallID = mallID;
            ViewBag.mgroupID = mgroupID;
            ViewBag.LevelType = CouponBusiness.GetLevelByID(mgroupID, mallID, shopID);
            //没有集团ID时，表示是商场层进入，则去获取该商场对应的集团ID
            if (mgroupID <= 0 && mallID > 0)
            {
                ViewBag.mgroupID = await cmsService.GetGroupIDByMall(mallID);
            }
            ViewBag.Type = type;

            if (shopID.HasValue && shopID.Value > 0)
            {
                ViewBag.shopID = shopID.Value;
            }

            #region 传入参数Type处理
            TypeToDic(type);
            #endregion

            #region 传入参数platformType处理
            ViewBag.platformToShow = await GetPlatformToShow(mallID, platformsToShow);
            #endregion

            ViewBag.applyChannel = applyChannel;
            ViewBag.verification = verification;
            ViewBag.isOnlyValidData = isOnlyValidData;

            return View("List");
        }
        #endregion

        #region 券类别转换为字典
        /// <summary>
        /// 券类别转换为字典
        /// </summary>
        /// <param name="type">券类别，多个用“,”分隔</param>
        private void TypeToDic(string type)
        {
            DataDict_CardVoucher.CardVoucherTypeDicts.Clear();
            if (string.IsNullOrWhiteSpace(type))
            {
                DataDict_CardVoucher.CardVoucherTypeDicts.Add(CardVoucherType.Vouchers, CardVoucherType.Vouchers.Description());
                DataDict_CardVoucher.CardVoucherTypeDicts.Add(CardVoucherType.DiscountCoupon, CardVoucherType.DiscountCoupon.Description());
                DataDict_CardVoucher.CardVoucherTypeDicts.Add(CardVoucherType.ExchangeVoucher, CardVoucherType.ExchangeVoucher.Description());
                DataDict_CardVoucher.CardVoucherTypeDicts.Add(CardVoucherType.Coupon, CardVoucherType.Coupon.Description());
                DataDict_CardVoucher.CardVoucherTypeDicts.Add(CardVoucherType.ParkingTicket, CardVoucherType.ParkingTicket.Description());
            }
            else
            {
                string[] strs = type.Split(',');
                foreach (string str in strs)
                {
                    DataDict_CardVoucher.CardVoucherTypeDicts.Add((CardVoucherType)Convert.ToInt32(str), ((CardVoucherType)Convert.ToInt32(str)).Description());
                }
            }
        }
        #endregion

        #region 获取需要展示的券平台
        /// <summary>
        /// 获取需要展示的券平台
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="platformsToShow">指定展示的券模块,逗号隔开，如"1,3"，则表示仅展示猫酷券和微信券</param>
        /// <returns></returns>
        private async Task<List<PlatformType>> GetPlatformToShow(long mallID, string platformsToShow)
        {
            //支持的券模块
            List<PlatformType> SupportPlatformEnumList = await PlatformService.GetInstance.GetShowPTByMall(mallID);

            //处理展示的券模块
            List<PlatformType> platformsToShowList = GetEnumListByString(platformsToShow);

            //传入到页面的枚举List
            List<PlatformType> platformToShowBag = new List<PlatformType>();
            if (platformsToShowList.Count > 0)
            {
                foreach (var item in platformsToShowList)
                {
                    if (SupportPlatformEnumList.Contains(item))
                    {
                        platformToShowBag.Add(item);
                    }
                }
                if (platformToShowBag.Count > 0)
                {
                    return platformToShowBag;
                }
                else
                {
                    return SupportPlatformEnumList;
                }
            }
            else
            {
                return SupportPlatformEnumList;
            }
        }
        #endregion

        #region 获取券模块枚举值
        /// <summary>
        /// 获取券模块枚举值
        /// </summary>
        /// <param name="enumString"></param>
        /// <returns></returns>
        private List<PlatformType> GetEnumListByString(string enumString)
        {
            List<PlatformType> platforms = new List<PlatformType>();

            if (!string.IsNullOrWhiteSpace(enumString))
            {
                List<string> enumArray = enumString.Split(',').ToList();

                foreach (var enumItem in enumArray)
                {
                    try
                    {
                        int itemInt = int.Parse(enumItem);

                        bool isExist = System.Enum.IsDefined(typeof(PlatformType), itemInt);
                        if (isExist)
                        {
                            platforms.Add((PlatformType)itemInt);
                        }
                    }
                    catch (Exception)//表示是 int.Parse(platform)出错，传入的参数platformsToShow中包含了非数字，例如"1,2,e,4"
                    {
                        continue;
                    }
                }
            }

            return platforms;
        }
        #endregion

        #endregion

        #region 奖券模板ListView【注：应该废弃了吧】
        /// <summary>
        /// 奖券模板ListView【注：应该废弃了吧】
        /// </summary>
        /// <param name="cvr"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(CardVoucherRule cvr, [FromForm]long? shopID, [FromForm]int pageIndex, [FromForm]int pageSize, [FromForm]string type)
        {
            List<CardVoucherType> typeList = new List<CardVoucherType>();
            if (!string.IsNullOrWhiteSpace(type))
            {
                string[] strs = type.Split(',');
                foreach (string item in strs)
                {
                    if (Convert.ToInt32(item) > 0)
                    {
                        typeList.Add((CardVoucherType)Convert.ToInt32(item));
                    }
                }
            }
            cvr.FixedDateEnd = DateTime.Now;
            var data = await cvrService.GetPageList2(cvr, typeList, DateTime.MinValue, DateTime.MinValue, null, pageSize, pageIndex, shopID, true);
            ViewBag.List = data.Data;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, data.Count, "getlist({0})");
            return View();
        }
        #endregion

        #region 券模板ListView
        /// <summary>
        /// 券模板ListView【单选】
        /// </summary>
        /// <param name="cvr"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="applyChannel">适用业务，多个用逗号隔开，如"1,3"</param>
        /// <returns></returns>
        public async Task<ActionResult> SelView(CardVoucherRule cvr, [FromForm]long? shopID,  [FromForm]int pageIndex,  [FromForm]int pageSize,  [FromForm]string type
            ,  [FromForm]int? platformType,  [FromForm]BlevelType? blevelType,  [FromForm]string applyChannel,  [FromForm]bool isOnlyValidData = true)
        {
            ViewBag.SelectType = 1; //单选
            return await SelViewPub(cvr, shopID, pageIndex, pageSize, type, platformType, blevelType, applyChannel, isOnlyValidData);
        }

        /// <summary>
        /// 券模板ListView【多选】
        /// </summary>
        /// <param name="cvr"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="applyChannel">适用业务，多个用逗号隔开，如"1,3"</param>
        /// <returns></returns>
        public async Task<ActionResult> SelViewMultiple(CardVoucherRule cvr,  [FromForm]long? shopID,  [FromForm]int pageIndex,  [FromForm]int pageSize,  [FromForm]string type
            ,  [FromForm]int? platformType,  [FromForm]BlevelType? blevelType,  [FromForm]string applyChannel,  [FromForm]bool isOnlyValidData = true)
        {
            ViewBag.SelectType = 2; //多选
            return await SelViewPub(cvr, shopID, pageIndex, pageSize, type, platformType, blevelType, applyChannel, isOnlyValidData);
        }

        #region 选券表格模板ListView通用方法
        /// <summary>
        /// 选券表格模板ListView通用方法
        /// </summary>
        /// <param name="cvr">券模板查询对象</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页展示条数</param>
        /// <param name="type">券类别</param>
        /// <param name="platformType">券平台类别</param>
        /// <param name="blevelType">券所属方类别</param>
        /// <param name="applyChannel">适用业务，多个用逗号隔开，如"1,3"</param>
        /// <returns></returns>
        private async Task<ActionResult> SelViewPub(CardVoucherRule cvr,  [FromForm]long? shopID,  [FromForm]int pageIndex,  [FromForm]int pageSize,  [FromForm]string type
            ,  [FromForm]int? platformType,  [FromForm]BlevelType? blevelType,  [FromForm]string applyChannel,  [FromForm]bool isOnlyValidData = true)
        {
            ViewBag.mgroupID = cvr.GroupID;
            ViewBag.IsGroup = cvr.GroupID > 0 ? 1 : 0;
            ViewBag.LevelType = CouponBusiness.GetLevelByID(cvr.GroupID, cvr.MallID, shopID);

            #region 构建入参

            var param = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.GetRulesParam()
            {
                MallID = cvr.MallID,
                GroupID = cvr.GroupID,
                ShopID = shopID.HasValue ? shopID.Value : 0,
                PlatformType = platformType.HasValue ? platformType.Value : 1,//默认猫酷券
                Name = cvr.Name,
                PlatformRuleNo = cvr.RuleNo,
                GroupRuleNo = cvr.GroupRuleNo,
                pageSize = pageSize,
                pageIndex = pageIndex,
                Verification = (int)cvr.Verification,
                isOnlyValidData = isOnlyValidData,
                ApplyChannelList = GetApplyChannelList(applyChannel)
            };
            if (blevelType.HasValue) { param.BlevelType = (Mc.Coupon.API.ContractModel.Enum.BlevelType)blevelType; }

            #region 卡券类型
            param.Type = RuleHandle.SelViewGetType(cvr.Type, type);
            #endregion

            #endregion

            var rulelist = new List<CardVoucherRuleResponse>();
            long count = 0;

            var res = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRulesAsync(param);
            if (res.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && res.Data != null)
            {
                rulelist = Mc.Util.ModelConverter.ConvertObject<List<GetRules_Out>, List<CardVoucherRuleResponse>>(res.Data.GetRulesList);
                if (rulelist != null)
                {
                    foreach (var rule in rulelist)
                    {
                        //券模板所属平台
                        rule.PlatformType = param.PlatformType;
                    }
                }
                count = res.Data.Count;
            }


            ViewBag.List = rulelist;
            ViewBag.PlatfromType = param.PlatformType;//券平台类型
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, count, "getlist({0})");

            return View("SelView");
        }

        /// <summary>
        /// 将逗号分割的适用业务改为集合
        /// </summary>
        /// <param name="applyChannel">适用业务，多个用逗号隔开，如"1,3"</param>
        /// <returns></returns>
        private List<int> GetApplyChannelList(string applyChannel)
        {
            if (string.IsNullOrWhiteSpace(applyChannel))
            {
                return null;
            }

            return applyChannel.Split(',').Select(x => int.Parse(x)).ToList();
        }



        #endregion

        #endregion
    }
}