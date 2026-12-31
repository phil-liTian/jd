using Mc.CatCoupon.ContractModel.DTO.MP;
using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Enum;
using Mc.CatCoupon.MP.Business;
using Mc.CatCoupon.MP.Service;
using Mc.CatCoupon.MP.WebSite.Core;
using Mc.CatCoupon.MP.WebSite.Filters;
using Mc.Web.Util;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Newtonsoft.Json;
using System.Net;
using System.Web;

namespace Mc.CatCoupon.MP.WebSite.Controllers
{
    /// <summary>
    /// 猫管家发券2.0
    /// </summary>
    public class CatCouponController : BaseController
    {
        #region Service

        /// <summary>
        /// 猫管家发券表
        /// </summary>
        private static CatSendCouponService catSendSer = new CatSendCouponService();

        /// <summary>
        /// 猫管家操作记录
        /// </summary>
        private static CatOperationRecordService catOpeartionRSer = new CatOperationRecordService();

        /// <summary>
        /// 猫管家投放针对冻结使用
        /// </summary>
        private static CatPutInCouponManageService catPutMSer = new CatPutInCouponManageService();

        /// <summary>
        /// 猫管家发券记录
        /// </summary>
        private static CatSendCouponRecordService catSendCouponReSer = new CatSendCouponRecordService();

        /// <summary>
        /// 投放表
        /// </summary>
        private static PutInCouponManageService putinSer = new PutInCouponManageService();

        /// <summary>
        /// 券规则
        /// </summary>
        private static CardVoucherRuleService cardRuleSer = new CardVoucherRuleService();

        /// <summary>
        /// 任务服务
        /// </summary>
        private static UserExportTaskService uetService = new UserExportTaskService();

        /// <summary>
        /// 猫管家发券系统配置
        /// </summary>
        private static CatCouponConfigService catCouponConfigService = new CatCouponConfigService();

        /// <summary>
        /// 猫管家发券系统配置
        /// </summary>
        private static ExportExcelService exportExcelService = new ExportExcelService();

        //猫管家小程序配置
        private static CatMallMiniAppConfigService catMallMiniAppConfigService = new CatMallMiniAppConfigService();


        private static MallNewsMessageService mallNewsMsgService = new MallNewsMessageService();

        #endregion


        /// <summary>
        /// 编辑（新增,无编辑）
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> Edit(long mallId)
        {
            ViewBag.mallID = mallId;
            ViewBag.MemberCardList = await catSendSer.GetMemberCardList(mallId);
            return View();
        }

        #region 多券保存
        /// <summary>
        /// 多券保存
        /// </summary>
        /// <param name="strForm"></param>
        /// <returns></returns>
        public async Task<JsonResult> PostModify(string strForm)
        {
            bool success = false;
            string mess = string.Empty;
            List<CatSendCoupon> SendCouponList = new List<CatSendCoupon>();
            CatSendCoupon catSendCoupon;
            CatSendCouponModel entity = JsonConvert.DeserializeObject<CatSendCouponModel>(strForm);
            CatPutInCouponManage catPutManage = null;//猫管家投放针对冻结使用
            #region 判断券数量

            if (entity.OptCouponList != null && entity.OptCouponList.Count > 0)
            {
                if (entity.Verification == VerificationType.ShopVerification)
                {
                    var cvrIDList = entity.OptCouponList.Select(o => o.CardVoucherRuleID).ToList();
                    #region 如果是商家发券 则需要判断
                    //判断是否重复数据
                    bool isExists = await catSendSer.IsExists(id: 0, mid: entity.MallID, cvrdList: cvrIDList, type: entity.Verification, joinShopList: entity.JoinShopList, joinMallUserList: null, attributeType: entity.AttributeType);
                    if (isExists)
                    {
                        //查询数据
                        var list = await catSendSer.GetListByCVRIDListShopIDList(mallId: entity.MallID, cvrIDList: cvrIDList, joinShopList: entity.JoinShopList, attributeType: entity.AttributeType);
                        return Json(new { success = false, mess = "存在重复数据", data = list });
                    }
                    #endregion

                    #region 拼接数据
                    foreach (var shopItem in entity.JoinShopList)
                    {
                        foreach (var item in entity.OptCouponList)
                        {
                            catSendCoupon = new CatSendCoupon();
                            catSendCoupon.AttributeType = entity.AttributeType;
                            catSendCoupon.CardVoucherRuleID = item.CardVoucherRuleID;
                            catSendCoupon.CardVoucherRuleName = item.CardVoucherRuleName;
                            catSendCoupon.CardVoucherRuleNO = item.CardVoucherRuleNO;
                            catSendCoupon.EPMaxGet = item.EPMaxGet;
                            catSendCoupon.EPEDMaxGet = item.EPEDMaxGet;
                            catSendCoupon.EDMaxSend = item.EDMaxSend;
                            catSendCoupon.JoinShop = shopItem;
                            catSendCoupon.LastUpdateTime = DateTime.Now;
                            catSendCoupon.MallID = entity.MallID;
                            catSendCoupon.OperatorID = Identity.CMSUser.ID;
                            catSendCoupon.OperatorName = Identity.CMSUser.Name;
                            catSendCoupon.StoreCount = item.StoreCount;
                            catSendCoupon.Type = item.Type;
                            catSendCoupon.Verification = entity.Verification;
                            catSendCoupon.IsOpenCouponReceiveLimit = entity.IsOpenCouponReceiveLimit;
                            catSendCoupon.CouponReceiveLimit = entity.CouponReceiveLimit;
                            SendCouponList.Add(catSendCoupon);
                        }
                    }
                    #endregion

                    #region 保存数据
                    await catSendSer.InsertBatch_Async(SendCouponList);
                    //投放数据
                    var param = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam();
                    param.MallID = entity.MallID;
                    param.UserID = Identity.CMSUser.ID;
                    param.UserName = Identity.CMSUser.Name;
                    var addCoupon = CouponV2PutIn(SendCouponList);
                    param.AddPutInCoupon = addCoupon;
                    var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(param);
                    if (result.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        if (result.Data != null && string.IsNullOrEmpty(result.Data.FailKey) && result.Data.ItemResult.Count > 0)
                        {
                            foreach (var item in result.Data.ItemResult)
                            {
                                var selCoupon = SendCouponList.Find(x => x.ID == Convert.ToInt32(item.Key));
                                var couponStore = selCoupon != null ? selCoupon.StoreCount : 0;
                                await catSendSer.UpdatePutID(Convert.ToInt64(item.Key), item.Value.PutInID);
                                //增加猫管家投放表数据(针对冻结使用)
                                catPutManage = new CatPutInCouponManage();
                                catPutManage.CardVoucherRuleID = item.Value.CardVoucherRuleID;
                                catPutManage.MallID = entity.MallID;
                                catPutManage.PICMID = item.Value.PutInID;
                                catPutManage.StoreCount = couponStore;
                                catPutManage.StoreOverCount = couponStore;
                                await catPutMSer.Insert_Async(catPutManage);
                                //增加操作记录
                                await AddOpeartionRecord(selCoupon, CatOperatorType.InitDelivery, couponStore);
                            }
                            return Json(new { success = true });
                        }
                        else
                        {
                            await catSendSer.DelList_Async(SendCouponList.Select(o => o.ID).ToList());
                            return Json(new { success = false, mess = "返回结果不正确" });
                        }
                    }
                    else
                    {
                        await catSendSer.DelList_Async(SendCouponList.Select(o => o.ID).ToList());
                        return Json(new { success = false, mess = result.Message });
                    }
                    #endregion

                }
                else
                {
                    #region 拼接数据
                    foreach (var item in entity.OptCouponList)
                    {
                        catSendCoupon = new CatSendCoupon();
                        catSendCoupon.AttributeType = entity.AttributeType;
                        catSendCoupon.CardVoucherRuleID = item.CardVoucherRuleID;
                        catSendCoupon.CardVoucherRuleName = item.CardVoucherRuleName;
                        catSendCoupon.CardVoucherRuleNO = item.CardVoucherRuleNO;
                        catSendCoupon.EPMaxGet = item.EPMaxGet;
                        catSendCoupon.EPEDMaxGet = item.EPEDMaxGet;
                        catSendCoupon.EDMaxSend = item.EDMaxSend;
                        catSendCoupon.JoinMallUserIDList = entity.JoinMallUserIDList;
                        catSendCoupon.LastUpdateTime = DateTime.Now;
                        catSendCoupon.MallID = entity.MallID;
                        catSendCoupon.OperatorID = Identity.CMSUser.ID;
                        catSendCoupon.OperatorName = Identity.CMSUser.Name;
                        catSendCoupon.StoreCount = item.StoreCount;
                        catSendCoupon.Type = item.Type;
                        catSendCoupon.Verification = entity.Verification;
                        catSendCoupon.IsOpenCouponReceiveLimit = entity.IsOpenCouponReceiveLimit;
                        catSendCoupon.CouponReceiveLimit = entity.CouponReceiveLimit;
                        SendCouponList.Add(catSendCoupon);
                    }
                    #endregion

                    #region 判断是否已经增加过数据
                    var cvridList = entity.OptCouponList.Select(o => o.CardVoucherRuleID).ToList();
                    var isExistsList = await catSendSer.IsExistsList(id: 0, mid: entity.MallID, cvrdList: cvridList, type: entity.Verification, joinShopList: null, joinMallUserList: entity.JoinMallUserIDList, attributeType: null);
                    if (isExistsList.Count > 0)
                    {
                        var cvrNameList = string.Join(",", isExistsList.Select(o => o.CardVoucherRuleName).ToList());
                        return Json(new { success = false, mess = cvrNameList + "-已在发放，请前往设置" });
                    }
                    #endregion

                    #region 投放数据
                    await catSendSer.InsertBatch_Async(SendCouponList);

                    var param = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam();
                    param.MallID = entity.MallID;
                    param.UserID = Identity.CMSUser.ID;
                    param.UserName = Identity.CMSUser.Name;
                    var addCoupon = CouponV2PutIn(SendCouponList);
                    param.AddPutInCoupon = addCoupon;
                    var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(param);
                    if (result.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        if (result.Data != null && string.IsNullOrEmpty(result.Data.FailKey) && result.Data.ItemResult.Count > 0)
                        {
                            foreach (var item in result.Data.ItemResult)
                            {
                                var selCoupon = SendCouponList.Find(x => x.ID == Convert.ToInt32(item.Key));
                                var couponStore = selCoupon != null ? selCoupon.StoreCount : 0;
                                await catSendSer.UpdatePutID(Convert.ToInt64(item.Key), item.Value.PutInID);
                                //增加猫管家投放表数据(针对冻结使用)
                                catPutManage = new CatPutInCouponManage();
                                catPutManage.CardVoucherRuleID = item.Value.CardVoucherRuleID;
                                catPutManage.MallID = entity.MallID;
                                catPutManage.PICMID = item.Value.PutInID;
                                catPutManage.StoreCount = couponStore;
                                catPutManage.StoreOverCount = couponStore;
                                await catPutMSer.Insert_Async(catPutManage);
                                //增加操作记录
                                await AddOpeartionRecord(selCoupon, CatOperatorType.InitDelivery, couponStore);
                            }
                            return Json(new { success = true });
                        }
                        else
                        {
                            await catSendSer.DelList_Async(SendCouponList.Select(o => o.ID).ToList());
                            return Json(new { success = false, mess = "返回结果不正确" });
                        }
                    }
                    else
                    {
                        await catSendSer.DelList_Async(SendCouponList.Select(o => o.ID).ToList());
                        return Json(new { success = false, mess = result.Message });
                    }
                    #endregion
                }
            }

            #endregion
            return Json(new { success = false, mess = "请选择券数据" });
        }

        #region V2券投放
        private List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity> CouponV2PutIn(List<CatSendCoupon> couponList)
        {
            var list = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
            Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity putInEn;
            foreach (var item in couponList)
            {
                putInEn = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity();
                putInEn.ID = item.PICMID;//新增时候为0，修改时候非0
                putInEn.CardVoucherRuleID = item.CardVoucherRuleID;
                putInEn.EPMaxGet = item.EPMaxGet;
                putInEn.EPEDMaxGet = item.EPEDMaxGet;
                putInEn.IsEPEDMaxGetInfinite = (item.EPEDMaxGet > 0) ? false : true;
                putInEn.IsEPMaxGetInfinite = false;

                //每日领取限制
                putInEn.IsEDMaxGetInfinite = true;
                putInEn.EDMaxGet = 0;
                if (item.EDMaxSend != null && item.EDMaxSend > 0)
                {
                    putInEn.IsEDMaxGetInfinite = false;
                    putInEn.EDMaxGet = item.EDMaxSend.Value;
                }

                putInEn.PutInChannelID = 7;
                putInEn.StoreCount = item.StoreCount;
                putInEn.ThirdPartyID = item.ID;
                if (item.JoinMallUserIDList != null && item.JoinMallUserIDList.Count > 0)
                {
                    putInEn.ThirdPartyName = "商场";
                }
                else
                {
                    putInEn.ThirdPartyName = item.JoinShop.Name + item.AttributeType.Description();
                }
                putInEn.Type = (Mc.CouponCenter.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CouponCenter.Enum.CardVoucherType), ((int)item.Type).ToString());
                list.Add(putInEn);
            }
            return list;
        }
        #endregion

        #region 对象转换
        /// <summary>
        /// DTO转换
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="jshop"></param>
        /// <returns></returns>
        private CatSendCoupon DTD(CatSendCoupon entity, Mc.CatCoupon.Entity.JoinShop jshop)
        {
            var returnEntity = new CatSendCoupon();
            returnEntity.MallID = entity.MallID;
            returnEntity.CardVoucherRuleID = entity.CardVoucherRuleID;
            returnEntity.CardVoucherRuleNO = entity.CardVoucherRuleNO;
            returnEntity.CardVoucherRuleName = entity.CardVoucherRuleName;
            returnEntity.Type = entity.Type;
            returnEntity.Verification = entity.Verification;
            returnEntity.JoinMallUserIDList = entity.JoinMallUserIDList;
            returnEntity.AttributeType = entity.AttributeType;
            returnEntity.JoinShop = jshop;
            returnEntity.StoreCount = entity.StoreCount;
            returnEntity.EPMaxGet = entity.EPMaxGet;
            returnEntity.EPEDMaxGet = entity.EPEDMaxGet;
            returnEntity.LastUpdateTime = entity.LastUpdateTime;
            returnEntity.OperatorID = entity.OperatorID;
            returnEntity.OperatorName = entity.OperatorName;
            return returnEntity;
        }
        #endregion


        /// <summary>
        /// 多券保存
        /// </summary>
        /// <param name="strForm"></param>
        /// <returns></returns>
        public async Task<JsonResult> PostShopModify(string strForm)
        {
            bool success = false;
            string mess = string.Empty;
            List<CatSendCoupon> SendCouponList = new List<CatSendCoupon>();
            CatSendCoupon catSendCoupon;
            CatSendCouponModel entity = JsonConvert.DeserializeObject<CatSendCouponModel>(strForm);
            CatPutInCouponManage catPutManage = null;//猫管家投放针对冻结使用
                                                     //if (entity.Verification == VerificationType.ShopVerification)
                                                     //{
            var cvrIDList = entity.OptCouponList.Select(o => o.CardVoucherRuleID).ToList();
            #region 如果是商家发券 则需要判断
            //判断是否重复数据
            //bool isExists = await catSendSer.IsExists(id: 0, mid: entity.MallID, cvrdList: cvrIDList, type: entity.Verification, joinShopList: entity.JoinShopList, joinMallUserList: null, attributeType: entity.AttributeType);
            //if (isExists)
            //{
            //    //查询数据
            //    var list = await catSendSer.GetListByCVRIDListShopIDList(mallId: entity.MallID, cvrIDList: cvrIDList, joinShopList: entity.JoinShopList, attributeType: entity.AttributeType);
            //    return Json(new { success = false, mess = "存在重复数据", data = list });
            //}
            #endregion

            #region 拼接数据
            foreach (var shopItem in entity.JoinShopList)
            {
                foreach (var item in entity.OptCouponList)
                {
                    catSendCoupon = new CatSendCoupon();
                    catSendCoupon.AttributeType = entity.AttributeType;
                    catSendCoupon.CardVoucherRuleID = item.CardVoucherRuleID;
                    catSendCoupon.CardVoucherRuleName = item.CardVoucherRuleName;
                    catSendCoupon.CardVoucherRuleNO = item.CardVoucherRuleNO;
                    catSendCoupon.EPMaxGet = item.EPMaxGet;
                    catSendCoupon.EPEDMaxGet = item.EPEDMaxGet;
                    catSendCoupon.EDMaxSend = item.EDMaxSend;
                    catSendCoupon.JoinShop = shopItem;
                    catSendCoupon.LastUpdateTime = DateTime.Now;
                    catSendCoupon.MallID = entity.MallID;
                    catSendCoupon.OperatorID = Identity.CMSUser.ID;
                    catSendCoupon.OperatorName = Identity.CMSUser.Name;
                    catSendCoupon.StoreCount = item.StoreCount;
                    catSendCoupon.Type = item.Type;
                    catSendCoupon.Verification = entity.Verification;
                    catSendCoupon.IsOpenCouponReceiveLimit = entity.IsOpenCouponReceiveLimit;
                    catSendCoupon.CouponReceiveLimit = entity.CouponReceiveLimit;
                    SendCouponList.Add(catSendCoupon);
                }
            }
            #endregion

            #region 保存数据
            await catSendSer.InsertBatch_Async(SendCouponList);
            //投放数据
            var param = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam();
            param.MallID = entity.MallID;
            param.UserID = Identity.CMSUser.ID;
            param.UserName = Identity.CMSUser.Name;
            var addCoupon = CouponV2PutIn(SendCouponList);
            param.AddPutInCoupon = addCoupon;
            var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(param);
            if (result.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                if (result.Data != null && string.IsNullOrEmpty(result.Data.FailKey) && result.Data.ItemResult.Count > 0)
                {
                    foreach (var item in result.Data.ItemResult)
                    {
                        var selCoupon = SendCouponList.Find(x => x.ID == Convert.ToInt32(item.Key));
                        var couponStore = selCoupon != null ? selCoupon.StoreCount : 0;
                        await catSendSer.UpdatePutID(Convert.ToInt64(item.Key), item.Value.PutInID);
                        //增加猫管家投放表数据(针对冻结使用)
                        catPutManage = new CatPutInCouponManage();
                        catPutManage.CardVoucherRuleID = item.Value.CardVoucherRuleID;
                        catPutManage.MallID = entity.MallID;
                        catPutManage.PICMID = item.Value.PutInID;
                        catPutManage.StoreCount = couponStore;
                        catPutManage.StoreOverCount = couponStore;
                        await catPutMSer.Insert_Async(catPutManage);
                        //增加操作记录
                        await AddOpeartionRecord(selCoupon, CatOperatorType.InitDelivery, couponStore);
                    }
                    return Json(new { success = true });
                }
                else
                {
                    await catSendSer.DelList_Async(SendCouponList.Select(o => o.ID).ToList());
                    return Json(new { success = false, mess = "返回结果不正确" });
                }
            }
            else
            {
                await catSendSer.DelList_Async(SendCouponList.Select(o => o.ID).ToList());
                return Json(new { success = false, mess = result.Message });
            }
            #endregion

        }

        #endregion

        #region 列表相关
        /// <summary>
        /// 列表数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>

        [CheckPermission(PermissionList.cv_CatSendVoucherList)]
        public async Task<ActionResult> List(long mallId)
        {
            ViewBag.MallID = mallId;
            ViewBag.DownloadUrl = GetExcelDownloadCenterUrl(mallId);
            ViewBag.catSendVoucherAdd = CheckLoginUtil.IsHasPermission(PermissionList.cv_CatSendVoucherEdit);
            ViewBag.catSendVoucherExport = CheckLoginUtil.IsHasPermission(PermissionList.cv_CatSendVoucherExport);
            ViewBag.sendVoucherRecord = CheckLoginUtil.IsHasPermission(PermissionList.cv_SendVoucherRecord);
            ViewBag.qrCodeDays = CheckLoginUtil.IsHasPermission(PermissionList.cv_QrCodeDays);
            ViewBag.MemberCardList = await catSendSer.GetMemberCardList(mallId);
            return View();
        }

        /// <summary>
        /// 猫管家发券列表
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="ruleNo">券编号</param>
        /// <param name="ruleName">券名称</param>
        /// <param name="name">发券方名称</param>
        /// <param name="type">发券方</param>
        /// <param name="jsFunc">方法</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CatSendVoucherList)]
        public async Task<ActionResult> ListView(long mallId, string ruleNo, string ruleName, string name, Enum.VerificationType type, long ShopId, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tupleItem = await catSendSer.GetList_Async(mallId: mallId, shopId: ShopId, ruleNo: ruleNo, ruleName: ruleName, name: name, type: type, pageIndex: pageIndex, pageSize: pageSize);

            if (tupleItem.Item1.Count > 0)
            {
                var putIDList = tupleItem.Item1.Select(o => o.PICMID).ToList();

                ViewBag.PutList = await putinSer.GetList(tupleItem.Item1);

                ViewBag.CatPutList = await catPutMSer.GetListByPICMIDList(putIDList);

                var ruleIDList = tupleItem.Item1.Select(o => o.CardVoucherRuleID).ToList();

                ViewBag.RuleList = cardRuleSer.GetListByMallIDAndIDs(mallId, ruleIDList);
                ViewBag.MemberCardList = await catSendSer.GetMemberCardList(mallId);
            }
            ViewBag.List = tupleItem.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            ViewBag.operationRecord = CheckLoginUtil.IsHasPermission(PermissionList.cv_OperationRecord);
            return View();
        }

        /// <summary>
        /// 修改剩余库存
        /// </summary>
        /// <param name="id"></param>
        /// <param name="putCount">修改剩余库存，增加正数，减少负数</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CatSendVoucherEdit)]
        public async Task<JsonResult> UpdatePut(long id, int putCount)
        {
            bool success = false; string mess = string.Empty;
            var entity = await catSendSer.GetByID(id: id);
            if (entity != null)
            {
                if (putCount > 999999999)
                {
                    return Json(new { success = success, mess = "库存值不能大于999999999" });
                }
                if (entity.PICMID > 0)
                {
                    var list = new List<CatSendCoupon>();
                    //设置增加或减少库存数据,不是增加或减少后的库存
                    entity.StoreCount = putCount;
                    list.Add(entity);
                    //卡券系统投放
                    var param = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam();
                    param.MallID = entity.MallID;
                    param.UserID = Identity.CMSUser.ID;
                    param.UserName = Identity.CMSUser.Name;
                    var updateCoupon = CouponV2PutIn(list);
                    param.UpdatePutInCoupon = updateCoupon;
                    var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(param);
                    if (result.Code != Coupon.API.ClientCode.APIClientCode.Success || (result.Data != null && !string.IsNullOrEmpty(result.Data.FailKey)))
                    {
                        success = false;
                        mess = result.Message;
                    }
                    else
                    {
                        //成功后，修改猫管家投放
                        var modifyEn = await catPutMSer.ModifyManage(mallId: entity.MallID, picmid: entity.PICMID, storeCount: putCount);
                        if (modifyEn != null)//投放成功就添加投放记录
                        {
                            //增加投放记录
                            if (putCount > 0)
                            {
                                await AddOpeartionRecord(entity, CatOperatorType.AddDelivery, putCount);
                            }
                            else
                            {

                                await AddOpeartionRecord(entity, CatOperatorType.ReduceDelivery, 0 - putCount);
                            }
                            success = true;
                        }
                        else//投放不成功，回滚卡券系统投放
                        {
                            await AddOpeartionRecord(entity, CatOperatorType.ReduceDelivery, 0 - putCount);

                            //回滚卡券系统投放
                            var rollbackList = new List<CatSendCoupon>();
                            //设置增加或减少库存数据,不是增加或减少后的库存,这里是回滚取反
                            entity.StoreCount = 0 - putCount;
                            rollbackList.Add(entity);
                            var rollbackParam = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam();
                            rollbackParam.MallID = entity.MallID;
                            rollbackParam.UserID = Identity.CMSUser.ID;
                            rollbackParam.UserName = Identity.CMSUser.Name;
                            var updateCouponRollback = CouponV2PutIn(rollbackList);
                            rollbackParam.UpdatePutInCoupon = updateCouponRollback;
                            await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(rollbackParam);
                            return Json(new { success = false, mess = "冻结之后库存不足以减少" });
                        }
                    }
                }
                else
                {
                    mess = "投放ID错误";
                }
            }
            else
            {
                mess = "错误，联系管理员";
            }
            return Json(new { success = success, mess = mess });
        }

        /// <summary>
        /// 修改稿商场用户信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="joinMUIDList"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CatSendVoucherEdit)]
        public async Task<JsonResult> UpdateMallUser(long id, string joinMUIDList)
        {
            //通过ID修改商场用户信息
            List<JoinMallUser> mallUserlist = JsonConvert.DeserializeObject<List<JoinMallUser>>(joinMUIDList);
            //根据ID查询
            var couponEn = await catSendSer.GetByID(id);
            if (couponEn != null)
            {
                bool isExists = await catSendSer.IsExists(id: id, mid: couponEn.MallID, cvid: couponEn.CardVoucherRuleID, type: VerificationType.MallVerification, joinShopList: null, joinMallUserList: mallUserlist, attributeType: null);
                if (isExists)
                {
                    return Json(new { success = false, mess = "存在商场用户已增加过该券" });
                }
                bool isSure = await catSendSer.UpdateMallUsrList(id: id, list: mallUserlist, uid: Identity.CMSUser.ID, operatorN: Identity.CMSUser.Name);
                if (!isSure)
                {
                    return Json(new { success = false, mess = "修改失败" });
                }
                else
                {
                    //增加了哪些用户         // 减少了哪些用户
                    var addUserName = ""; var reduceUserName = "";
                    foreach (var item in mallUserlist)
                    {
                        var findEn = couponEn.JoinMallUserIDList.Find(x => x.ID == item.ID);
                        if (findEn == null)
                            addUserName += "," + item.UName;
                    }
                    foreach (var item in couponEn.JoinMallUserIDList)
                    {
                        var findEn = mallUserlist.Find(x => x.ID == item.ID);
                        if (findEn == null)
                            reduceUserName += "," + item.UName;
                    }
                    if (!string.IsNullOrEmpty(addUserName))
                        addUserName = addUserName.Substring(1);
                    if (!string.IsNullOrEmpty(reduceUserName))
                        reduceUserName = reduceUserName.Substring(1);
                    //添加
                    if (!string.IsNullOrEmpty(addUserName) && addUserName.Split(',').Length > 0)
                    {
                        var arr = addUserName.Split(',');
                        for (var i = 0; i < arr.Length; i++)
                        {
                            await AddOpeartionRecord(entity: couponEn, opType: CatOperatorType.AddUser, opTotal: 0, userName: arr[i]);
                        }
                    }
                    //减少
                    if (!string.IsNullOrEmpty(reduceUserName) && reduceUserName.Split(',').Length > 0)
                    {
                        var arr = reduceUserName.Split(',');
                        for (var i = 0; i < arr.Length; i++)
                        {
                            await AddOpeartionRecord(entity: couponEn, opType: CatOperatorType.ReduceUser, opTotal: 0, userName: arr[i]);
                        }
                    }

                    return Json(new { success = true });
                }
            }
            else
            {
                return Json(new { success = false, mess = "发券信息不存在！" });
            }
        }

        ///// <summary>
        ///// 修改商户信息--暂时先不支持修改
        ///// </summary>
        ///// <param name="id"></param>
        ///// <param name="joinShopList"></param>
        ///// <returns></returns>
        //[CheckPermission(PermissionList.cv_CatSendVoucherEdit)]
        //public async Task<JsonResult> UpdateShop(long id, string joinShopList)
        //{
        //    List<JoinShop> shopList = JsonConvert.DeserializeObject<List<JoinShop>>(joinShopList);
        //    if (shopList == null || shopList.Count == 0)
        //    {
        //        return Json(new { success = false, mess = "请选择商户" });
        //    }
        //    if (shopList.Count > 1)
        //    {
        //        return Json(new { success = false, mess = "商户发券只能选择一个商户" });
        //    }
        //    var newShop = shopList[0];
        //    var couponEn = await catSendSer.GetByID(id);
        //    if (couponEn != null)
        //    {
        //        bool isExists = await catSendSer.IsExists(id: id, mid: couponEn.MallID, cvid: couponEn.CardVoucherRuleID, type: VerificationType.ShopVerification, joinShopList: new List<JoinShop> { newShop }, joinMallUserList: null, attributeType: couponEn.AttributeType);
        //        if (isExists)
        //        {
        //            return Json(new { success = false, mess = "存在商户已增加过该券" });
        //        }
        //        bool isSure = await catSendSer.UpdateShop(id: id, shop: newShop, uid: Identity.CMSUser.ID, operatorN: Identity.CMSUser.Name);
        //        if (!isSure)
        //        {
        //            return Json(new { success = false, mess = "修改失败" });
        //        }
        //        // 旧商户减少
        //        if (couponEn.JoinShop != null && couponEn.JoinShop.ID != newShop.ID)
        //        {
        //            await AddOpeartionRecord(entity: couponEn, opType: CatOperatorType.ReduceUser, opTotal: 0, userName: couponEn.JoinShop.Name);
        //        }
        //        // 新商户增加
        //        await AddOpeartionRecord(entity: couponEn, opType: CatOperatorType.AddUser, opTotal: 0, userName: newShop.Name);
        //        return Json(new { success = true });
        //    }
        //    else
        //    {
        //        return Json(new { success = false, mess = "发券信息不存在！" });
        //    }
        //}

        /// <summary>
        /// 修改每人最多领取
        /// </summary>
        /// <param name="id"></param>
        /// <param name="putCount"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CatSendVoucherEdit)]
        public async Task<JsonResult> UpdateEPCount(long id, int epCount)
        {
            bool success = false; string mess = string.Empty;
            if (epCount < 0 || epCount > 999999999)
            {
                mess = "每人最多领取数量不能大于999999999";
                return Json(new { success = success, mess = mess });
            }
            var entity = await catSendSer.GetByID(id: id);
            if (entity != null)
            {
                if (entity.PICMID > 0)
                {
                    var list = new List<CatSendCoupon>();
                    entity.EPMaxGet = epCount;
                    list.Add(entity);
                    //卡券系统投放
                    var param = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam();
                    param.MallID = entity.MallID;
                    param.UserID = Identity.CMSUser.ID;
                    param.UserName = Identity.CMSUser.Name;
                    var updateCoupon = CouponV2PutIn(list);
                    updateCoupon.ForEach(x => x.StoreCount = 0);//设置为0说明不是去修改库存，默认是有值的
                    param.UpdatePutInCoupon = updateCoupon;
                    var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(param);
                    if (result.Code != Coupon.API.ClientCode.APIClientCode.Success || (result.Data != null && !string.IsNullOrEmpty(result.Data.FailKey)))
                    {
                        success = false;
                        mess = result.Message;
                    }
                    else
                    {
                        var isSuccess = await catSendSer.UpdateEPMaxGet(id: entity.ID, maxGet: epCount);
                        if (isSuccess)
                        {
                            await AddOpeartionRecord(entity, CatOperatorType.UpdateEPMax, epCount);
                        }
                        success = true;
                    }
                }
                else
                {
                    mess = "投放ID错误";
                }
            }
            else
            {
                mess = "错误，联系管理员";
            }
            return Json(new { success = success, mess = mess });
        }

        /// <summary>
        /// 修改券领取限制
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isOpen">是否开启领取限制</param>
        /// <param name="limitType">限制类型：1=会员即可领取 2=限会员卡级领取</param>
        /// <param name="memberCardIds">逗号分隔的会员卡ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CatSendVoucherEdit)]
        public async Task<JsonResult> UpdateCouponReceiveLimit(long id, bool isOpen, int limitType, string memberCardIds)
        {
            bool success = false; string mess = string.Empty;
            if (isOpen && limitType == 2 && string.IsNullOrWhiteSpace(memberCardIds))
            {
                mess = "请选择会员卡类型";
                return Json(new { success = success, mess = mess });
            }
            var entity = await catSendSer.UpdateCouponReceiveLimit(id, isOpen, limitType, memberCardIds, Identity.CMSUser.ID, Identity.CMSUser.Name);
            if (entity != null)
            {
                success = true;
            }
            else
            {
                mess = "错误，联系管理员";
            }
            return Json(new { success = success, mess = mess });
        }

        /// <summary>
        /// 修改每人每天最多领取
        /// </summary>
        /// <param name="id"></param>
        /// <param name="putCount"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CatSendVoucherEdit)]
        public async Task<JsonResult> UpdateEPedCount(long id, int epedCount)
        {
            bool success = false; string mess = string.Empty;
            if (epedCount < 0 || epedCount > 999999999)
            {
                mess = "每人每天最多领取数量不能大于999999999";
                return Json(new { success = success, mess = mess });
            }
            var entity = await catSendSer.GetByID(id: id);
            if (entity != null)
            {
                if (entity.PICMID > 0)
                {
                    var list = new List<CatSendCoupon>();
                    entity.EPEDMaxGet = epedCount;
                    list.Add(entity);

                    //卡券系统投放
                    var param = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam();
                    param.MallID = entity.MallID;
                    param.UserID = Identity.CMSUser.ID;
                    param.UserName = Identity.CMSUser.Name;
                    var updateCoupon = CouponV2PutIn(list);
                    updateCoupon.ForEach(x => x.StoreCount = 0);//设置为0说明不是去修改库存，默认是有值的
                    param.UpdatePutInCoupon = updateCoupon;
                    var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(param);
                    if (result.Code != Coupon.API.ClientCode.APIClientCode.Success || (result.Data != null && !string.IsNullOrEmpty(result.Data.FailKey)))
                    {
                        success = false;
                        mess = result.Message;
                    }
                    else
                    {
                        var isSuccess = await catSendSer.UpdateEPedMaxGet(id: entity.ID, maxGet: epedCount);
                        if (isSuccess)
                        {
                            await AddOpeartionRecord(entity, CatOperatorType.UpdateEPEDMax, epedCount);
                        }
                        success = true;
                    }
                }
                else
                {
                    mess = "投放ID错误";
                }
            }
            else
            {
                mess = "错误，联系管理员";
            }
            return Json(new { success = success, mess = mess });
        }


        /// <summary>
        /// 修改每日最多发放
        /// </summary>
        /// <param name="id"></param>
        /// <param name="putCount"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CatSendVoucherEdit)]
        public async Task<JsonResult> UpdateEDMaxSendCount(long id, int? edMaxSend)
        {
            bool success = false; string mess = string.Empty;
            if (edMaxSend != null && (edMaxSend < 0 || edMaxSend > 999999999))
            {
                mess = "每日最多发放数量不能大于999999999";
                return Json(new { success = success, mess = mess });
            }
            var entity = await catSendSer.GetByID(id: id);
            if (entity != null)
            {
                if (entity.PICMID > 0)
                {
                    var list = new List<CatSendCoupon>();
                    entity.EDMaxSend = edMaxSend;
                    list.Add(entity);

                    //卡券系统投放
                    var param = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam();
                    param.MallID = entity.MallID;
                    param.UserID = Identity.CMSUser.ID;
                    param.UserName = Identity.CMSUser.Name;
                    var updateCoupon = CouponV2PutIn(list);
                    updateCoupon.ForEach(x => x.StoreCount = 0);//设置为0说明不是去修改库存，默认是有值的
                    param.UpdatePutInCoupon = updateCoupon;
                    var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(param);
                    if (result.Code != Coupon.API.ClientCode.APIClientCode.Success || (result.Data != null && !string.IsNullOrEmpty(result.Data.FailKey)))
                    {
                        success = false;
                        mess = result.Message;
                    }
                    else
                    {
                        var isSuccess = await catSendSer.UpdateEdMaxSend(id: entity.ID, edMaxSend);
                        if (isSuccess)
                        {
                            int opTotal = edMaxSend.HasValue ? edMaxSend.Value : 0;
                            await AddOpeartionRecord(entity, CatOperatorType.UpdateEDMaxSend, opTotal);
                        }
                        success = true;
                    }
                }
                else
                {
                    mess = "投放ID错误";
                }
            }
            else
            {
                mess = "错误，联系管理员";
            }
            return Json(new { success = success, mess = mess });
        }

        #endregion

        #region 券操作记录
        /// <summary>
        /// 新增操作记录
        /// </summary>
        /// <param name="entity">对象</param>
        /// <param name="opType">操作类型</param>
        /// <param name="opTotal">操作数量</param>
        /// <param name="userName">增加减少人</param>
        /// <returns></returns>
        private async Task AddOpeartionRecord(CatSendCoupon entity, CatOperatorType opType, int opTotal, string userName = "")
        {
            var operationRecordModel = new CatOperationRecord();
            operationRecordModel.CatSendID = entity.ID;
            operationRecordModel.CardVoucherRuleID = entity.CardVoucherRuleID;
            operationRecordModel.CardVoucherRuleName = entity.CardVoucherRuleName;
            operationRecordModel.CardVoucherRuleNO = entity.CardVoucherRuleNO;
            operationRecordModel.MallID = entity.MallID;
            operationRecordModel.OperatorID = Identity.CMSUser.ID;
            operationRecordModel.OperatorName = Identity.CMSUser.Name;
            operationRecordModel.OperatorTotal = opTotal;
            operationRecordModel.OperatorType = opType;
            operationRecordModel.OperatTime = DateTime.Now;
            operationRecordModel.Verification = entity.Verification;
            if (opType == CatOperatorType.AddUser || opType == CatOperatorType.ReduceUser)
            {
                operationRecordModel.VerificationName = userName;
            }
            else
            {
                operationRecordModel.VerificationName = entity.Verification == VerificationType.MallVerification ? (string.Join(",", entity.JoinMallUserIDList.Select(o => o.UName).ToList())) : entity.JoinShop.Name;
            }
            await catOpeartionRSer.Insert_Async(operationRecordModel);
        }

        #endregion

        #region 券操作记录列表
        /// <summary>
        /// 券操作列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_OperationRecord)]
        public ActionResult OpRecordList(long mallId, long catSendID)
        {
            ViewBag.MallID = mallId;
            ViewBag.DownloadUrl = GetExcelDownloadCenterUrl(mallId);
            ViewBag.CatSendID = catSendID;
            ViewBag.operationRecordExport = CheckLoginUtil.IsHasPermission(PermissionList.cv_OperationRecordExport);
            return View();
        }

        /// <summary>
        /// 券操作列表
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="opType">操作类型</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="jsFunc">方法</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_OperationRecord)]
        public async Task<ActionResult> OpRecordListView(long mallId, long catSendID, CatOperatorType? opType, DateTime? startTime, DateTime? endTime, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tupleItem = await catOpeartionRSer.GetList_Async(mallId: mallId, catSendID: catSendID, opType: opType, startTime: startTime, endTime: endTime, pageIndex: pageIndex, pageSize: pageSize);
            ViewBag.List = tupleItem.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }

        #endregion

        #region  编辑商场基础配置
        /// <summary>
        /// 编辑商场基础配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_QrCodeDays)]
        public async Task<ActionResult> MallConfig(long mallId)
        {
            ViewBag.MallID = mallId;
            ViewBag.ConfiEntity = await catCouponConfigService.GetByMallID(mallID: mallId);
            //获取商场基础配置
            var mallConfig = await catMallMiniAppConfigService.GetByMallID(mallId);
            if (mallConfig == null)
            {
                mallConfig = new CatMallMiniAppConfig()
                {
                    MallID = mallId,
                    MsgTitle = "恭喜您已获得优惠券,赶快点击领取吧!",
                    FileUrl = CatCouponCacheConfig.Get("SendCoupon_WXCallback_PicUrl"),
                    NotifyType = MsgNotifyType.ImageText,
                    MiniFileUrl = CatCouponCacheConfig.Get("SendCoupon_WXCallback_PicUrl")
                };
            }
            ViewBag.MallConfig = mallConfig;
            ViewBag.WxMiniApps = await catCouponConfigService.GetMiniAppListByMallId(mallId);

            return View();
        }

        /// <summary>
        /// 修改猫管家基础配置
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="days">天数</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_QrCodeDays)]
        public async Task<JsonResult> MallConfigPost(long mallId, int days, string formData)
        {
            //保存猫管家小程序配置
            if (!string.IsNullOrEmpty(formData))
            {
                formData = WebUtility.UrlDecode(formData);
                var config = JsonConvert.DeserializeObject<CatMallMiniAppConfig>(formData);

                //验证参数
                if (string.IsNullOrEmpty(config.FileUrl) || mallId <= 0)
                {
                    return Json(new { success = false, msg = "参数错误" });
                }
                DateTime now = DateTime.Now;
                config.UpdateUserID = Identity.CMSUser.ID;
                config.Updator = Identity.CMSUser.Name;//创建人 
                config.UpdateTime = now;
                config.MallID = mallId;
                var origin = await catMallMiniAppConfigService.GetByMallID(config.MallID);
                if (origin != null)
                {
                    config.Version = ++origin.Version;
                    config.ID = origin.ID;
                    //判断是否更新素材Id
                    if (origin.MiniFileUrl != config.MiniFileUrl || string.IsNullOrEmpty(config.ThumbMediaId))
                    {
                        //这个方法写的不好，后续换成使用webapi接口，使用exception统一处理
                        try
                        {
                            //获取素材Id
                            config.ThumbMediaId = await mallNewsMsgService.GetMediaId(mallId, "http:" + ImageUtility.GetPhotoByUrl(config.MiniFileUrl, 260, 206, PhotoResizeTypeEnum.WidthBase));
                        }
                        catch (Exception ex)
                        {
                            return Json(new { success = false, reason = ex.Message });
                        }
                    }
                }
                await catMallMiniAppConfigService.SaveConfig(config);
            }
            //设置长效二维码的天数
            await catCouponConfigService.ModifyQrCodeTime(mallID: mallId, days: days);
            return Json(new { success = true });
        }
        #endregion

        #region 发券记录
        /// <summary>
        /// 发券记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_SendVoucherRecordExport)]
        public ActionResult RecordList(long mallId)
        {
            ViewBag.mallID = mallId;
            ViewBag.DownloadUrl = GetExcelDownloadCenterUrl(mallId);
            ViewBag.sendVoucherRecordExport = CheckLoginUtil.IsHasPermission(PermissionList.cv_SendVoucherRecordExport);
            return View();
        }

        private string GetExcelDownloadCenterUrl(long mallId)
        {
            string url = string.Format(WebConfig.DownloadCenterUrl, mallId);
            return url;
        }
        /// <summary>
        /// 发券记录
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="vcode">券码</param>
        /// <param name="verType">发券方</param>
        /// <param name="verficationName">放权fang名称</param>
        /// <param name="nickName">用户昵称</param>
        /// <param name="phone">手机号</param>
        /// <param name="userCard">会员卡号</param>
        /// <param name="sendType">发券方式</param>
        /// <param name="sendResult">发券结果</param>
        /// <param name="startTime">发券开始时间</param>
        /// <param name="endTime">发券结束时间</param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_SendVoucherRecordExport)]
        public async Task<ActionResult> RecordListView(long mallId, string cvrNo, VerificationType? verType, string verficationName, string sendName, string phone, string userCard, CatSendCouponType? sendType, string sendResult, DateTime? startTime, DateTime? endTime, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tupleItem = await catSendCouponReSer.GetList_Async(mallId: mallId, cvrNo: cvrNo, verType: verType, verficationName: verficationName, sendName: sendName, phone: phone, userCard: userCard, sendType: sendType, sendResult: sendResult, startTime: startTime, endTime: endTime, pageIndex: pageIndex, pageSize: pageSize);

            ViewBag.List = tupleItem.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }

        #endregion

        #region 判断是否Int类型

        /// <summary>
        /// 判断是否Int类型
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private bool IsInt(string value)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(value, @"^[+-]?\d*$");
        }

        #endregion 

        #region 猫管家发券列表导出
        public async Task<JsonResult> CatSendVoucherListExport(long mallId, string ruleNo, long shopId, string ruleName, string name, Enum.VerificationType? type)
        {
            if (currentUser != null && currentUser.ID > 0 && MallID > 0)
            {
                var minute = WebConfig.Search_Minute;
                if (IsInt(minute))
                {
                    var _minute = Convert.ToInt32(minute);
                    var conditions = new BsonDocument();

                    #region 拼接条件

                    conditions.Add(nameof(CatSendCoupon.MallID), MallID);
                    conditions.Add(nameof(CatSendCoupon.ShopId), shopId);

                    if (!string.IsNullOrEmpty(ruleNo))
                    {
                        conditions.Add(nameof(CatSendCoupon.CardVoucherRuleNO), ruleNo);
                    }
                    if (!string.IsNullOrEmpty(ruleName))
                    {
                        conditions.Add(nameof(CatSendCoupon.CardVoucherRuleName), ruleName);
                    }
                    if (!string.IsNullOrEmpty(name))
                    {
                        //conditions.Add(nameof(CatSendCoupon.JoinShop) + "." + nameof(Mc.CardVoucher.Entity.JoinShop.Name), name);

                        conditions.AddRange(BsonDocument.Parse("{$or:[{\"JoinShop.Name\":\"" + name + "\"},{\"JoinMallUserIDList.UName\":\"" + name + "\"}]}"));
                    }
                    if (type.HasValue && (int)type.Value > 0)
                    {
                        conditions.Add(nameof(CatSendCoupon.Verification), type.Value);
                    }

                    #endregion

                    #region 查询条件是否在限定时间内再次查询
                    bool flag = await uetService.GetByTimeSlot(currentUser.ID, conditions.ToJson(), _minute, Enum.ExportTaskType.CatSendVoucherList);
                    if (flag)
                    {
                        return Json(new { success = true, mess = _minute + "分钟内已下载过" });
                    }
                    else
                    {
                        //UserExportTask entity = new UserExportTask();
                        //entity.QueryString = conditions.ToJson();
                        //entity.MallID = MallID;
                        //entity.UID = currentUser.ID;
                        //entity.ExportTaskType = ExportTaskType.CatSendVoucherList;
                        //entity.Status = ExportTaskStatus.Queue;
                        ////插入数据
                        //await uetService.TaskInsert(entity);

                        await exportExcelService.CreateExportTask(MallID, currentUser.ID, conditions.ToJson(), Mc.Mall.Enum.ExportExcelType.CatSendVoucherList);
                        return Json(new { success = true, mess = "请等待一段时间后去下载页面下载" });
                    }
                    #endregion
                }
                else
                {
                    return Json(new { success = false, mess = "配置文件分钟设置错误,请联系管理员" });
                }
            }
            else
            {
                return Json(new { success = false, mess = "查询条件错误" });
            }
        }
        #endregion

        #region 券操作列表导出
        /// <summary>
        /// 券操作列表导出
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="opType">操作类型</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns></returns>
        public async Task<JsonResult> OpRecordListExport(long mallId, long catSendID, CatOperatorType? opType, DateTime? startTime, DateTime? endTime)
        {
            if (currentUser != null && currentUser.ID > 0 && MallID > 0)
            {
                var minute = WebConfig.Search_Minute;
                if (IsInt(minute))
                {
                    var _minute = Convert.ToInt32(minute);
                    var conditions = new BsonDocument();

                    #region 拼接条件

                    conditions.Add(nameof(CatOperationRecord.MallID), MallID);

                    conditions.Add(nameof(CatOperationRecord.CatSendID), catSendID);

                    if (opType.HasValue && (int)opType.Value > 0)
                    {
                        conditions.Add(nameof(CatOperationRecord.OperatorType), opType.Value);
                    }

                    if (startTime.HasValue && endTime.HasValue)
                    {
                        var bson = BsonDocument.Parse("{ \"$gte\" : new Date(\"" + startTime.Value + "\"), \"$lte\" : new Date(\"" + endTime.Value + "\") }");
                        conditions.Add(nameof(CatOperationRecord.OperatTime), bson);
                    }
                    #endregion

                    #region 查询条件是否在限定时间内再次查询

                    bool flag = await uetService.GetByTimeSlot(currentUser.ID, conditions.ToJson(), _minute, Enum.ExportTaskType.OpRecordList);
                    if (flag)
                    {
                        return Json(new { success = true, mess = _minute + "分钟内已下载过" });
                    }
                    else
                    {
                        //UserExportTask entity = new UserExportTask();
                        //entity.QueryString = conditions.ToJson();
                        //entity.MallID = MallID;
                        //entity.UID = currentUser.ID;
                        //entity.ExportTaskType = ExportTaskType.OpRecordList;
                        //entity.Status = ExportTaskStatus.Queue;
                        ////插入数据
                        //await uetService.TaskInsert(entity);

                        await exportExcelService.CreateExportTask(MallID, currentUser.ID, conditions.ToJson(), Mc.Mall.Enum.ExportExcelType.OpRecordList);
                        return Json(new { success = true, mess = "请等待一段时间后去下载页面下载" });
                    }
                    #endregion
                }
                else
                {
                    return Json(new { success = false, mess = "配置文件分钟设置错误,请联系管理员" });
                }
            }
            else
            {
                return Json(new { success = false, mess = "查询条件错误" });
            }
        }
        #endregion

        #region 发券记录列表导出

        public async Task<JsonResult> RecordListExport(long mallId, string cvrNo, VerificationType? verType, string verficationName, string sendName, string phone, string userCard, CatSendCouponType? sendType, string sendResult, DateTime? startTime, DateTime? endTime)
        {
            if (currentUser != null && currentUser.ID > 0 && MallID > 0)
            {
                var minute = WebConfig.Search_Minute;
                if (IsInt(minute))
                {
                    var _minute = Convert.ToInt32(minute);
                    var filterJson = await catSendCouponReSer.GetListFilterJson(mallId, cvrNo, verType, verficationName, sendName, phone, userCard, sendType, sendResult, startTime, endTime);

                    #region 查询条件是否在限定时间内再次查询
                    bool flag = await exportExcelService.SearchByTimeSlot(currentUser.ID, filterJson, _minute, Mc.Mall.Enum.ExportExcelType.RecordList);
                    if (flag)
                    {
                        return Json(new { success = true, mess = _minute + "分钟内已下载过" });
                    }
                    else
                    {
                        await exportExcelService.CreateExportTask(MallID, currentUser.ID, filterJson, Mc.Mall.Enum.ExportExcelType.RecordList);

                        return Json(new { success = true, mess = "请等待一段时间后去下载页面下载" });
                    }
                    #endregion
                }
                else
                {
                    return Json(new { success = false, mess = "配置文件分钟设置错误,请联系管理员" });
                }
            }
            else
            {
                return Json(new { success = false, mess = "查询条件错误" });
            }
        }
        #endregion
    }
}