using Mc.Custom.Entity.Coupons;
using Mc.Custom.Entity.ZDGC;
using Mc.Custom.Enum.Coupon;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.Business.Coupons;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models.Coupon;
using Mc.Custom.MP.WebSite.Models.Customer;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Code;
using Newtonsoft.Json;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class CouponsController : BaseController
    {
        #region 参数
        const string MallExConfigKey_ConsumeCouponReflush = "CustomService_ComsumeCouponStatistics_Reflush";
        #endregion

        #region 成都仁恒
        [CheckPermission(PermissionList.ChengDuYanlordConsumeCouponList)]
        public async Task<ActionResult> ConsumeCouponList(long mallId)
        {
            var exReflushConfig = await MallExtentionConfigBusiness.GetMallExtentionConfig(mallId, MallExConfigKey_ConsumeCouponReflush);
            if (exReflushConfig != null && (!string.IsNullOrEmpty(exReflushConfig.ConfigValue)))
            {
                var flushSetting = JsonConvert.DeserializeObject<Mc.Custom.ClientApp.Service.ContractModel.CDRH.CDRHComsumeCouponReflushConfigModel>(exReflushConfig.ConfigValue);
                if (flushSetting != null)
                {
                    ViewBag.exReflushStartTime = flushSetting.StartTime.ToString("yyyy-MM-dd HH:mm:ss");
                    ViewBag.exReflushEndTime = flushSetting.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
                }
            }
            return View();
        }

        [CheckPermission(PermissionList.ChengDuYanlordConsumeCouponList)]
        [HttpPost]
        public async Task<ActionResult> ConsumeCouponListView(long mallId, string jsFunc, long uid = 0, string cardNo = "", string mobile = "", string tradeSerialNo = "", double tradeAmount = 0, DateTime? startTime = null, DateTime? endTime = null, string shopName = "", string sId = "", string couponName = "", double couponAmount = 0, double deductible = 0, int pageIndex = 1, int pageSize = 10, int status = 0)
        {
            long shopId = 0;
            if (!string.IsNullOrEmpty(sId))
            {
                if (!long.TryParse(sId, out shopId))
                {
                    shopId = -1;
                }
                if (shopId == 0)
                {
                    shopId = -1;
                }
            }
            var tuple = await ConsumeCouponBusiness.GetListAsync(mallId: mallId, uid: uid, cardNo: cardNo, mobile: mobile, tradeSerialNo: tradeSerialNo, tradeAmount: tradeAmount, shopId: shopId, shopName: shopName, startTime: startTime, endTime: endTime, pageIndex: pageIndex, pageSize: pageSize, deductible: deductible, couponName: couponName, couponAmount: couponAmount, status: status);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");

            ViewBag.DataList = tuple.Item1;
            ViewBag.pager = pager;
            return View();
        }

        [CheckPermission(PermissionList.ChengDuYanlordConsumeCouponList)]
        public async Task<ActionResult> ExportConsumeCouponList(long mallId, string jsFunc, long uid = 0, string cardNo = "", string mobile = "", string tradeSerialNo = "", double tradeAmount = 0, DateTime? startTime = null, DateTime? endTime = null, string shopName = "", string sId = "", string couponName = "", double couponAmount = 0, double deductible = 0, int pageIndex = 1, int pageSize = 100000, int status = 0)
        {
            #region 下载通过服务器端任务

            //var taskID = RunExportAccountFinalData(search);
            //return Json(new { taskID = taskID });

            #endregion

            #region 直接下载
            try
            {
                long shopId = 0;
                if (!string.IsNullOrEmpty(sId))
                {
                    if (!long.TryParse(sId, out shopId))
                    {
                        shopId = -1;
                    }
                    if (shopId == 0)
                    {
                        shopId = -1;
                    }
                }
                var tuple = await ConsumeCouponBusiness.GetListAsync(mallId: mallId, uid: uid, cardNo: cardNo, mobile: mobile, tradeSerialNo: tradeSerialNo, tradeAmount: tradeAmount, shopId: shopId, shopName: shopName, startTime: startTime, endTime: endTime, pageIndex: pageIndex, pageSize: pageSize, deductible: deductible, couponName: couponName, couponAmount: couponAmount, status: status);

                using (var stream = new ExportUtil().Export(GetExchangeRecordDataTable(tuple.Item1)))
                {
                    var fileName = string.Format("消费发券信息 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }

        /// <summary>
        /// 导出信息
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        private static DataTable GetExchangeRecordDataTable(List<ConsumeCouponInfo> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("编号", typeof(string));
            dt.Columns.Add("流水号", typeof(string));
            dt.Columns.Add("店铺名", typeof(string));
            dt.Columns.Add("店铺ID", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("交易时间", typeof(string));
            dt.Columns.Add("交易金额(元)", typeof(string));
            dt.Columns.Add("券名", typeof(string));
            dt.Columns.Add("券码", typeof(string));
            dt.Columns.Add("满减条件(元)", typeof(string));
            dt.Columns.Add("面值(元)", typeof(string));
            dt.Columns.Add("核销商户", typeof(string));
            dt.Columns.Add("券状态", typeof(string));

            if (list != null)
            {
                foreach (var consume in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["编号"] = consume.UID;
                    dr["流水号"] = consume.TradeSerialNo;
                    dr["店铺名"] = consume.ShopName;
                    dr["店铺ID"] = consume.ShopID;
                    dr["手机号"] = consume.Mobile;
                    dr["会员卡号"] = consume.CardNo;
                    dr["交易时间"] = consume.TradeTime.Value.ToLocalTime();
                    dr["交易金额(元)"] = consume.TradeAmount;
                    dr["券名"] = consume.CouponName;
                    dr["券码"] = consume.VCode;
                    dr["满减条件(元)"] = consume.Deductible;
                    dr["面值(元)"] = consume.CouponAmount;
                    dr["核销商户"] = consume.OperatorShopName ?? "";
                    switch (consume.CouponStatus)
                    {
                        case 1:
                            dr["券状态"] = "已使用";
                            break;
                        case 2:
                            dr["券状态"] = "已过期";
                            break;
                        case 3:
                            dr["券状态"] = "未使用";
                            break;
                        case 4:
                            dr["券状态"] = "转赠";
                            break;
                        case 5:
                            dr["券状态"] = "领取撤销(券作废)";
                            break;
                        case 6:
                            dr["券状态"] = "废弃";
                            break;
                    }

                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        [CheckPermission(PermissionList.ChengDuYanlordConsumeCouponListAdmin)]
        [HttpPost]
        public async Task<ActionResult> SetReflushConsumeCoupon(long mallId, DateTime startTime, DateTime endTime)
        {
            var flushSetting = new Mc.Custom.ClientApp.Service.ContractModel.CDRH.CDRHComsumeCouponReflushConfigModel()
            {
                MallID = mallId,
                StartTime = startTime,
                EndTime = endTime,
                RunData = DateTime.Now.AddDays(1).Date,
            };
            await MallExtentionConfigBusiness.UpdateConfig(new Entity.MallExtentionConfig.MallExtentionConfig()
            {
                MallID = mallId,
                ConfigKey = MallExConfigKey_ConsumeCouponReflush,
                ConfigValue = JsonConvert.SerializeObject(flushSetting),
                UpdatorID = Identity.CMSUser.ID,
                Updator = Identity.CMSUser.Name,
                UpdateTime = DateTime.Now,
                Status = Mall.Enum.Status.Normal,
            }, false);
            return Json(new { code = 1 });
        }

        [CheckPermission(PermissionList.ChengDuYanlordConsumeCouponListAdmin)]
        [HttpPost]
        public async Task<ActionResult> ConsumeCouponListDistinct(long mallId, DateTime startTime, DateTime endTime)
        {
            var list = await ConsumeCouponBusiness.GetListAsync(mallId, startTime: startTime, endTime: endTime);
            var newListDic = new Dictionary<string, ConsumeCouponInfo>();
            var removeIds = new HashSet<long>();
            foreach (var item in list)
            {
                var key = $"{item.CouponID}_{item.UID}_{item.ShopID}_{item.TradeSerialNo}_{item.TradeTime}_{item.TradeAmount}";
                if (newListDic.ContainsKey(key))
                {
                    if (item.ID < newListDic[key].ID)
                    {
                        removeIds.Remove(newListDic[key].ID);
                        removeIds.Add(item.ID);
                        newListDic[key] = item;
                    }
                    else
                    {
                        removeIds.Add(item.ID);
                    }
                }
                else
                {
                    newListDic.Add(key, item);
                }
            }
            await ConsumeCouponBusiness.RemoveListAsync(removeIds.ToList());
            return Content(removeIds.Count.ToString());
        }

        [CheckPermission(PermissionList.ChengDuYanlordConsumeCouponListAdmin)]
        [HttpPost]
        public async Task<ActionResult> ConsumeCouponListRemove(long mallId, long couponId)
        {
            await ConsumeCouponBusiness.Remove(mallId, couponId);
            return Content("over");
        }

        #endregion


        public ActionResult BonusGiftCouponList()
        {
            return View();
        }

        public async Task<ActionResult> BonusGiftCouponListView(long mallid, string jsFunc, string giftName, DateTime? startTime = null, DateTime? endTime = null, int pageIndex = 1, int pageSize = 10)
        {
            var tuple = await GetBonusGiftCoupons(mallid, giftName, startTime, endTime, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item3, jsFunc + "({0})");

            ViewBag.DataList = tuple.Item4;
            ViewBag.pager = pager;
            ViewBag.Error = tuple.Item2;
            ViewBag.Code = tuple.Item1;
            return View();
        }


        private static async Task<Tuple<int, string, long, List<BonusGiftCoupon>>> GetBonusGiftCoupons(long mallid, string giftName, DateTime? startTime = null, DateTime? endTime = null, int pageIndex = 1, int pageSize = 10)
        {
            var orderRes = await Mc.Gift.Client.APIClient.GetInstance.GetMallOrderList(new Gift.ClientApp.Service.ContractModel.MallGiftOrderListRequest()
            {
                MallID = mallid,
                PageIndex = pageIndex,
                PageSize = pageSize,
                GiftName = giftName,
                StartTime = startTime,
                EndTime = endTime,
                Status = (int)Mc.Gift.Enum.OrderStatus.Success,
            });
            if (orderRes.Code != 1)
            {
                return new Tuple<int, string, long, List<BonusGiftCoupon>>(orderRes.Code, "Order, " + orderRes.Message, 0, null);
            }
            if (orderRes.Count == 0)
            {
                return new Tuple<int, string, long, List<BonusGiftCoupon>>(1, "", 0, null);
            }

            var bonusGiftOrderNos = new List<string>();
            foreach (var item in orderRes.Data)
            {
                bonusGiftOrderNos.Add(item.OrderNo);
            }

            var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDsAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDsParam()
            {
                MallID = mallid,
                BusinessIDList = bonusGiftOrderNos
            });

            //var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleListParam()
            //{
            //    GetCouponRuleInList = couponRuleIds.Select(o => new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In()
            //    {
            //        CVRID = o
            //    }).ToList()
            //});

            if (couponRes.Code != Coupon.API.ClientCode.APIClientCode.Success)
            {
                if (couponRes.Code != Coupon.API.ClientCode.APIClientCode.DataIsNull)
                {
                    return new Tuple<int, string, long, List<BonusGiftCoupon>>((int)couponRes.Code, "Coupon，" + couponRes.Message + JsonConvert.SerializeObject(bonusGiftOrderNos), 0, null);
                }
                couponRes.Data = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDsModel() { GetCouponListByBusinessIDsDic = new Dictionary<string, List<Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDs_Out>>() };
            }

            //var coupons = couponRes.Data.GetCouponListByBusinessIDsDic.ToDictionary(o => o.ID, o => o);

            var bonusGiftCoupons = new List<BonusGiftCoupon>();
            //var users = new Dictionary<long, ClientUser.Service.ContractModel.UserCModel>();
            //var mallcards = new Dictionary<long, ClientUser.Service.ContractModel.MallCardCModel>();
            foreach (var item in orderRes.Data)
            {
                //if (!users.ContainsKey(item.UID))
                //{
                //    var userRes = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                //    {
                //        MallID = mallid,
                //        UID = item.UID,
                //    });
                //    if (userRes.Code == 1)
                //    {
                //        users[item.UID] = userRes.Data;
                //    }
                //    else
                //    {
                //        users[item.UID] = new ClientUser.Service.ContractModel.UserCModel();
                //    }
                //}
                //if (!mallcards.ContainsKey(item.UID))
                //{
                //    var mallcardRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                //    {
                //        MallID = mallid,
                //        UserID = item.UID,
                //    });
                //    if (mallcardRes.Code == 1)
                //    {
                //        mallcards[item.UID] = mallcardRes.Data;
                //    }
                //    else
                //    {
                //        mallcards[item.UID] = new ClientUser.Service.ContractModel.MallCardCModel();
                //    }
                //}
                //var _user = users[item.UID];
                //var _mallcard = mallcards[item.UID];

                if (couponRes.Data.GetCouponListByBusinessIDsDic.ContainsKey(item.OrderNo))
                {
                    var _coupons = couponRes.Data.GetCouponListByBusinessIDsDic[item.OrderNo];
                    foreach (var item2 in _coupons)
                    {
                        bonusGiftCoupons.Add(new BonusGiftCoupon()
                        {
                            UID = item.UID,
                            CardID = item.CardID,
                            CardNo = item.CardNo,
                            Mobile = item.Mobile,
                            UserName = item.UserName,
                            //UserName = _user.UserName,
                            OrderNo = item.OrderNo,
                            //OrderNo = _mallcard.CardNo,
                            CardTitle = item.CardGrade,
                            Amount = item.PayMoney,
                            Bonus = item.RealFee,
                            SendCouponStatus = item.SendCouponStatus.GetDesc(),
                            GiftID = item.GiftID,
                            GiftName = item.GiftName,
                            GiftType = item.GiftType.GetDesc(),
                            OrderStatus = item.Status.GetDesc(),
                            ReduceFeeStatus = item.ReduceFeeStatus.GetDesc(),
                            PayStatus = item.PayStatus.GetDesc(),
                            PayType = item.GiftPayType.GetDesc(),
                            RealCount = item.RealCount,
                            Time = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            CouponName = item2.Name,
                            CouponStatus = item2.UseState.GetDesc(),
                        });
                    }
                }
                else
                {
                    bonusGiftCoupons.Add(new BonusGiftCoupon()
                    {
                        UID = item.UID,
                        CardID = item.CardID,
                        CardNo = item.CardNo,
                        Mobile = item.Mobile,
                        UserName = item.UserName,
                        OrderNo = item.OrderNo,
                        CardTitle = item.CardGrade,
                        Amount = item.PayMoney,
                        Bonus = item.RealFee,
                        SendCouponStatus = item.SendCouponStatus.GetDesc(),
                        GiftID = item.GiftID,
                        GiftName = item.GiftName,
                        GiftType = item.GiftType.GetDesc(),
                        OrderStatus = item.Status.GetDesc(),
                        ReduceFeeStatus = item.ReduceFeeStatus.GetDesc(),
                        PayStatus = item.PayStatus.GetDesc(),
                        PayType = item.GiftPayType.GetDesc(),
                        RealCount = item.RealCount,
                        Time = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    });
                }
            }
            return new Tuple<int, string, long, List<BonusGiftCoupon>>(1, "", orderRes.Count, bonusGiftCoupons);
        }


        public async Task<ActionResult> ExportBonusGiftCouponList(long mallId, string giftName = "", string mobile = "", string tradeSerialNo = "", double tradeAmount = 0, DateTime? startTime = null, DateTime? endTime = null, int pageIndex = 1, int pageSize = 100000, int status = 0)
        {
            //导出时控制最大时间范围
            if (startTime.HasValue && endTime.HasValue)
            {
                if (startTime.Value < endTime.Value.AddMonths(-2))
                {
                    startTime = endTime.Value.AddMonths(-2);
                }
            }
            else
            {
                endTime = DateTime.Now;
                startTime = endTime.Value.AddMonths(-2);
            }
            #region 下载通过服务器端任务

            //var taskID = RunExportAccountFinalData(search);
            //return Json(new { taskID = taskID });

            #endregion

            #region 直接下载
            try
            {
                var tuple = await GetBonusGiftCoupons(mallId, giftName, startTime, endTime, pageIndex, pageSize);

                using (var stream = new ExportUtil().Export(GetBonusGiftCouponsExchangeRecordDataTable(tuple.Item4)))
                {
                    var fileName = string.Format("积分兑换表信息列表 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }

        /// <summary>
        /// 导出信息
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetBonusGiftCouponsExchangeRecordDataTable(List<BonusGiftCoupon> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("订单号", typeof(string));
            dt.Columns.Add("礼品名称", typeof(string));
            dt.Columns.Add("礼品编号", typeof(string));
            dt.Columns.Add("副标题（券）", typeof(string));
            dt.Columns.Add("礼品类型", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("会员姓名", typeof(string));
            dt.Columns.Add("会员卡籍", typeof(string));
            dt.Columns.Add("兑换数量", typeof(string));
            dt.Columns.Add("兑换时间", typeof(string));
            dt.Columns.Add("支付方式", typeof(string));
            dt.Columns.Add("支付积分", typeof(string));
            dt.Columns.Add("应支付金额", typeof(string));
            dt.Columns.Add("支付状态", typeof(string));
            dt.Columns.Add("扣积分状态", typeof(string));
            dt.Columns.Add("发券状态", typeof(string));
            dt.Columns.Add("兑换状态", typeof(string));
            dt.Columns.Add("券状态", typeof(string));

            if (list != null)
            {
                foreach (var consume in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["订单号"] = consume.OrderNo;
                    dr["礼品名称"] = consume.GiftName;
                    dr["礼品编号"] = consume.GiftID;
                    dr["副标题（券）"] = consume.CouponName;
                    dr["礼品类型"] = consume.GiftType;
                    dr["手机号"] = consume.Mobile;
                    dr["会员卡号"] = consume.CardNo;
                    dr["会员姓名"] = consume.UserName;
                    dr["会员卡籍"] = consume.CardTitle;
                    dr["兑换数量"] = consume.RealCount;
                    dr["兑换时间"] = consume.Time;
                    dr["支付方式"] = consume.PayType;
                    dr["支付积分"] = consume.Bonus;
                    dr["应支付金额"] = consume.Amount;
                    dr["支付状态"] = consume.PayStatus;
                    dr["扣积分状态"] = consume.ReduceFeeStatus;
                    dr["发券状态"] = consume.SendCouponStatus;
                    dr["兑换状态"] = consume.OrderStatus;
                    dr["券状态"] = consume.CouponStatus;

                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }


        #region 兴业太古汇
        [CheckPermission(PermissionList.XYTGHGiftCouponSettingAdd)]
        public async Task<ActionResult> XYTGHGiftCouponSettingAdd(long mallId)
        {
            return View(new XYTGHGiftCouponSetting());
        }

        [CheckPermission(PermissionList.XYTGHGiftCouponSettingAdd)]
        [HttpPost]
        [ValidateInput(false)]
        public async Task<ActionResult> XYTGHGiftCouponSettingAdd(XYTGHGiftCouponSetting entity)
        {
            if (entity.ID != 0)
            {
                return JsonResult(new { success = false, message = "失败" });
            }
            entity.UpdatorID = Identity.CMSUser.ID;
            entity.Updator = Identity.CMSUser.Name;
            //判断卡券规则编号与开始结束时间段
            if (await CouponBusiness.XYTGHGiftCouponSettingExist(entity.ID, entity.MallID, entity.CardVoucherRuleNo, entity.StartTime, entity.EndTime))
            {
                return JsonResult(new { success = false, msg = "该卡券规则在此时间段已存在" });
            }
            await CouponBusiness.SaveXYTGHGiftCouponSetting(entity);
            return JsonResult(new { success = true });
        }

        [CheckPermission(PermissionList.XYTGHGiftCouponSettingEdit)]
        public async Task<ActionResult> XYTGHGiftCouponSettingEdit(long mallId, long id)
        {
            var entity = await CouponBusiness.GetXYTGHGiftCouponSetting(mallId, id);

            return View(entity);
        }

        [CheckPermission(PermissionList.XYTGHGiftCouponSettingEdit)]
        [HttpPost]
        [ValidateInput(false)]
        public async Task<ActionResult> XYTGHGiftCouponSettingEdit(XYTGHGiftCouponSetting entity)
        {
            entity.UpdatorID = Identity.CMSUser.ID;
            entity.Updator = Identity.CMSUser.Name;
            //判断卡券规则编号与开始结束时间段
            if (await CouponBusiness.XYTGHGiftCouponSettingExist(entity.ID, entity.MallID, entity.CardVoucherRuleNo, entity.StartTime, entity.EndTime))
            {
                return JsonResult(new { success = false, msg = "该卡券规则在此时间段已存在" });
            }
            await CouponBusiness.SaveXYTGHGiftCouponSetting(entity);
            return JsonResult(new { success = true });
        }

        [CheckPermission(PermissionList.XYTGHGiftCouponSettingRemove)]
        [HttpPost]
        [ValidateInput(false)]
        public async Task<ActionResult> XYTGHGiftCouponSettingRemove(long mallId, long id)
        {
            //判断卡券规则编号与开始结束时间段
            var setting = await CouponBusiness.GetXYTGHGiftCouponSetting(mallId, id);
            setting.UpdatorID = Identity.CMSUser.ID;
            setting.Updator = Identity.CMSUser.Name;
            setting.IsDel = true;
            await CouponBusiness.SaveXYTGHGiftCouponSetting(setting);
            return JsonResult(new { success = true });
        }

        [CheckPermission(PermissionList.XYTGHGiftCouponSettingList)]
        public async Task<ActionResult> XYTGHGiftCouponSettingList(long mallId)
        {
            return View();
        }

        [CheckPermission(PermissionList.XYTGHGiftCouponSettingList)]
        public async Task<ActionResult> XYTGHGiftCouponSettingListView(long mallId, string jsFunc, string cardVoucherRuleID, string couponName, string activityId, string activityName, string giftId, string giftName, DateTime? startStartTime = null, DateTime? endStartTime = null, DateTime? startEndTime = null, DateTime? endEndTime = null, int pageIndex = 1, int pageSize = 10)
        {
            var res = await CouponBusiness.GetXYTGHGiftCouponSettingList(mallId, cardVoucherRuleID, couponName, activityId, activityName, giftId, giftName, startStartTime, endStartTime, startEndTime, endEndTime, pageIndex: pageIndex, pageSize: pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item1, jsFunc + "({0})");

            ViewBag.DataList = res.Item2;
            ViewBag.pager = pager;
            return View(res.Item2);
        }
        [CheckPermission(PermissionList.XYTGHGiftCouponImport)]
        public async Task<ActionResult> XYTGHGiftCouponImport(long mallId)
        {
            return View();
        }
        [CheckPermission(PermissionList.XYTGHGiftCouponSettingImport)]
        [HttpPost]
        public async Task<ActionResult> XYTGHGiftCouponSettingImport(long mallId, HttpPostedFileBase file, int sheetIndex = 0, int startRow = 0)
        {
            if (file != null)
            {
                var fileName = file.FileName.ToLower();
                var fileExtensionName = fileName.Substring(fileName.LastIndexOf('.'));
                if (".xlsx".Equals(fileExtensionName))
                {
                    //var savePath = Server.MapPath("~/Temp/Import/XYTGH/");
                    //if (!System.IO.Directory.Exists(savePath))
                    //{
                    //    System.IO.Directory.CreateDirectory(savePath);
                    //}
                    //var saveFileName = System.IO.Path.Combine(savePath, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff") + fileExtensionName);
                    ////暂存文件
                    //file.SaveAs(saveFileName);


                    //获取Excel
                    var excel = new XSSFWorkbook(file.InputStream);
                    var sheet = excel.GetSheetAt(sheetIndex);
                    var entityList = new List<XYTGHGiftCouponSetting>();

                    bool hasError = false;

                    //return Json(sheet.GetRow(0).Cells[0].CellStyle);

                    for (int i = startRow; i < sheet.PhysicalNumberOfRows; i++)
                    {
                        var row = sheet.GetRow(i);
                        //结构 券规则编码|活动ID|活动名称|礼品ID|礼品名称|开始时间|结束时间|积分
                        try
                        {
                            var cvn = "";
                            if (row.GetCell(0) != null)
                            {
                                cvn = row.GetCell(0).ToString();
                            }
                            if (string.IsNullOrWhiteSpace(cvn))
                            {
                                cvn = row.GetCell(3).ToString();
                            }

                            var entity = new XYTGHGiftCouponSetting()
                            {
                                MallID = mallId,
                                CardVoucherRuleID = 0,

                                CardVoucherRuleNo = cvn,
                                CouponName = row.GetCell(4).ToString(),

                                ActivityID = row.GetCell(1).ToString(),
                                ActivityName = row.GetCell(2).ToString(),


                                GiftID = row.GetCell(3).ToString(),
                                GiftName = row.GetCell(4).ToString(),

                                StartTime = DateTime.ParseExact(row.GetCell(5).ToString(), "M/d/yyyy HH:mm:ss", new System.Globalization.CultureInfo("zh-CN")),
                                //EndTime = row.GetCell(6).DateCellValue,
                                EndTime = DateTime.Parse(row.GetCell(6).StringCellValue),

                                CreatorID = Identity.CMSUser.ID,
                                Creator = Identity.CMSUser.Name,
                                CreateTime = DateTime.Now,
                                UpdatorID = Identity.CMSUser.ID,
                                Updator = Identity.CMSUser.Name,
                                UpdateTime = DateTime.Now,
                            };
                            entityList.Add(entity);
                        }
                        catch
                        {
                            hasError = true;

                            //直接更改原Excel
                            var errStyle = (XSSFCellStyle)excel.CreateCellStyle();
                            errStyle.FillPattern = NPOI.SS.UserModel.FillPattern.SolidForeground;
                            errStyle.SetFillForegroundColor(new XSSFColor(System.Drawing.Color.Red));
                            var errCell = row.CreateCell(8);
                            errCell.SetCellValue("导入错误");
                            errCell.CellStyle = errStyle;
                            //errStyle.FillBackgroundColor = NPOI.SS.UserModel.IndexedColors.Red.Index;
                            for (int j = 0; j < row.Cells.Count; j++)
                            {
                                //errRow.CreateCell(j, row.GetCell(j).CellType).SetCellValue(row.GetCell(j));
                                row.Cells[j].CellStyle = errStyle;
                            }

                            break;
                        }
                    }

                    //return JsonResult(entityList);
                    if (hasError)
                    {
                        string base64Str = "";
                        using (var memoryStream = new System.IO.MemoryStream())
                        {
                            excel.Write(memoryStream);
                            fileName = string.Format("错误 {0}", file.FileName);
                            base64Str = Convert.ToBase64String(memoryStream.ToArray());
                        }
                        return JsonResult(new { success = false, data = base64Str, name = fileName });
                    }

                    //存储
                    await CouponBusiness.SaveXYTGHGiftCouponSettingList(entityList);
                    return JsonResult(new { success = true, message = "导入完成" });
                }
            }
            return JsonResult(new { success = false, message = "上传的文件不正确" });
        }


        [CheckPermission(PermissionList.XYTGHGiftCouponRecordImport)]
        [HttpPost]
        public async Task<ActionResult> XYTGHGiftCouponRecordImport(long mallId, HttpPostedFileBase file, int sheetIndex = 0, int startRow = 0)
        {
            if (file != null)
            {
                var fileName = file.FileName.ToLower();
                var fileExtensionName = fileName.Substring(fileName.LastIndexOf('.'));
                if (".xlsx".Equals(fileExtensionName))
                {
                    //var savePath = Server.MapPath("~/Temp/Import/XYTGH/");
                    //if (!System.IO.Directory.Exists(savePath))
                    //{
                    //    System.IO.Directory.CreateDirectory(savePath);
                    //}
                    //var saveFileName = System.IO.Path.Combine(savePath, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff") + fileExtensionName);
                    ////暂存文件
                    //file.SaveAs(saveFileName);


                    //获取Excel
                    var excel = new XSSFWorkbook(file.InputStream);
                    var sheet = excel.GetSheetAt(sheetIndex);
                    var entityList = new List<BasicCouponInfo>();

                    bool hasError = false;

                    //return Json(sheet.GetRow(0).Cells[0].CellStyle);

                    //获取券规则列表
                    //Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync()


                    for (int i = startRow; i < sheet.PhysicalNumberOfRows; i++)
                    {
                        var row = sheet.GetRow(i);
                        //结构 券渠道 0|券类型 1|券模板编号 2|券名称 3|单券成本 4|单张补贴 5|券码 6|券有效期 7|可用时段 8|券适用业务 9|手机号 10|会员卡号 11|UID 12|核销方 13|券状态 14|发券业务 15|发券业务名称 16|发券时间 17|使用状态 18|核销业务 19|核销时间 20|核销对象 21|核销人账号 22|一级渠道ID 23|二级渠道ID 24|三级渠道ID 25|四级渠道ID 26
                        try
                        {
                            DateTime useTime;
                            DateTime startTime, endTime;
                            var _temps = row.GetCell(7).StringCellValue.Split('至');
                            startTime = DateTime.Parse(_temps[0]);
                            endTime = DateTime.Parse(_temps[1]);
                            var entity = new BasicCouponInfo()
                            {
                                MallID = mallId,
                                CardVoucherRuleID = 0,

                                CouponType = row.GetCell(1).StringCellValue,
                                CardVoucherRuleNo = row.GetCell(2).ToString(),
                                CouponName = row.GetCell(3).ToString(),
                                Cost = double.Parse(row.GetCell(4).ToString()),
                                VCode = row.GetCell(6).StringCellValue,
                                Mobile = row.GetCell(10).StringCellValue,
                                CardNo = row.GetCell(11).StringCellValue,
                                UID = long.Parse(row.GetCell(12).ToString()),
                                SendTime = row.GetCell(17).StringCellValue,
                                UseStatus = row.GetCell(18).StringCellValue,
                                TraceID = row.GetCell(26).StringCellValue,
                                //UseFrom = GetVerificationType(row.GetCell(13).StringCellValue),
                                //UseTime = DateTime.TryParse(row.GetCell(17).StringCellValue, out useTime) ? new DateTime?(useTime) : null,
                                //UseShop = row.GetCell(21).StringCellValue,

                                //OverdueTime = endTime,

                                CreatorID = Identity.CMSUser.ID,
                                Creator = Identity.CMSUser.Name,
                                CreateTime = DateTime.Now,
                                //UpdatorID = Identity.CMSUser.ID,
                                //Updator = Identity.CMSUser.Name,
                                //UpdateTime = DateTime.Now,
                            };
                            entityList.Add(entity);
                        }
                        catch
                        {
                            hasError = true;

                            //直接更改原Excel
                            var errStyle = (XSSFCellStyle)excel.CreateCellStyle();
                            errStyle.FillPattern = NPOI.SS.UserModel.FillPattern.SolidForeground;
                            errStyle.SetFillForegroundColor(new XSSFColor(System.Drawing.Color.Red));
                            var errCell = row.CreateCell(28);
                            errCell.SetCellValue("导入错误");
                            errCell.CellStyle = errStyle;
                            //errStyle.FillBackgroundColor = NPOI.SS.UserModel.IndexedColors.Red.Index;
                            for (int j = 0; j < row.Cells.Count; j++)
                            {
                                //errRow.CreateCell(j, row.GetCell(j).CellType).SetCellValue(row.GetCell(j));
                                row.Cells[j].CellStyle = errStyle;
                            }

                            break;
                        }
                    }

                    //return JsonResult(entityList);
                    if (hasError)
                    {
                        string base64Str = "";
                        using (var memoryStream = new System.IO.MemoryStream())
                        {
                            excel.Write(memoryStream);
                            fileName = string.Format("错误 {0}", file.FileName);
                            base64Str = Convert.ToBase64String(memoryStream.ToArray());
                        }
                        return JsonResult(new { success = false, data = base64Str, name = fileName });
                    }

                    //存储
                    await ImportBusiness<BasicCouponInfo>.SaveImportTempData("XYTGHGiftCouponRecord_MallcooCoupon", entityList);

                    //返回提示信息
                    return JsonResult(new { success = true, message = "初步导入完成，等待数据处理" });
                }
            }
            return JsonResult(new { success = false, message = "上传的文件不正确" });
        }

        /// <summary>
        /// 导出处理失败的数据
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.XYTGHGiftCouponRecordImport)]
        [HttpPost]
        public async Task<ActionResult> XYTGHGiftCouponRecordImportError()
        {
            int num = 5000;
            int pageIndex = 1;
            //获取数据
            var count = await ImportBusiness<BasicCouponInfo>.CountAsync(o => o.Type == "XYTGHGiftCouponRecord_MallcooCoupon" && o.Status == 2);
            if (count == 0)
            {
                return JsonResult(new { success = false, message = "无失败记录" });
            }
            IEnumerable<BasicCouponInfo> list;
            List<string> resultBase64s = new List<string>();
            do
            {
                list = await ImportBusiness<BasicCouponInfo>.GetImportTempDataListPage("XYTGHGiftCouponRecord_MallcooCoupon", num, pageIndex, 2);
                pageIndex++;
                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                    var sheet = workbook.CreateSheet();

                    var headerRow = sheet.CreateRow(0);

                    headerRow.CreateCell(0).SetCellValue("券渠道");
                    headerRow.CreateCell(1).SetCellValue("券类型");
                    headerRow.CreateCell(2).SetCellValue("券模板编号");
                    headerRow.CreateCell(3).SetCellValue("券名称");
                    headerRow.CreateCell(4).SetCellValue("单券成本(元)");
                    headerRow.CreateCell(5).SetCellValue("单张补贴(元)");
                    headerRow.CreateCell(6).SetCellValue("券码");
                    headerRow.CreateCell(7).SetCellValue("券有效期");
                    headerRow.CreateCell(8).SetCellValue("可用时段");
                    headerRow.CreateCell(9).SetCellValue("券适用业务");
                    headerRow.CreateCell(10).SetCellValue("手机号");
                    headerRow.CreateCell(11).SetCellValue("会员卡号");
                    headerRow.CreateCell(12).SetCellValue("UID");
                    headerRow.CreateCell(13).SetCellValue("核销方");
                    headerRow.CreateCell(14).SetCellValue("券状态");
                    headerRow.CreateCell(15).SetCellValue("发券业务");
                    headerRow.CreateCell(16).SetCellValue("发券业务名称");
                    headerRow.CreateCell(17).SetCellValue("发券时间");
                    headerRow.CreateCell(18).SetCellValue("使用状态");
                    headerRow.CreateCell(19).SetCellValue("核销业务");
                    headerRow.CreateCell(20).SetCellValue("核销时间");
                    headerRow.CreateCell(21).SetCellValue("核销对象");
                    headerRow.CreateCell(22).SetCellValue("核销人账号");
                    headerRow.CreateCell(23).SetCellValue("一级渠道ID");
                    headerRow.CreateCell(24).SetCellValue("二级渠道ID");
                    headerRow.CreateCell(25).SetCellValue("三级渠道ID");
                    headerRow.CreateCell(26).SetCellValue("四级渠道ID");

                    int index = 0;
                    foreach (var item in list)
                    {
                        index++;
                        var row = sheet.CreateRow(index);
                        {
                            row.CreateCell(1).SetCellValue(item.CouponType);
                            row.CreateCell(2).SetCellValue(item.CardVoucherRuleNo);
                            row.CreateCell(3).SetCellValue(item.CouponName);
                            row.CreateCell(4).SetCellValue(item.Cost);
                            row.CreateCell(6).SetCellValue(item.VCode);
                            row.CreateCell(10).SetCellValue(item.Mobile);
                            row.CreateCell(11).SetCellValue(item.CardNo);
                            row.CreateCell(12).SetCellValue(item.UID.ToString());
                            row.CreateCell(17).SetCellValue(item.SendTime);
                            row.CreateCell(18).SetCellValue(item.UseStatus);
                            row.CreateCell(26).SetCellValue(item.TraceID);
                        }
                    }
                    workbook.Write(memoryStream);
                    var excelBase64 = Convert.ToBase64String(memoryStream.ToArray());
                    resultBase64s.Add(excelBase64);
                }
            }
            while (list != null && list.Count() == num);
            return JsonResult(new { success = true, datas = resultBase64s, name = "兴业太古汇券记录" });
        }

        /// <summary>
        /// 移除导入失败的记录
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.XYTGHGiftCouponRecordImport)]
        [HttpPost]
        public async Task<ActionResult> XYTGHGiftCouponRecordImportRemoveError()
        {
            await ImportBusiness<BasicCouponInfo>.RemoveImportTempDataListByStatus(2);
            return JsonResult(new { success = true });
        }

        [CheckPermission(PermissionList.XYTGHGiftCouponRecordImport)]
        [HttpPost]
        [ValidateInput(false)]
        public async Task<ActionResult> XYTGHGiftCouponRecordRemove(long mallId, long id)
        {
            await CouponBusiness.RemoveXYTGHGiftCouponRecord(mallId, id);
            return JsonResult(new { success = true });
        }

        /// <summary>
        /// 转换卡券类型
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private CouponCenter.Enum.CardVoucherType GetCouponType(string type)
        {
            switch (type)
            {
                case "代金券":
                    return CouponCenter.Enum.CardVoucherType.Vouchers;
                case "折扣券":
                    return CouponCenter.Enum.CardVoucherType.DiscountCoupon;
                case "兑换券":
                    return CouponCenter.Enum.CardVoucherType.ExchangeVoucher;
                case "优惠券":
                    return CouponCenter.Enum.CardVoucherType.Coupon;
                case "停车券":
                    return CouponCenter.Enum.CardVoucherType.ParkingTicket;
                case "团购券":
                    return CouponCenter.Enum.CardVoucherType.BuyCoupons;
                case "入场券":
                    return CouponCenter.Enum.CardVoucherType.EntranceVoucher;
            }
            return CouponCenter.Enum.CardVoucherType.None;
        }

        private CouponCenter.Enum.UseCouponState GetUseCouponState(string status)
        {
            switch (status)
            {
                case "已使用":
                    return CouponCenter.Enum.UseCouponState.Used;
                case "已过期":
                    return CouponCenter.Enum.UseCouponState.Expire;
                case "未使用":
                    return CouponCenter.Enum.UseCouponState.Normal;
                case "转赠":
                    return CouponCenter.Enum.UseCouponState.Donation;
                case "领取撤销（券作废）":
                    return CouponCenter.Enum.UseCouponState.GroupbuyCancel;
                case "废弃":
                    return CouponCenter.Enum.UseCouponState.Abandoned;
            }
            return CouponCenter.Enum.UseCouponState.None;
        }

        private CouponCenter.Enum.VerificationType GetVerificationType(string type)
        {
            switch (type)
            {
                case "不用核销":
                    return CouponCenter.Enum.VerificationType.NotVerification;
                case "商场":
                    return CouponCenter.Enum.VerificationType.MallVerification;
                case "商家":
                    return CouponCenter.Enum.VerificationType.ShopVerification;
            }
            return CouponCenter.Enum.VerificationType.None;
        }

        //[CheckPermission(PermissionList.XYTGHGiftCouponRecordImport)]
        //[HttpPost]
        //public async Task<ActionResult> XYTGHGiftCouponRecordImport(long mallId)
        //{
        //    return View();
        //}

        [CheckPermission(PermissionList.XYTGHGiftCouponRecordList)]
        public async Task<ActionResult> XYTGHGiftCouponRecordList(long mallId)
        {
            return View();
        }
        [CheckPermission(PermissionList.XYTGHGiftCouponRecordList)]
        public async Task<ActionResult> XYTGHGiftCouponRecordListView(long mallId, string jsFunc, string cardVoucherRuleNo, string couponName, string activityId, string activityName, string giftId, string giftName, DateTime? startStartTime = null, DateTime? endStartTime = null, DateTime? startEndTime = null, DateTime? endEndTime = null, string TraceID = "", DateTime? startSendTime = null, DateTime? endSendTime = null, bool? hasSetting = null, int pageIndex = 1, int pageSize = 10)
        {
            var res = await CouponBusiness.GetXYTGHGiftCouponRecordList(mallId, cardVoucherRuleNo, couponName, activityId, activityName, giftId, giftName, startStartTime, endStartTime, startEndTime, endEndTime, TraceID: TraceID, startSendTime: startSendTime, endSendTime: endSendTime, hasSetting: hasSetting, pageIndex: pageIndex, pageSize: pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item1, jsFunc + "({0})");

            var cardvoucherRuleIds = res.Item2.Select(o => o.CardVoucherRuleID).Distinct();
            if (cardvoucherRuleIds != null && cardvoucherRuleIds.Count() > 0)
            {
                var setting = await CouponBusiness.GetXYTGHGiftCouponSettingsByCardVoucherRuleIds(mallId, cardvoucherRuleIds);
                if (setting != null && setting.Count > 0)
                {
                    foreach (var item in res.Item2)
                    {
                        if (item.XYTGHGiftCouponSettingID < 1)
                        {
                            var _setting = setting.SingleOrDefault(o => o.CardVoucherRuleID == item.CardVoucherRuleID && o.StartTime <= item.SendTime && o.EndTime >= item.SendTime);
                            if (_setting != null)
                            {
                                item.XYTGHGiftCouponSettingID = _setting.ID;
                            }
                        }
                    }
                }
            }

            ViewBag.DataList = res.Item2;
            ViewBag.pager = pager;
            return View(res.Item2);
        }

        [CheckPermission(PermissionList.XYTGHGiftCouponRecordList)]
        public async Task<ActionResult> XYTGHGiftCouponRecordExport(long mallId, DateTime startSendTime, DateTime endSendTime, bool? hasSetting)
        {
            var datas = await CouponBusiness.GetXYTGHGiftCouponRecordListHasSettingAsync(mallId, startSendTime, endSendTime);

            if (datas == null || datas.Count == 0)
            {
                return Json(new Custom.MP.WebSite.Models.DownloadResponse() { Code = 0, Message = "无数据" }, JsonRequestBehavior.AllowGet);
            }
            //导出Excel
            using (var memoryStream = ExportUtil.Export2(datas))
            {
                var fileName = $"兴业太古汇券同步记录 {DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")}.xlsx";
                var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                return Json(new Custom.MP.WebSite.Models.DownloadResponse() { Code = 1, Data = base64Str, Name = fileName }, JsonRequestBehavior.AllowGet);
            }
        }

        [CheckPermission(PermissionList.XYTGHGiftCouponRecordList)]
        public async Task<ActionResult> XYTGHGiftCouponRecordGroupByGiftExport(long mallId, DateTime startSendTime, DateTime endSendTime, bool? hasSetting)
        {
            var datas = await CouponBusiness.GetXYTGHGiftCouponRecordListHasSettingAsync(mallId, startSendTime, endSendTime);

            if (datas == null || datas.Count == 0)
            {
                return Json(new Custom.MP.WebSite.Models.DownloadResponse() { Code = 0, Message = "无数据" }, JsonRequestBehavior.AllowGet);
            }
            var dic = new Dictionary<string, XYTGHGiftCouponRecordExportModel>();
            foreach (var item in datas)
            {
                string key = $"{item.GiftID}_{item.CardVoucherRuleNo}_{item.UseCouponStatus.GetValue()}";
                if (!dic.ContainsKey(key))
                {
                    dic.Add(key, new XYTGHGiftCouponRecordExportModel()
                    {
                        MallID = item.MallID,
                        GiftID = item.GiftID,
                        GiftName = item.GiftName,
                        ActivityID = item.ActivityID,
                        ActivityName = item.ActivityName,
                        CardVoucherRuleID = item.CardVoucherRuleID,
                        CardVoucherRuleNo = item.CardVoucherRuleNo,
                        XYTGHGiftCouponSettingID = item.XYTGHGiftCouponSettingID,
                        CouponName = item.CouponName,
                        CouponType = item.CouponType,
                        UseCouponStatus = item.UseCouponStatus,
                    });
                }
                dic[key].Count++;
            }
            var exportDatas = dic.Values.OrderBy(o => o.GiftID).ThenBy(o => o.UseCouponStatus.GetValue()).ToList();
            //导出Excel
            using (var memoryStream = ExportUtil.Export2(exportDatas))
            {
                var fileName = $"兴业太古汇券同步记录礼品分组 {DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")}.xlsx";
                var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                return Json(new Custom.MP.WebSite.Models.DownloadResponse() { Code = 1, Data = base64Str, Name = fileName }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [CheckPermission(PermissionList.XYTGHGiftCouponRecordList)]
        public async Task<ActionResult> XYTGHGiftCouponManualSync(long mallId, long id)
        {
            var record = await CouponBusiness.GetXYTGHGiftCouponRecord(mallId, id);
            if (record == null)
            {
                return Json(new { success = false });
            }
            var mallcardRes = await Mc.ClientUser.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = record.MallID,
                UserID = record.UID,
            });
            if (mallcardRes.Code != 1)
            {
                return Json(new { success = false, message = $"同步到海鼎失败-会员信息有误，{mallcardRes.Message}" });
            }
            record.CardNo = mallcardRes.Data.RefID;
            string errMsg;
            switch (record.HDStatus)
            {
                case XYTGHGiftCouponHDExchangeStatus.none:
                case XYTGHGiftCouponHDExchangeStatus.ExchangeFaild:
                    //获取同步配置
                    var config = await CouponBusiness.GetXYTGHGiftCouponSettingByCouponRecord(record.MallID, record);
                    if (config != null)
                    {
                        record.ActivityID = config.ActivityID;
                        record.ActivityName = config.ActivityName;
                        record.GiftID = config.GiftID;
                        record.GiftName = config.GiftName;
                        //兑换
                        errMsg = await XYTGHGiftCouponManualSyncExchange(record);
                        if (!string.IsNullOrEmpty(errMsg))
                        {
                            return Json(new { success = false, message = $"同步到海鼎失败-兑换，{errMsg}" });
                        }
                        if (record.UseCouponStatus == CouponCenter.Enum.UseCouponState.Used)
                        {
                            errMsg = await XYTGHGiftCouponManualSyncFinish(record);
                            if (!string.IsNullOrEmpty(errMsg))
                            {
                                return Json(new { success = false, message = $"同步到海鼎失败-核销，{errMsg}" });
                            }
                        }
                        return Json(new { success = true });
                    }
                    return Json(new { success = false, message = "无对应的同步配置" });
                case XYTGHGiftCouponHDExchangeStatus.ExchangeSuccess:
                    if (record.UseCouponStatus == CouponCenter.Enum.UseCouponState.Used)
                    {
                        errMsg = await XYTGHGiftCouponManualSyncFinish(record);
                        if (!string.IsNullOrEmpty(errMsg))
                        {
                            return Json(new { success = false, message = $"同步到海鼎失败-核销，{errMsg}" });
                        }
                    }
                    return Json(new { success = true });
                case XYTGHGiftCouponHDExchangeStatus.FinishFaild:
                    //核销
                    errMsg = await XYTGHGiftCouponManualSyncFinish(record);
                    if (!string.IsNullOrEmpty(errMsg))
                    {
                        return Json(new { success = false, message = $"同步到海鼎失败-核销，{errMsg}" });
                    }
                    return Json(new { success = true });
                default:
                    return Json(new { success = false, message = "无法操作" });
            }
        }

        private async Task<string> XYTGHGiftCouponManualSyncExchange(XYTGHGiftCouponRecord record)
        {
            //通知海鼎领券
            var anyResult = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
            {
                MallID = record.MallID,
                Method = "ExchangeGiftV2",
                Args = new List<string>()
                    {
                        "1",
                        record.GiftID,
                        record.CardNo,
                        "",
                        record.ActivityID,
                        record.TraceID,
                    }
            })).ConfigureAwait(false);
            if (anyResult.Code == 1)
            {
                var anyResData = JsonConvert.DeserializeAnonymousType(anyResult.Data, new { data = new { exchangeId = "" } });
                record.HDExchangeId = anyResData.data.exchangeId;
                record.HDStatus = Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.ExchangeSuccess;
                await CouponBusiness.SaveXYTGHGiftCouponRecord(record);
                return "";
            }
            record.HDStatus = Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.ExchangeFaild;
            await CouponBusiness.SaveXYTGHGiftCouponRecord(record);
            return anyResult.Message;
        }
        private async Task<string> XYTGHGiftCouponManualSyncFinish(XYTGHGiftCouponRecord record)
        {
            //通知海鼎核销券
            var anyResult = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
            {
                MallID = record.MallID,
                Method = "ExchangeGiftFinish",
                Args = new List<string>()
                {
                    record.CardNo,
                    record.HDExchangeId,
                }
            })).ConfigureAwait(false);

            if (anyResult.Code == 1)
            {
                record.HDStatus = Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.FinishSuccess;
                await CouponBusiness.SaveXYTGHGiftCouponRecord(record);
                return "";
            }
            else
            {
                record.HDStatus = Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.FinishFaild;
                await CouponBusiness.SaveXYTGHGiftCouponRecord(record);
            }
            return anyResult.Message;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id">券活动配置ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XYTGHGiftCouponAuditSettingAdd)]
        public async Task<ActionResult> XYTGHGiftCouponAuditSettingAdd(long mallId, long settingId)
        {
            var list = await CouponBusiness.GetXYTGHGiftCouponAuditSettingList(mallId, settingId);
            if (list == null || list.Count == 0)
            {
                return RedirectToAction("XYTGHGiftCouponAuditSettingList", new { mallId });

            }
            //ViewBag.ShopInfos = JsonConvert.SerializeObject(list.ToDictionary(o => o.CardVoucherRuleNo, o => o.ShopInfos == null ? new Dictionary<long, XYTGHGiftCouponAuditShopInfo>() : o.ShopInfos.ToDictionary(p => p.ShopID, p => p)));
            return View(list);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id">券活动配置ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XYTGHGiftCouponAuditSettingEdit)]
        public async Task<ActionResult> XYTGHGiftCouponAuditSettingEdit(long mallId, long settingId)
        {
            var list = await CouponBusiness.GetXYTGHGiftCouponAuditSettingList(mallId, settingId);
            if (list == null || list.Count == 0)
            {
                return RedirectToAction("XYTGHGiftCouponAuditSettingList", new { mallId });

            }
            ViewBag.ShopInfos = JsonConvert.SerializeObject(list.ToDictionary(o => o.CardVoucherRuleNo, o => o.ShopInfos == null ? new Dictionary<long, XYTGHGiftCouponAuditShopInfo>() : o.ShopInfos.ToDictionary(p => p.ShopID, p => p)));
            return View(list);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id">券活动配置ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XYTGHGiftCouponAuditSettingDelete)]
        public async Task<ActionResult> XYTGHGiftCouponAuditSettingDelete(long mallId, long settingId)
        {
            var audit = new XYTGHGiftCouponAuditSetting()
            {
                MallID = mallId,
                XYTGHGiftCouponSettingID = settingId,
                Updator = Identity.CMSUser.Name,
                UpdatorID = Identity.CMSUser.ID,
            };
            await CouponBusiness.DeleteXYTGHGiftCouponAuditSetting(audit);
            return JsonResult(new { success = true });
        }


        [HttpPost]
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id">券活动配置ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XYTGHGiftCouponAuditSettingAdd)]
        public async Task<ActionResult> XYTGHGiftCouponAuditSettingAdd(List<XYTGHGiftCouponAuditSetting> entitys)
        {
            //return JsonResult(entitys);
            if (entitys == null || entitys.Count == 0)
            {
                return JsonResult(new { success = false, message = "无数据提交" });
            }
            foreach (var entity in entitys)
            {
                //if (entity.ID != 0)
                //{
                //    return JsonResult(new { success = false, message = "失败" });
                //}
                entity.Updator = Identity.CMSUser.Name;
                entity.UpdatorID = Identity.CMSUser.ID;
                var log = new Entity.XYTGH.XYTGHMPCouponSettingLog
                {
                    MallID = entity.MallID,
                    Action = entity.ID == 0 ? "新增" : "修改",
                    Page = "券审计设置",
                    ItemName = $"活动：{entity.ActivityID},{entity.ActivityName};券：{entity.CardVoucherRuleNo},{entity.CouponName};礼品：{entity.GiftID},{entity.GiftName};",
                    Operator = entity.Updator,
                    OperatorID = entity.UpdatorID,
                };
                await CouponBusiness.SaveXYTGHGiftCouponAuditSetting(entity);
                log.ItemID = entity.ID;
                log.Time = entity.UpdateTime.Value;
                await XYTGHMPCouponSettingLogBusiness.Insert(log);
            }
            return JsonResult(new { success = true });
        }

        [HttpPost]
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id">券活动配置ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XYTGHGiftCouponAuditSettingEdit)]
        public async Task<ActionResult> XYTGHGiftCouponAuditSettingEdit(List<XYTGHGiftCouponAuditSetting> entitys)
        {
            //return JsonResult(entitys);
            if (entitys == null || entitys.Count == 0)
            {
                return JsonResult(new { success = false, message = "无数据提交" });
            }
            foreach (var entity in entitys)
            {
                if (entity.ID == 0)
                {
                    return JsonResult(new { success = false, message = "失败" });
                }
                entity.Updator = Identity.CMSUser.Name;
                entity.UpdatorID = Identity.CMSUser.ID;
                var log = new Entity.XYTGH.XYTGHMPCouponSettingLog
                {
                    MallID = entity.MallID,
                    Action = entity.ID == 0 ? "新增" : "修改",
                    Page = "券审计设置",
                    ItemName = $"活动：{entity.ActivityID},{entity.ActivityName};券：{entity.CardVoucherRuleNo},{entity.CouponName};礼品：{entity.GiftID},{entity.GiftName};",
                    Operator = entity.Updator,
                    OperatorID = entity.UpdatorID,
                };
                await CouponBusiness.SaveXYTGHGiftCouponAuditSetting(entity);
                log.ItemID = entity.ID;
                log.Time = entity.UpdateTime.Value;
                await XYTGHMPCouponSettingLogBusiness.Insert(log);
            }
            return JsonResult(new { success = true });
        }

        [CheckPermission(PermissionList.XYTGHGiftCouponAuditSettingList)]
        public async Task<ActionResult> XYTGHGiftCouponAuditSettingList(long mallId)
        {
            return View();
        }
        [CheckPermission(PermissionList.XYTGHGiftCouponAuditSettingList)]
        public async Task<ActionResult> XYTGHGiftCouponAuditSettingListView(long mallId, string jsFunc, string cardVoucherRuleNo, string couponName, string activityId, string activityName, string giftId, string giftName, DateTime? startTime = null, DateTime? endTime = null, int pageIndex = 1, int pageSize = 10)
        {

            ////获取活动列表
            //var res = await CouponBusiness.GetXYTGHGiftCouponSettingList(mallId, cardVoucherRuleNo, couponName, activityId, activityName, giftId, giftName, startStartTime: startTime, endEndTime: endTime, pageIndex: pageIndex, pageSize: pageSize);
            //var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item1, jsFunc + "({0})");

            //获取活动列表
            var activitys = await CouponBusiness.GetXYTGHGiftCouponSettingListGroupByActivity(mallId, cardVoucherRuleNo, couponName, activityId, activityName, giftId, giftName, startStartTime: startTime, endEndTime: endTime, pageIndex: pageIndex, pageSize: pageSize);

            //获取对应的审计设置
            var audits = await CouponBusiness.GetXYTGHGiftCouponAuditSettingList(mallId, activitys.Item2.Select(o => o.ID));

            foreach (var activity in activitys.Item2)
            {
                var audit = audits.Find(o => o.XYTGHGiftCouponSettingID == activity.ID);
                if (audit != null)
                {
                    activity.Updator = audit.Updator;
                    activity.UpdatorID = audit.UpdatorID;
                    activity.UpdateTime = audit.UpdateTime;
                    activity.IsDel = audit.IsDel;
                }
                else
                {
                    activity.Updator = "";
                    activity.UpdatorID = 0;
                    activity.UpdateTime = null;
                }
            }
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)activitys.Item1, jsFunc + "({0})");

            ViewBag.DataList = activitys.Item2;
            ViewBag.pager = pager;
            return View(activitys.Item2);
            //ViewBag.DataList = res.Item2;
            //ViewBag.pager = pager;
            //return View(res.Item2);

            //var res = await CouponBusiness.GetXYTGHGiftCouponAuditSettingList(mallId, cardVoucherRuleNo, couponName, activityId, activityName, giftId, giftName, startTime, endTime, pageIndex: pageIndex, pageSize: pageSize);
            //var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item1, jsFunc + "({0})");

            //ViewBag.DataList = res.Item2;
            //ViewBag.pager = pager;
            //return View(res.Item2);
        }

        [HttpPost]
        public async Task<ActionResult> GetCardVoucherRuleByRuleNo(long mallId, string no)
        {
            var request = new { mallID = mallId, fieldName = "RuleNo", fieldValue = no, maxSelectSize = 5 };
            var responseStr = await PostAsync(Config.SiteDomain_CardVoucherMP + "Service/AutoCompleteSuggestForCVR", JsonConvert.SerializeObject(request));
            //var _type = new { code = 0, data = new List<object>() };
            //return JsonResult(new { success = false, data = JsonConvert.DeserializeAnonymousType(responseStr, _type.GetType()) });
            return JsonResult(new { success = true, data = responseStr });
        }

        //[HttpPost]
        //public async Task<ActionResult> GetXYTGHGiftCouponsByActivityId(long mallId, string activityId)
        //{
        //    var data = await CouponBusiness.GetXYTGHGiftCouponSettingList(mallId, activityId);
        //    if (data == null)
        //    {
        //        return JsonResult(new { success = false, message = "无记录" });
        //    }
        //    return JsonResult(new { success = true, data });
        //}

        [HttpPost]
        public async Task<ActionResult> GetXYTGHShopByCardVoucherRuleId(long mallId, long CVRID)
        {
            var shopInfoRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetShopByCVRIDAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetShopByCVRIDParam()
            {
                CVRID = CVRID
            });
            if (shopInfoRes.Code != Coupon.API.ClientCode.APIClientCode.Success)
            {
                return JsonResult(new { success = false, message = shopInfoRes.Message });
            }
            return JsonResult(new { success = true, shopInfoRes.Data });
        }


        #endregion

        /// <summary>
        /// Post提交[异步]
        /// </summary>
        /// <param name="url">地址</param>
        /// <param name="JsonData">待传输的数据（JSON类型的字符串）</param>
        /// <returns></returns>
        public async static Task<string> PostAsync(string url, string JsonData)
        {
            ////设置HttpClientHandler的AutomaticDecompression
            ////var handler = new HttpClientHandler() { AutomaticDecompression = DecompressionMethods.GZip };
            var handler = new HttpClientHandler();
            handler.UseCookies = true;
            using (var http = new HttpClient(handler))
            {

                var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
                var response = await http.PostAsync(url, content);
                //确保HTTP成功状态值
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }
        }


        #region 国旅三亚河心岛项目 满减券上线规则设置后台

        #region 满减券
        //[CheckPermission(PermissionList.XYTGHGiftCouponSettingAdd)]
        public ActionResult HXDCouponRules(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        //[CheckPermission(PermissionList.XYTGHGiftCouponSettingList)]
        public async Task<ActionResult> HXDCouponRulesView(long mallID, HXCCouponRuleType ruleType, string shopName, HXCCouponRuleStatus? ruleStatus, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {

            var res = await CouponBusiness.GetHXDCouponRuleList(mallID, ruleType, shopName, ruleStatus, pageSize, pageIndex, HXCCouponType.Vouchers);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            if (pageIndex == 1 && (int)res.Item2 > 0)
            {
                var rule = res.Item1[0];
                ViewBag.RuleID = rule.ID;
            }
            ViewBag.pager = pager;
            return View(res.Item1);
        }
        //[CheckPermission(PermissionList.XYTGHGiftCouponAuditSettingAdd)]
        public async Task<ActionResult> HXDCouponRuleAdd(long mallID, long? ruleID)
        {
            ViewBag.MallID = mallID;
            if (!ruleID.HasValue)
            {
                return View(new HXDCouponRule());
            }

            //根据ID 获取规则
            var rule = await CouponBusiness.GetHXDRuleByID(ruleID.Value);
            if (rule == null)
            {
                return View(new HXDCouponRule());
            }
            return View(rule);

        }
        #endregion

        #region 折扣券
        public ActionResult HXDDiscountCouponRules(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }
        public async Task<ActionResult> HXDDiscountCouponRulesView(long mallID, string shopName, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {

            var res = await CouponBusiness.GetHXDCouponRuleList(mallID, HXCCouponRuleType.Single, shopName, null, pageSize, pageIndex, HXCCouponType.DiscountCoupon);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            if (pageIndex == 1 && (int)res.Item2 > 0)
            {
                var rule = res.Item1[0];
                ViewBag.RuleID = rule.ID;
            }
            ViewBag.pager = pager;
            return View(res.Item1);
        }
        //[CheckPermission(PermissionList.XYTGHGiftCouponAuditSettingAdd)]
        public async Task<ActionResult> HXDDiscountCouponRuleAdd(long mallID, long? ruleID)
        {
            ViewBag.MallID = mallID;
            if (!ruleID.HasValue)
            {
                return View(new HXDCouponRule());
            }

            //根据ID 获取规则
            var rule = await CouponBusiness.GetHXDRuleByID(ruleID.Value);
            if (rule == null)
            {
                return View(new HXDCouponRule());
            }
            return View(rule);

        }

        public ActionResult HXDCouponVerification(long mallID, HXCCouponType? couponType)
        {
            ViewBag.MallID = mallID;
            if (couponType.HasValue)
            {
                ViewBag.CouponType = couponType;
            }
            return View();
        }
        public async Task<ActionResult> HXDCouponVerificationListView(long mallID, HXCCouponRuleType ruleType, string mobile, string tradeSerialNo, string jsFunc, int pageIndex = 1, int pageSize = 10, HXCCouponType couponType = HXCCouponType.Vouchers)
        {

            var res = await CouponBusiness.GetHXDCouponVerificationList(mallID, ruleType, mobile, tradeSerialNo, pageSize, pageIndex, couponType);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(res.Item1);
        }

        public async Task<ActionResult> HXDCouponRecordDetail(long mallID, long rID, HXCCouponType? couponType)
        {
            ViewBag.MallID = mallID;
            var record = await CouponBusiness.GetHXDCouponRecordByID(rID);
            if (couponType.HasValue)
            {
                ViewBag.CouponType = couponType;
            }
            return View(record);
        }


        #region 核销记录导出
        public async Task<ActionResult> ExportHXDCouponVerificationRecord(long mallID, HXCCouponRuleType ruleType = 0, string mobile = "", string tradeSerialNo = "", int pageIndex = 0, int pageSize = 10, HXCCouponType couponType = HXCCouponType.Vouchers)
        {

            #region 直接下载
            try
            {

                var tuple = await CouponBusiness.GetHXDCouponVerificationList(mallID, ruleType, mobile, tradeSerialNo, pageSize, pageIndex, couponType);

                using (var stream = new ExportUtil().Export(GetVerificationRecordDataTable(tuple.Item1)))
                {
                    var fileName = string.Format("{1}核销信息 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"), couponType == HXCCouponType.Vouchers ? "代金券" : couponType == HXCCouponType.DiscountCoupon ? "折扣券" : "");
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }
        /// <summary>
        /// 导出信息
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetVerificationRecordDataTable(List<HXDCouponRecord> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("编号", typeof(string));
            dt.Columns.Add("券规则类型", typeof(string));
            dt.Columns.Add("核销用户手机号", typeof(string));
            dt.Columns.Add("核销券类型", typeof(string));
            dt.Columns.Add("交易流水号", typeof(string));
            dt.Columns.Add("订单号", typeof(string));
            dt.Columns.Add("核销时间", typeof(string));

            if (list != null)
            {
                foreach (var consume in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["编号"] = consume.ID;
                    dr["券规则类型"] = consume.RuleType.GetDesc();
                    dr["核销用户手机号"] = consume.Mobile;
                    dr["核销券类型"] = consume.CouponType.HasValue ? consume.CouponType.Value.GetDesc() : "";
                    dr["交易流水号"] = consume.TradeSerialNo;
                    dr["订单号"] = consume.OrderNo;
                    dr["核销时间"] = consume.CreatTime.ToLocalTime();

                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        #endregion

        #endregion

        #region  券核销 撤销

        public ActionResult HXDCouponRefund(long mallID, HXCCouponType? couponType)
        {
            ViewBag.MallID = mallID;
            if (couponType.HasValue)
            {
                ViewBag.CouponType = couponType;
            }
            return View();
        }
        public async Task<ActionResult> HXDCouponRefundListView(long mallID, HXCCouponRuleType ruleType, string mobile, string tradeSerialNo, string jsFunc, int pageIndex = 1, int pageSize = 10, HXCCouponType couponType = HXCCouponType.Vouchers)
        {

            var res = await CouponBusiness.GetHXDCouponRefundList(mallID, ruleType, mobile, tradeSerialNo, pageSize, pageIndex, couponType);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(res.Item1);
        }



        #region 撤销核销记录导出
        public async Task<ActionResult> ExportHXDCouponRefundRecord(long mallID, HXCCouponRuleType ruleType = 0, string mobile = "", string tradeSerialNo = "", int pageIndex = 0, int pageSize = 10, HXCCouponType couponType = HXCCouponType.Vouchers)
        {

            #region 直接下载
            try
            {

                var tuple = await CouponBusiness.GetHXDCouponRefundList(mallID, ruleType, mobile, tradeSerialNo, pageSize, pageIndex, couponType);

                using (var stream = new ExportUtil().Export(GetRefundRecordDataTable(tuple.Item1)))
                {
                    var fileName = string.Format("{1}撤销核销信息 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"), couponType == HXCCouponType.Vouchers ? "代金券" : couponType == HXCCouponType.DiscountCoupon ? "折扣券" : "");
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }
        /// <summary>
        /// 导出信息
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetRefundRecordDataTable(List<HXDCouponRecord> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("编号", typeof(string));
            dt.Columns.Add("券规则类型", typeof(string));
            dt.Columns.Add("核销用户手机号", typeof(string));
            dt.Columns.Add("核销券类型", typeof(string));
            dt.Columns.Add("交易流水号", typeof(string));
            dt.Columns.Add("订单号", typeof(string));
            dt.Columns.Add("核销时间", typeof(string));
            dt.Columns.Add("退单流水号", typeof(string));
            dt.Columns.Add("退单号", typeof(string));
            dt.Columns.Add("撤销核销时间", typeof(string));
            dt.Columns.Add("核销状态", typeof(string));

            if (list != null)
            {
                foreach (var consume in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["编号"] = consume.ID;
                    dr["券规则类型"] = consume.RuleType.GetDesc();
                    dr["核销用户手机号"] = consume.Mobile;
                    dr["核销券类型"] = consume.CouponType.HasValue ? consume.CouponType.Value.GetDesc() : "";
                    dr["交易流水号"] = consume.TradeSerialNo;
                    dr["订单号"] = consume.OrderNo;
                    dr["核销时间"] = consume.CreatTime.ToLocalTime();
                    dr["退单流水号"] = consume.RefundTradeSerialNo;
                    dr["退单号"] = consume.RefundOrderNo;
                    dr["撤销核销时间"] = consume.RefundTime.HasValue ? consume.RefundTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                    dr["核销状态"] = consume.RecordStatus.HasValue ? consume.RecordStatus.Value.GetDesc() : "核销成功";
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        #endregion

        #region 手动撤销核销

        public async Task<JsonResult> CouponCancelUseByID(long mallID, long id)
        {
            var record = await CouponBusiness.GetHXDCouponRecordByID(id);
            if (record == null)
            {
                return JsonResult(new { success = false, message = "券核销明细不存在!" });
            }

            #region 调用券撤销核销开放平台券接口

            var couponInfoList = record.CancelUseList.Where(t => t.IsSuccess == false).Select(e => new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam
            {
                MallID = mallID,
                VCode = e.VCode,
                CancelDesc = record.RefundType.HasValue ? (record.RefundType == HXCRefundCouponType.Normal ? "正常退单" : "异常退单") : "",
            }).ToList();
            //var couponInfoList = record.UseInfoList.Select(e => new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam
            //{
            //    MallID = mallID,
            //    VCode = e.VCode,
            //    CancelDesc = record.RefundType.HasValue ? (record.RefundType == HXCRefundCouponType.Normal ? "正常退单" : "异常退单") : "",
            //}).ToList();


            var param = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelVerifiParam()
            {
                ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.MP,
                ChangePeople = Identity.CMSUser.Name,
                ChangePeopleID = Identity.CMSUser.ID,
                CouponInfoList = couponInfoList,
                ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web,
            };
            var cancelUseResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi(param);
            #endregion

            if (cancelUseResponse.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                var cancelUse = Mc.Util.ModelConverter.ConvertObject<List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifi>, List<HXDCancelUseByVCodes>>(cancelUseResponse.Data.CouponInfoList);

                if (cancelUse.All(e => e.IsSuccess))
                {
                    record.RecordStatus = Enum.Coupon.HXCCouponRecordStatus.RefundSuccess;
                }
                else if (cancelUse.All(e => !e.IsSuccess))
                {
                    record.RecordStatus = Enum.Coupon.HXCCouponRecordStatus.RefundFail;
                }
                else
                {
                    record.RecordStatus = Enum.Coupon.HXCCouponRecordStatus.RefundPartialSuccess;
                }

                foreach (var couponCancelUse in cancelUse)
                {
                    var recordCoupon = record.CancelUseList.FirstOrDefault(e => e.VCode == couponCancelUse.VCode);
                    if (recordCoupon != null)
                    {
                        recordCoupon.IsSuccess = couponCancelUse.IsSuccess;
                        recordCoupon.CVIID = couponCancelUse.CVIID;
                        recordCoupon.CVRID = couponCancelUse.CVRID;
                        recordCoupon.Msg = couponCancelUse.Msg;
                        recordCoupon.Code = couponCancelUse.Code;
                    }
                }
                //record.RefundTradeSerialNo = "11199999919991111";
                //record.RefundType = HXCRefundCouponType.Normal;
                //record.CancelUseList = cancelUse;


                record.RefundTime = DateTime.Now;
                //更新 核销记录表
                await CouponBusiness.HXDUpdateCouponRecord(record);
                return JsonResult(new { success = true });
            }
            return JsonResult(new { success = false });
        }


        #endregion


        #endregion




        public ActionResult SelectShopView(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        public async Task<JsonResult> UpdateCouponRuleStatus(long id, int status)
        {
            var rule = await CouponBusiness.GetHXDRuleByID(id);
            if (rule == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }
            rule.UpdatorID = Identity.CMSUser.ID;
            rule.Updator = Identity.CMSUser.Name;
            rule.UpdateTime = DateTime.Now;
            if (status == 1)
            {
                rule.RuleStatus = Mc.Custom.Enum.Coupon.HXCCouponRuleStatus.Normal;
            }
            else if (status == 2)
            {
                rule.RuleStatus = Mc.Custom.Enum.Coupon.HXCCouponRuleStatus.Freeze;
            }

            await CouponBusiness.HXDUpdateCouponRule(rule);
            return JsonResult(new { success = true });
        }

        public async Task<JsonResult> HXDDeleteRule(long ruleID)
        {
            var model = new HXDCouponRule();
            model.UpdateTime = DateTime.Now;
            model.Updator = Identity.CMSUser.Name;
            model.UpdatorID = Identity.CMSUser.ID;
            await CouponBusiness.HXDDeleteRule(ruleID, model);
            return JsonResult(new { success = true });
        }



        #region 报错 修改 券规则内容
        [HttpPost]
        //[CheckPermission(PermissionList.CustomBirthdayGiftCouponAddGroupSave)]
        public async Task<JsonResult> SaveCouponRule(string fromdata)
        {

            if (string.IsNullOrWhiteSpace(fromdata))
            {
                return Json(new { success = false, err = "提交的数据为空" });
            }

            try
            {
                var submitGroup = JsonConvert.DeserializeObject<HXDCouponRule>(fromdata);

                if (submitGroup.ID > 0)
                {
                    var group = await CouponBusiness.GetHXDRuleByID(submitGroup.ID);
                    if (group != null)
                    {
                        // 更新 分组信息
                        group.UpdateTime = DateTime.Now;
                        group.UpdatorID = Identity.CMSUser.ID;
                        group.Updator = Identity.CMSUser.Name;

                        group.RuleType = submitGroup.RuleType;
                        group.ActivityStartTime = submitGroup.ActivityStartTime;
                        group.ActivityEndTime = submitGroup.ActivityEndTime;
                        group.RuleAmount = submitGroup.RuleAmount;
                        group.DiscountAmount = submitGroup.DiscountAmount;
                        group.RuleStartTime = submitGroup.RuleStartTime;
                        group.RuleEndTime = submitGroup.RuleEndTime;
                        group.ApprovalShopList = submitGroup.ApprovalShopList;
                        group.RuleStatus = submitGroup.RuleStatus;
                        await CouponBusiness.HXDUpdateCouponRule(group);

                        return Json(new { success = true });
                    }
                }

                submitGroup.Creator = Identity.CMSUser.Name;
                submitGroup.CreatorID = Identity.CMSUser.ID;
                submitGroup.CreateTime = DateTime.Now;
                submitGroup.UpdateTime = DateTime.Now;
                submitGroup.RuleStatus = submitGroup.RuleStatus;

                await CouponBusiness.HXDInsertCouponRule(submitGroup);

                return Json(new { success = true, groupID = submitGroup.ID });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
        #endregion


        #endregion

        #region 旅悦荟
        [CheckPermission(PermissionList.LyhCouponSets)]
        [HttpGet]
        public ActionResult LyhCouponSets(long mallID)
        {
            return View();
        }

        [CheckPermission(PermissionList.LyhCouponSets)]
        public async Task<ActionResult> LyhCouponSetsView(long mallId, string jsFunc, string cardVoucherRuleID, string couponName, DateTime? startStartTime = null, DateTime? endStartTime = null, DateTime? startEndTime = null, DateTime? endEndTime = null, int pageIndex = 1, int pageSize = 10)
        {
            var res = await CouponBusiness.GetXYTGHGiftCouponSettingList(mallId, cardVoucherRuleID, couponName, "", "", "", "", startStartTime, endStartTime, startEndTime, endEndTime, pageIndex: pageIndex, pageSize: pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item1, jsFunc + "({0})");

            ViewBag.DataList = res.Item2;
            ViewBag.pager = pager;
            return View(res.Item2);
        }
        [CheckPermission(PermissionList.LyhCouponSetAdd)]
        [HttpGet]
        public ActionResult LyhCouponSetAdd(long mallID)
        {
            ViewBag.MallID = mallID;
            return View(new XYTGHGiftCouponSetting());
        }
        [CheckPermission(PermissionList.LyhCouponSetEdit)]
        [HttpGet]
        public async Task<ActionResult> LyhCouponSetEdit(long mallID, long id)
        {
            var entity = await CouponBusiness.GetXYTGHGiftCouponSetting(mallID, id);
            return View(entity);
        }

        [CheckPermission(PermissionList.LyhCouponSetEdit)]
        [HttpPost]
        [ValidateInput(false)]
        public async Task<ActionResult> LyhCouponSetEdit(XYTGHGiftCouponSetting entity)
        {
            entity.UpdatorID = Identity.CMSUser.ID;
            entity.Updator = Identity.CMSUser.Name;
            //判断卡券规则编号与开始结束时间段
            if (await CouponBusiness.XYTGHGiftCouponSettingExist(entity.ID, entity.MallID, entity.CardVoucherRuleNo, entity.StartTime, entity.EndTime))
            {
                return JsonResult(new { success = false, msg = "该卡券规则在此时间段已存在" });
            }
            await CouponBusiness.SaveXYTGHGiftCouponSetting(entity);
            return JsonResult(new { success = true });
        }


        #endregion



        #region 二期 现金券活动
        [CheckPermission(PermissionList.LyhCashCouponLog)]
        public ActionResult LyhCashCoupon(long mallID)
        {
            return View();
        }
        [CheckPermission(PermissionList.LyhCashCouponLog)]
        public async Task<ActionResult> LyhCashCouponView(long mallId, string jsFunc, string mobile, long? userID, int pageIndex = 1, int pageSize = 10)
        {
            var res = await CouponBusiness.GetCashCouponRecordList(mallId, mobile, userID, pageSize, pageIndex);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(res.Item1);
        }

        public async Task<ActionResult> ExportCashCouponList(long mallId, string mobile = "", long userID = 0, int pageIndex = 1, int pageSize = 100000)
        {

            #region 直接下载
            try
            {

                var tuple = await CouponBusiness.GetCashCouponRecordList(mallId, mobile, userID, pageSize, pageIndex);

                using (var stream = new ExportUtil().Export(GetExchangeCashCouponRecordDataTable(tuple.Item1)))
                {
                    var fileName = string.Format("现金券活动领取记录 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }

        /// <summary>
        /// 导出信息
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetExchangeCashCouponRecordDataTable(List<CustomCouponRecord> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("编号", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("身份证号", typeof(string));
            dt.Columns.Add("当次领取数量", typeof(string));
            dt.Columns.Add("领取时间", typeof(string));

            if (list != null)
            {
                foreach (var consume in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["编号"] = consume.ID;
                    dr["手机号"] = consume.Mobile;
                    dr["身份证号"] = consume.IDNumber;
                    dr["当次领取数量"] = consume.GetCount;
                    dr["领取时间"] = consume.UpdateTime.Value.ToLocalTime();

                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }


        #endregion


        #region 券接口
        [HttpPost]
        public async Task<ActionResult> GetCouponRuleDetail(long mallId, long cvrId)
        {
            var cvrRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRuleTemplateAsync(new Coupon.API.ContractModel.DTO.V1.Rule.GetRuleTemplateParam()
            {
                MallID = mallId,
                RuleID = cvrId,
            });
            return JsonResult(cvrRes);
        }
        #endregion


        #region 仁恒置地客户经理券
        /// <summary>
        /// 仁恒置地客户经理券
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomerCouponList)]
        public async Task<ActionResult> CustomerCouponList(long mallId)
        {
            ViewBag.CustomerList = await CustomerManagerBusiness.GetCustomerList(mallId);
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> CustomerCouponListView(long mallId, string jsFunc, string customerID, string mobile, string cardNo, DateTime? startDate, DateTime? endDate, int pageIndex = 1, int pageSize = 10)
        {
            var tuple = await CustomerManagerBusiness.GetListAsync(mallId, customerID, mobile, cardNo, startDate, endDate, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");

            ViewBag.pager = pager;
            return View(tuple.Item1);
        }


        [CheckPermission(PermissionList.CustomerCouponListExport)]
        public async Task<ActionResult> ExportCustomerCouponList(long mallId, string customerID, string mobile, string cardNo, DateTime? startDate, DateTime? endDate)
        {
            #region 直接下载
            try
            {
                var list = await CustomerManagerBusiness.GetListAsync(mallId, customerID, mobile, cardNo, startDate, endDate);
                var exportDatas = Mc.Util.ModelConverter.ConvertObject<List<CustomerManagerForMemberCoupon>, List<CustomerManagerForMemberCouponExcelModel>>(list);
                using (var stream = ExportUtil.Export(exportDatas))
                {
                    var fileName = string.Format("仁恒客户经理券过期{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }

        #endregion
    }
}