using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.Entity;
using Mc.Custom.Entity.ITC;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Enum;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class CustomPosController : BaseController<CustomCsTicketBonusBusiness>
    {
        #region 客服台积分
        /// <summary>
        /// 客服台积分列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.CsTicketBonusList)]
        public ActionResult CsTicketBonusList(long? mallID)
        {
            return View();
        }

        [HttpPost]
        [CheckPermission(Util.PermissionList.CsTicketBonusList)]
        public async Task<JsonResult> asyncITCGiftUnionActivity()
        {
            return Json(await baseBusiness.asyncITCGiftUnionActivity());
        }
        

        /// <summary>
        /// 客服台积分列表
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.CsTicketBonusList)]
        [HttpPost]
        public async Task<ActionResult> CsTicketBonusListView(long? mallId, string cardno, string mobile, DateTime? applytimestart, DateTime? applytimeend, PosTicketBonusStatus? status, int? verifyErrCode,string Giftdetails,string ActivityName,long? UnionNo, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var ITCDefaultPosNoConfig = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                ConfigKey = "ITCDefaultPosNo",
                MallID = ViewBag.mallID
            });
            if (ITCDefaultPosNoConfig.Code == 1 && ITCDefaultPosNoConfig.Data != null)
            {
                ViewBag.ITCDefaultPosNo = ITCDefaultPosNoConfig.Data.ConfigValue;
            }

            if (!mallId.HasValue)
            {
                mallId = Identity.MallID;
            }
            Tuple<List<CustomCsTicketBonus>, long> data = await baseBusiness.TupleList(mallId, cardno, mobile, applytimestart, applytimeend, status, verifyErrCode, Giftdetails, ActivityName, UnionNo, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }
        [HttpPost]
        [CheckPermission(Util.PermissionList.CsTicketBonusList)]
        public async Task<JsonResult> UserCsTicketBonusList(long mallid,long Uid,long noshowUnionId)
        {
            List<CustomCsTicketBonus> list=await baseBusiness.getByUserId(mallid, Uid, noshowUnionId);
            return Json(list);
        }
        /// <summary>
        /// 客服台积分导出
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.CsTicketBonusList)]
        public async Task<ActionResult> DownLoad(long? mallId, string cardno, string mobile, DateTime? applytimestart, DateTime? applytimeend, PosTicketBonusStatus? status, int? verifyErrCode, string Giftdetails,string ActivityName, long? UnionNo)
        {
            if (!mallId.HasValue)
            {
                mallId = Identity.MallID;
            }
            var tab = await baseBusiness.GetList(mallId, cardno, mobile, applytimestart, applytimeend, status, verifyErrCode, Giftdetails, ActivityName, UnionNo);

            #region 直接下载
            try
            {
                using (var stream = ExportUtil.Export(tab))
                {
                    var fileName = string.Format("ITC客服台积分换礼{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }

        public async Task<ActionResult> CsTicketBonusDetail(long? id,long? unionId)
        {
            var ITCDefaultPosNoConfig = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                ConfigKey = "ITCDefaultPosNo",
                MallID = ViewBag.mallID
            });
            if (ITCDefaultPosNoConfig.Code == 1 && ITCDefaultPosNoConfig.Data != null)
            {
                ViewBag.ITCDefaultPosNo = ITCDefaultPosNoConfig.Data.ConfigValue;
            }

            if (unionId.HasValue && unionId > 0)
            {
                ViewBag.model = await baseBusiness.GetByUnionId(unionId.Value, ViewBag.mallID);
            }
            else if (id.HasValue)
            {
                var model = await baseBusiness.GetById(id.Value);
                ViewBag.model = new List<CustomCsTicketBonus>() { model };
            }
            if (ViewBag.model != null)
            {
                ViewBag.IsRedeemgifts = ViewBag.model[0].IsRedeemgifts;
            }
            ViewBag.mallID = Identity.MallID;
            return View();
        }

        /// <summary>
        /// 客服台积分编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.ConsBonusHistoryEdit)]
        public async Task<ActionResult> CsTicketBonusEdit(long? id, bool? IsDefaultPosNo, long? uid)
        {
            ViewBag.DefaultCardNo = "SHKPIC";
            if(Identity.MallID== 10237)
            {
                ViewBag.DefaultCardNo = "";
            }
            if (uid.HasValue)
            {
                var user = await Mc.ClientUser.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
                {
                    MallID = ViewBag.mallID,
                    UserID = uid.Value
                });
                if (user.Code == 1 && user.Data != null)
                {
                    ViewBag.DefaultCardNo = user.Data.CardNo;
                }
            }
            if (IsDefaultPosNo.HasValue && IsDefaultPosNo.Value)
            {
                ViewBag.IsDefaultPosNo = true;
                var ITCDefaultPosNoConfig = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    ConfigKey = "ITCDefaultPosNo",
                    MallID = ViewBag.mallID
                });
                if (ITCDefaultPosNoConfig.Code == 1 && ITCDefaultPosNoConfig.Data != null)
                {
                    ViewBag.ITCDefaultPosNo = ITCDefaultPosNoConfig.Data.ConfigValue;
                }
            }
            else
            {
                ViewBag.IsDefaultPosNo = false;
            }
            ViewBag.currentuser = Identity.CMSUser.Name;
            return View();
        }

        public async Task<JsonResult> RefreshStatus(long UnionNo,long mallid)
        {
            var result =await baseBusiness.RefreshStatus(UnionNo, mallid);
            return Json(new { Result = result });
        }

        /// <summary>
        /// 通过
        /// </summary>
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.ConsBonusHistoryEdit)]
        [HttpPost]
        public async Task<ActionResult> DoCsTicketBonusEdit(CustomCsTicketBonus model)
        {
            bool flag = false;
            try
            {
                var msg = await baseBusiness.DoCsTicketBonusEdit(model, Identity.CMSUser.ID, Identity.CMSUser.Name);
                if (string.IsNullOrEmpty(msg.Item2))
                {
                    return Json(new { success = true, msg.Item1,id=msg.Item3 });
                }
                else
                {
                    return Json(new { success = false, err = msg.Item2 });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

        }

        #endregion


        /// <summary>
        /// 兑换礼品
        /// </summary>
        /// <param name="CsTicketBonusIncNo"></param>
        /// <param name="Giftdetails"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.ConsBonusHistoryEdit)]
        [HttpPost]
        public async Task<ActionResult> RedeemGifts(long id, long unionNo, string Giftdetails, long mallId, string ActivityName, string Remark,List<Dictionary<string,long>> giftIds,List<long> ActivityIds)
        {
            var result = await baseBusiness.RedeemGifts(id,unionNo, Giftdetails,mallId, ActivityName, Remark,giftIds, ActivityIds, Identity.CMSUser.ID, Identity.CMSUser.Name);
            return Json(new { success = result.Item1, msg = result.Item2 });
        }

        [CheckPermission(Util.PermissionList.ConsBonusHistoryEdit)]
        [HttpPost]
        public async Task<ActionResult> saveGiftRecord(List<giftRecord> giftRecords, long id)
        {
            var result = await baseBusiness.saveGiftRecord(giftRecords,id, Identity.CMSUser.ID, Identity.CMSUser.Name);
            return Json(new { success = result.Item1, msg = result.Item2 });
        }

        [CheckPermission(Util.PermissionList.ConsBonusHistoryEdit)]
        [HttpPost]
        public async Task<JsonResult> ListGiftOrActivity( long MallID,string name, int limit = 0)
        {
            var result = await baseBusiness.ListGiftOrActivity(MallID, name, limit);
            return Json(new { success = string.IsNullOrEmpty(result.Item1), msg = result.Item1,result= result.Item2, giftResult = result.Item3 });
        }

        [CheckPermission(Util.PermissionList.ConsBonusHistoryEdit)]
        [HttpPost]
        public async Task<JsonResult> SaveGiftOrActivity(ITCGiftOrActivity iTCGiftOrActivity)
        {
            var result = await baseBusiness.SaveGiftOrActivity(iTCGiftOrActivity);
            return Json(new { success = result.Item2, msg = result.Item1 });
        }

        [CheckPermission(Util.PermissionList.ConsBonusHistoryEdit)]
        [HttpPost]
        public async Task<JsonResult> DelGiftOrActivity(long id)
        {
            var result = await baseBusiness.DelGiftOrActivity(id);
            return Json(new { success = result.Item2, msg = result.Item1 });
        }

        [CheckPermission(Util.PermissionList.ConsBonusHistoryEdit)]
        [HttpPost]
        public async Task<JsonResult> ITCGiftUnionActivities(long mallid)
        {
            var result = await baseBusiness.ITCGiftUnionActivities(mallid);
            return Json(new { Success = result.Item1, Data = result.Item2, Message = result.Item3 });
        }

        [CheckPermission(Util.PermissionList.ConsBonusHistoryEdit)]
        [HttpPost]
        public async Task<JsonResult> EditGiftExchangeRemark(long id,string GiftExchangeRemark)
        {
            var result = await baseBusiness.EditGiftExchangeRemark(id, GiftExchangeRemark);
            return Json(new { Success = result.Item1, Message = result.Item2 });
        }

        [CheckPermission(Util.PermissionList.ConsBonusHistoryEdit)]
        [HttpPost]
        public async Task<JsonResult> UpUnionNo(long unionId,List<long> ids)
        {
            var result = await baseBusiness.UpUnionNo(unionId, ids);
            return Json(new { success = result.Item1, Message = result.Item2 });
        }


        [CheckPermission(Util.PermissionList.ConsBonusHistoryEdit)]
        [HttpPost]
        public async Task<JsonResult> CancelRelation(long id,long MallId)
        {
           
            var result = await baseBusiness.CancelRelation(MallId, id);
            return Json(new { success = result.Item1, Message = result.Item2 });
        }

        /// <summary>
        /// 客服台积分日志
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.CsTicketBonusList)]
        [HttpPost]
        public async Task<ActionResult> CsTicketBonusListLogView(long mallId, long id)
        {
            List<CustomCsTicketBonusLog> data = await baseBusiness.getCustomCsTicketBonusLog(mallId, id);
            return View(data);
        }
    }
}