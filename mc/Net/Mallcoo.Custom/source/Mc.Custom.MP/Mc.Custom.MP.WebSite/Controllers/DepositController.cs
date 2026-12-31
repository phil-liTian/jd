using Gma.QrCodeNet.Encoding;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.Entity.Apply;
using Mc.Custom.Entity.CommonModel;
using Mc.Custom.Entity.Deposit;
using Mc.Custom.Enum.Deposit;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using Mc.MallCardHelper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;



namespace Mc.Custom.MP.WebSite.Controllers
{
    public class DepositController : BaseController
    {
        #region Deposit Config
        [CheckPermission(PermissionList.CustomDepositCard)]
        public async Task<ActionResult> Config(long mallID = 10232)
        {//储值卡基础配置
            ViewBag.MallID = mallID;
            var config = await DepositBusiness.GetConfig(mallID);
            if (config != null)
            {
                return View(config);
            }
            var cModel = new DepositConfig();
            cModel.CardImage = "sp_mall/69/dc/7c/29-81e2-41cf-9c33-37ec8628ba21.png";
            return View(cModel);
        }


        /// <summary>
        /// 保存内容
        /// </summary>
        /// <param name="postData">提交数据</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomDepositCard)]
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveConfig(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            try
            {
                var submited = JsonConvert.DeserializeObject<Mc.Custom.Entity.Deposit.DepositConfig>(postData);
                if (submited.ID > 0)
                {
                    var config = await DepositBusiness.GetConfig(submited.MallID);
                    config.TelType = submited.TelType;
                    config.Code = submited.Code;
                    config.CodeNumber = submited.CodeNumber;
                    config.PhoneNumber = submited.PhoneNumber;
                    config.Notes = submited.Notes;
                    config.CardImage = submited.CardImage;
                    config.Description = Server.UrlDecode(submited.Description);
                    config.Agreement = Server.UrlDecode(submited.Agreement);
                    config.UpdateTime = DateTime.Now;
                    config.Updator = Identity.CMSUser.Name;
                    config.UpdatorID = Identity.CMSUser.ID;

                    await DepositBusiness.Update(config);
                }
                else
                {
                    submited.Description = Server.UrlDecode(submited.Description);
                    submited.Agreement = Server.UrlDecode(submited.Agreement);
                    submited.Creator = Identity.CMSUser.Name;
                    submited.CreatorID = Identity.CMSUser.ID;
                    submited.CreateTime = DateTime.Now;

                    await DepositBusiness.Insert(submited);
                }

                return Json(new { success = true, aid = submited.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
        #endregion

        #region 储蓄卡会员列表
        [CheckPermission(PermissionList.CustomDepositMemberList)]
        public async Task<ActionResult> MemberList(long mallID = 10232)
        {//储值卡基础配置
            ViewBag.MallID = mallID;
            return View();
        }

        [CheckPermission(PermissionList.CustomDepositMemberList)]
        public async Task<ActionResult> MemberInfo(long mallID = 10232, long ID = 0)
        {
            //储值卡会员信息
            ViewBag.mallID = mallID;


            var info = await DepositBusiness.GetMemberInfoByID(mallID, ID);
            if (info == null)
            {
                info = new DepositMember();
            }
            else
            {
                var userRes = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = mallID,
                    UID = info.UID,
                });
                if (userRes.Code == 1)
                {
                    var userData = userRes.Data;
                    info.Mobile = userData.Mobile;
                    info.Name = userData.UserName;
                    //if (userData.Gender_New.HasValue)
                    //{
                    info.Gender = userData.Gender_New.HasValue ? userData.Gender_New.Value : 0;
                    //}

                    //if (userData.Birthday.HasValue)
                    //{
                    info.Birthday = userData.Birthday.HasValue ? userData.Birthday.Value.ToString("yyyy-MM-dd") : "";
                    //}
                    info.IdentificationNumber = userData.IDNum;
                    info.City = "";
                    if (userData.ProvincialAreas != null)
                    {
                        dynamic cityInfo = JsonConvert.DeserializeObject(userData.ProvincialAreas + "");
                        if (cityInfo != null)
                        {
                            info.City = $"{cityInfo.Province} {cityInfo.City} {cityInfo.Districts}";
                            //info.CityCodes = cityInfo.ProvinceID + "," + cityInfo.CityID + "," + cityInfo.DistrictsID;
                        }
                    }
                    info.Address = userData.Address;
                    info.HadChild = userData.HasChildren.HasValue ? (int)userData.HasChildren.Value : 0;
                    info.Children = new List<Mc.Custom.Entity.Deposit.Child>();
                    if (userData.ChildrenCount_New.HasValue && userData.ChildrenCount_New.Value > 0)
                    {
                        for (var i = 0; i < userData.ChildrenCount_New.Value; i++)
                        {
                            var child = new Mc.Custom.Entity.Deposit.Child();
                            child.CName = GetModelValue("Remark" + (i * 4 + 3), userData);
                            var gender = GetModelValue("Remark" + (i * 4 + 4), userData);
                            child.CGender = (gender == "男" ? Mall.Enum.GenderType.Male : gender == "女" ? Mall.Enum.GenderType.Female : Mall.Enum.GenderType.Unknown);
                            child.CBirthday = GetModelValue("Remark" + (i * 4 + 5), userData);
                            child.CSchool = GetModelValue("Remark" + (i * 4 + 6), userData);
                            info.Children.Add(child);
                        }
                    }

                }
            }

            return View(info);
        }

        /// <summary>
        /// partial页面
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="CardNo"></param>
        /// <param name="DepositNo"></param>
        /// <param name="CardTimeStart"></param>
        /// <param name="CardTimeEnd"></param>
        /// <param name="Mobile"></param>
        /// <param name="MoneyStart"></param>
        /// <param name="MoneyEnd"></param>
        /// <param name="Status"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>

        [CheckPermission(PermissionList.CustomDepositMemberList)]
        public async Task<ActionResult> MemberListView(long MallID, string CardNo, DateTime? CardTimeStart, DateTime? CardTimeEnd, string Mobile, double? MoneyStart, double? MoneyEnd, string HadChild, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            //decimal? ms = null;
            //decimal? me = null;
            //if (MoneyStart != "")
            //{
            //    ms = decimal.Parse(MoneyStart);
            //}
            //if (MoneyEnd != "")
            //{
            //    me = decimal.Parse(MoneyEnd);
            //}
            var listRet = await DepositBusiness.GetMemberList(MallID, CardNo, CardTimeStart, CardTimeEnd, Mobile, MoneyStart, MoneyEnd, HadChild, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }

        /// <summary>
        /// partial页面
        /// 消费记录
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="Mobile"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>

        [CheckPermission(PermissionList.CustomDepositMemberList)]
        public async Task<ActionResult> ExpenseListView(long MallID, string CardNo, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {

            string systemTime = DateTime.Now.ToString("yyyyMMdd");// HH:mm:ss
            string oldTime = DateTime.Now.AddDays(-30).ToString("yyyyMMdd");// HH:mm:ss
            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new Mc.MVip.Contract.Param.AnyParam
            {
                MallID = MallID,
                Method = "SaleRecordQuery",
                Args = new List<string> { CardNo, oldTime, systemTime }
            })).ConfigureAwait(false);

            if (member.Code != (int)CodeEnum.Success)
            {
                //var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, 0, jsFunc + "({0})");
                //ViewBag.pager = pager;
                return View(new List<ExpenseModel>());
            }
            else
            {
                var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<ExpenseListModel>(member.Data);
                // var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)bindResObj.data.Count(), jsFunc + "({0})");
                // ViewBag.pager1 = pager;
                return View(bindResObj.data);
            }

        }

        #endregion

        #region 储蓄卡充值记录
        [CheckPermission(PermissionList.CustomDepositPayList)]
        public async Task<ActionResult> PayList(long mallID = 10232, string cardNo = "")
        {//储值卡基础配置
            ViewBag.mallID = mallID;
            ViewBag.cardNo = cardNo;
            return View();
        }
        /// <summary>
        /// partial页面
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="CardNo"></param>
        /// <param name="DepositNo"></param>
        /// <param name="Mobile"></param>
        /// <param name="MoneyStart"></param>
        /// <param name="MoneyEnd"></param>
        /// <param name="TimeStart"></param>
        /// <param name="TimeEnd"></param>
        /// <param name="Status"></param>
        /// <param name="PayStatus"></param>
        /// <param name="ChannelStatus"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>

        [CheckPermission(PermissionList.CustomDepositPayList)]
        public async Task<ActionResult> PayListView(long MallID, string CardNo, string OrderNo, string Mobile, double? MoneyStart, double? MoneyEnd, DateTime? TimeStart, DateTime? TimeEnd, DepositPayStatus? Status, DepositPayType? PayType, int? PayChannel, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            //decimal? ms = null;
            //decimal? me = null;
            //if (MoneyStart != "")
            //{
            //    ms = decimal.Parse(MoneyStart);
            //}
            //if (MoneyEnd != "")
            //{
            //    me = decimal.Parse(MoneyEnd);
            //}
            var listRet = await DepositBusiness.GetPayList(MallID, CardNo, OrderNo, Mobile, MoneyStart, MoneyEnd, TimeStart, TimeEnd, Status, PayType, PayChannel, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }

        [HttpPost]
        [CheckPermission(PermissionList.CustomDepositPayList)]
        public async Task<ActionResult> OrderLog(long mallId, string orderNo)
        {
            var order = await DepositBusiness.GetPayOrder(mallId, orderNo);
            var result = JsonConvert.SerializeObject(new { success = true, data = order.Logs }, new JsonSerializerSettings()
            {
                DateFormatString = "yyyy-MM-dd HH:mm:ss"
            });
            return Content(result, "application/json", System.Text.Encoding.UTF8);
        }
        #endregion

        #region 刷新订单状态
        [CheckPermission(PermissionList.CustomDepositPayList)]
        public async Task<JsonResult> UpdatePayStatus(long MallID, string OrderId, DepositPayStatus Status)
        {
            //DepositPayStatus? payStatus = null;
            //if (Status == "1")
            //{
            //    payStatus = DepositPayStatus.Success;
            //}else if (Status == "11")
            //{
            //    payStatus = DepositPayStatus.Refunded;
            //}
            var order = await DepositBusiness.UpdatePayOrder(MallID, OrderId, Status);
            if (order == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }

            return JsonResult(new { success = true });
        }
        #endregion


        #region 导出会员列表

        /// <summary>
        /// 根据筛选条件导出猫酷对账单
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="itemName"></param>
        /// <param name="productLPrice"></param>
        /// <param name="productHPrice"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="status"></param>
        /// <param name="payType"></param>
        /// <param name="orderNo"></param>
        /// <param name="keyword"></param>
        /// <returns></returns>
        //[HttpPost]
        [CheckPermission(PermissionList.CustomDepositMemberList)]
        public async Task<ActionResult> ExportDepositMemberRecordData(long MallID, string CardNo, DateTime? CardTimeStart, DateTime? CardTimeEnd, string Mobile, double? MoneyStart, double? MoneyEnd, string HadChild, string jsFunc, int pageIndex = 1, int pageSize = 1000000)
        {
            //decimal? ms = null;
            //decimal? me = null;
            //if (MoneyStart != "")
            //{
            //    ms = decimal.Parse(MoneyStart);
            //}
            //if (MoneyEnd != "")
            //{
            //    me = decimal.Parse(MoneyEnd);
            //}
            #region 直接下载
            try
            {
                if (CardTimeStart.HasValue && CardTimeEnd.HasValue )
                {
                    DateTime sixMonthsLater = CardTimeStart.Value.AddMonths(6);
                    if (CardTimeEnd > sixMonthsLater)
                    {
                        return Json(new { IsSuccess = false, err = "仅支持导出六个月内的数据" }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    CardTimeEnd = DateTime.Now.Date;
                    CardTimeStart = CardTimeEnd.Value.AddMonths(-6).Date;
                }

                var listRet = await DepositBusiness.GetMemberList(MallID, CardNo, CardTimeStart, CardTimeEnd, Mobile, MoneyStart, MoneyEnd, HadChild, pageIndex, pageSize);

                using (var stream = new ExportUtil().Export(GetExchangeRecordDataTable(listRet.Item2)))
                {
                    var fileName = string.Format("储值卡会员列表{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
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
        /// 导出会员信息
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetExchangeRecordDataTable(List<DepositMember> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("储值卡开通时间", typeof(string));
            dt.Columns.Add("储值卡余额", typeof(string));
            dt.Columns.Add("姓名", typeof(string));
            dt.Columns.Add("性别", typeof(string));
            dt.Columns.Add("生日", typeof(string));
            dt.Columns.Add("详细地址", typeof(string));
            dt.Columns.Add("子女数量", typeof(string));
            dt.Columns.Add("推荐人编号", typeof(string));

            if (list != null)
            {
                foreach (var account in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["会员卡号"] = account.CardNo;
                    dr["手机号"] = account.Mobile;
                    dr["储值卡开通时间"] = account.OpenCardTime.HasValue ? account.OpenCardTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                    dr["储值卡余额"] = account.Balance;
                    dr["姓名"] = account.Name;
                    dr["性别"] = account.Gender == Mall.Enum.GenderType.Male ? "男" : account.Gender == Mall.Enum.GenderType.Female ? "女" : "";
                    dr["生日"] = account.Birthday;
                    dr["详细地址"] = account.City + account.Address;
                    dr["子女数量"] = account.HadChild;
                    dr["推荐人编号"] = account.RecommenderNo;

                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }


        #endregion


        #region 导出充值列表

        //[HttpPost]
        [CheckPermission(PermissionList.CustomDepositPayList)]
        public async Task<ActionResult> ExportDepositPayRecordData(long MallID, string CardNo, string OrderNo, string Mobile, double? MoneyStart, double? MoneyEnd, DateTime? TimeStart, DateTime? TimeEnd, DepositPayStatus? Status, DepositPayType? PayType, int? PayChannel, string jsFunc, int pageIndex = 1, int pageSize = 1000000)
        {
            //decimal? ms = null;
            //decimal? me = null;
            //if (MoneyStart != "")
            //{
            //    ms = decimal.Parse(MoneyStart);
            //}
            //if (MoneyEnd != "")
            //{
            //    me = decimal.Parse(MoneyEnd);
            //}
            #region 直接下载
            try
            {
                if (TimeStart.HasValue && TimeEnd.HasValue)
                {
                    DateTime sixMonthsLater = TimeStart.Value.AddMonths(6);
                    if (TimeEnd > sixMonthsLater)
                    {
                        return Json(new { IsSuccess = false, err = "仅支持导出六个月内的数据" }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    TimeEnd = DateTime.Now.Date;
                    TimeStart = TimeEnd.Value.AddMonths(-6).Date;
                }

                var listRet = await DepositBusiness.GetPayList(MallID, CardNo, OrderNo, Mobile, MoneyStart, MoneyEnd, TimeStart, TimeEnd, Status, PayType, PayChannel, pageIndex, pageSize);

                using (var stream = new ExportUtil().Export(GetExchangePayRecordDataTable(listRet.Item2)))
                {
                    var fileName = string.Format("储值卡充值列表{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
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
        /// 导出会员充值信息
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetExchangePayRecordDataTable(List<DepositPay> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("订单编号", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("支付时间", typeof(string));
            dt.Columns.Add("支付金额（元）", typeof(string));
            dt.Columns.Add("充值时间", typeof(string));
            dt.Columns.Add("储值卡余额（元）", typeof(string));
            dt.Columns.Add("创建时间", typeof(string));
            dt.Columns.Add("充值方式", typeof(string));
            dt.Columns.Add("支付渠道", typeof(string));
            dt.Columns.Add("状态", typeof(string));

            if (list != null)
            {
                foreach (var account in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["订单编号"] = account.OrderNo;
                    dr["会员卡号"] = account.CardNo;
                    dr["手机号"] = account.Mobile;
                    dr["支付时间"] = account.PaymentTime.HasValue ? account.PaymentTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                    dr["支付金额（元）"] = account.PayMoney;
                    dr["充值时间"] = account.PayTime.HasValue ? account.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                    dr["储值卡余额（元）"] = account.Balance;
                    dr["创建时间"] = account.CreateTime.HasValue ? account.CreateTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                    dr["充值方式"] = account.PayType.Description();
                    dr["支付渠道"] = account.PayChannel == PayType.NoSelect ? "" : account.PayChannel.Description();
                    dr["状态"] = account.Status.Description();

                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }


        #endregion


        #region

        /// <summary>
        /// 获取类中的属性值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        public string GetModelValue(string FieldName, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object o = Ts.GetProperty(FieldName).GetValue(obj, null);
                string Value = Convert.ToString(o);
                if (string.IsNullOrEmpty(Value)) return null;
                return Value;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 设置类中的属性值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="Value"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        public bool SetModelValue(string FieldName, string Value, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object v = Convert.ChangeType(Value, Ts.GetProperty(FieldName).PropertyType);
                Ts.GetProperty(FieldName).SetValue(obj, v, null);
                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region 储值卡红包充值列表
        /// <summary>
        /// 红包充值列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomDepositRedEnvelopePayList)]
        public ActionResult RedEnvelopePayList(long mallID)
        {
            return View();
        }
        /// <summary>
        /// 红包充值列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomDepositRedEnvelopePayList)]
        public async Task<ActionResult> RedEnvelopePayListView(long MallID, string CardNo, string OrderNo, string Mobile, double? MoneyStart, double? MoneyEnd, DateTime? TimeStart, DateTime? TimeEnd, DepositRedEnvelopePayStatus? Status, int? PayChannel, string jsFunc, string RedEnvelopeID, int pageIndex = 1, int pageSize = 10)
        {
            var listRes = await DepositBusiness.GetRedEnvelopePayList(MallID, CardNo, OrderNo, Mobile, MoneyStart, MoneyEnd, TimeStart, TimeEnd, Status, PayChannel, RedEnvelopeID, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRes.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRes.Item1);
        }
        /// <summary>
        /// 红包充值log
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomDepositRedEnvelopePayList)]
        public async Task<ActionResult> RedEnvelopePayOrderLog(long mallId, string orderNo)
        {
            var order = await DepositBusiness.GetRedEnvelopePayOrder(mallId, orderNo);
            var result = JsonConvert.SerializeObject(new { success = true, data = order.Logs }, new JsonSerializerSettings()
            {
                DateFormatString = "yyyy-MM-dd HH:mm:ss"
            });
            return Content(result, "application/json", System.Text.Encoding.UTF8);
        }
        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="CardNo"></param>
        /// <param name="OrderNo"></param>
        /// <param name="Mobile"></param>
        /// <param name="MoneyStart"></param>
        /// <param name="MoneyEnd"></param>
        /// <param name="TimeStart"></param>
        /// <param name="TimeEnd"></param>
        /// <param name="Status"></param>
        /// <param name="PayChannel"></param>
        /// <param name="jsFunc"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomDepositRedEnvelopePayList)]
        public async Task<ActionResult> ExportRedEnvelopePayOrder(long MallID, string CardNo, string OrderNo, string Mobile, double? MoneyStart, double? MoneyEnd, DateTime? TimeStart, DateTime? TimeEnd, DepositRedEnvelopePayStatus? Status, int? PayChannel, string RedEnvelopeID)
        {
            #region 直接下载
            try
            {
                var listRes = await DepositBusiness.GetRedEnvelopePayList(MallID, CardNo, OrderNo, Mobile, MoneyStart, MoneyEnd, TimeStart, TimeEnd, Status, PayChannel, RedEnvelopeID, 0, 0);

                using (var stream = new ExportUtil().Export(GetRedEnvelopePayDataTable(listRes.Item1)))
                {
                    var fileName = string.Format("红包充值记录{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }

        public DataTable GetRedEnvelopePayDataTable(List<DepositRedEnvelopePay> list)
        {

            DataTable dt = new DataTable();
            dt.Columns.Add("订单编号", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("充值时间", typeof(string));
            dt.Columns.Add("充值金额(元)", typeof(string));
            dt.Columns.Add("支付时间", typeof(string));
            dt.Columns.Add("支付渠道", typeof(string));
            dt.Columns.Add("状态", typeof(string));
            if (list != null)
            {
                foreach (var item in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["订单编号"] = item.OrderNo;
                    dr["会员卡号"] = item.CardNo;
                    dr["手机号"] = item.Mobile;
                    dr["充值时间"] = item.CreateTime.HasValue ? item.CreateTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                    dr["充值金额(元)"] = item.PayMoney;
                    dr["支付时间"] = item.PaymentTime.HasValue ? item.PaymentTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                    dr["支付渠道"] = item.PayChannel == PayType.NoSelect ? "" : item.PayChannel.Description();
                    dr["状态"] = item.Status.Description();
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }
        #endregion

        #region 生成地址
        /// <summary>
        /// 生成地址
        /// </summary>
        /// <returns></returns>
        public ActionResult GetDepositQr(long mallid)
        {

            return View();

        }
        /// <summary>
        /// 下载二维码
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult DownloadQr(string queryString, int width, int height)
        {
            string base64Str = "";
            using (MemoryStream strem = Web.Util.QRCode.CreateQrStream(queryString, new Point(width, height), ErrorCorrectionLevel.H))
            {
                base64Str = Convert.ToBase64String(strem.ToArray());
            }
            return JsonResult(new { success = true, data = base64Str });
        }
        #endregion


        #region【park1903】【储值卡业务+券核销】


        [CheckPermission(PermissionList.CustomDepositCouponOrderList)]
        public async Task<ActionResult> OrderList(long mallId)
        {
            return View();
        }
        [CheckPermission(PermissionList.CustomDepositCouponOrderList)]
        public async Task<ActionResult> OrderListView(long mallId, int pageIndex, int pageSize, string jsFunc, string cardNo, string mobile, string shopName, string couponID, DateTime? payTimeStart, DateTime? payTimeEnd, string orderNo, DepositCouponOrderStatus? status)
        {
            var tuple = await DepositBusiness.GetOrderListAsync(mallId, status, cardNo, mobile, shopName, couponID, orderNo,payTimeStart,payTimeEnd, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            ViewBag.DataList = tuple.Item1;
            ViewBag.pager = pager;
            return View();
        }
        /// <summary>
        /// 商户二维码列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomDepositShopQRList)]
        public async Task<ActionResult> ShopQRList(long mallId)
        {
            ViewBag.MallID = mallId;
            var shopIDs = await DepositBusiness.GetShopListAsync(mallId, "", 0, 10);
            if (shopIDs != null && shopIDs.Item2 > 0)
            {
                var shops = shopIDs.Item1.Select(o => o.ShopID).ToList();
                ViewBag.UnSelectShop = string.Join(",", shops);
            }
            return View();
        }
        [CheckPermission(PermissionList.CustomDepositShopQRList)]
        public async Task<ActionResult> ShopQRListView(long mallId, int pageIndex, int pageSize, string jsFunc, string shopName)
        {
            var tuple = await DepositBusiness.GetShopListAsync(mallId, shopName, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            var mhost = WebConfig.SiteDomain_CustomM;

            string ShopQRUrl = $"{mhost}{mallId}/card/cardPay?ShopID=_shopid_";
            ViewBag.ShopQRUrl = ShopQRUrl;
            return View(tuple.Item1);
        }

        /// <summary>
        /// 报错商户
        /// </summary>
        /// <param name="formData"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<JsonResult> SaveShopList(string formData, long mallID)
        {
            if (string.IsNullOrEmpty(formData))
                return Json(new { success = false, message = "请选择商户" });
            var listJson = JsonConvert.DeserializeObject<List<DepositShop>>(formData);
            foreach (var item in listJson)
            {
                item.MallID = mallID;
                item.CreateTime = DateTime.Now;
                item.CreatorID = Identity.CMSUser.ID;
                item.Creator = Identity.CMSUser.Name;
                await DepositBusiness.InsertShop(item);
            }
            return Json(new { success = true });
        }


        #region 导出二维码

        /// <summary>
        /// 导出指定商户二维码
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ShopID"></param>
        /// <returns></returns>
        public async Task<ActionResult> ExportZip(long mallID, string ShopName)
        {
            //获取二维码数据
            try
            {
                var shopIDs = await DepositBusiness.GetShopListAsync(mallID, ShopName, 0, 10);
                if (shopIDs != null && shopIDs.Item2 > 0)
                {
                    string ShopQRUrl = string.Format("https://m.mallcoo.cn/a/custom/{0}/card/cardPay?shopid=_shopid_", mallID);
                    string fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "商户收款二维码.zip";
                    var zipResult = ZIPQRCreate.ZipQRCodes(Server, mallID, shopIDs.Item1.Select(x => new ZIPQRCreate.QR()
                    {
                        QrName = "商户ID_" + x.ShopID,
                        QrValue = ShopQRUrl.Replace("_shopid_", x.ShopID.ToString())
                    }).ToList(), fileName, Server.MapPath("~/Temp/DepositShopQR/"));
                    if (zipResult.Key == true)
                    {
                        return File(zipResult.Value, "application/x-zip-compressed", fileName);
                    }
                    else
                    {
                        return File(Encoding.UTF8.GetBytes(zipResult.Value), "text/plan", "导出失败.txt");
                    }
                }
                return File(Encoding.UTF8.GetBytes("当前没有指定商户"), "text/plan", "导出失败.txt");

            }
            catch (Exception ex)
            {
                return File(Encoding.UTF8.GetBytes(ex.Message), "text/plan", "导出失败.txt");
            }
        }

        /// <summary>
        /// 导出二维码
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="configId"></param>
        /// <returns></returns>
        public ActionResult ExportShopQRFile(long mallID, long? ShopID)
        {
            if (mallID < 1 || ShopID.HasValue == false || ShopID.Value < 1)
            {
                return File(new byte[0] { }, "text/plan", "导出失败.txt");
            }
            var mhost = WebConfig.SiteDomain_CustomM;
            //二维码链接拼接
            using (var stream = QrCodeStream($"{mhost}{mallID}/card/cardPay?ShopID={ShopID}", 1000, 1000, ErrorCorrectionLevel.M))
            {
                return File(stream.ToArray(), "file/image", $"{ShopID}.png");
            }
        }
        public MemoryStream QrCodeStream(string qr, int w = 270, int h = 270, ErrorCorrectionLevel l = ErrorCorrectionLevel.M)
        {
            qr = HttpUtility.UrlDecode(qr);
            Point? point = new Point(w, h);

            int qrCodeWidth = point.HasValue ? point.Value.X : 110;
            QrEncoder qrEncoder = new QrEncoder(l);
            QrCode qrCode = new QrCode();
            qrEncoder.TryEncode(qr, out qrCode);

            Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer renderer = new Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer(
                new Gma.QrCodeNet.Encoding.Windows.Render.FixedCodeSize(qrCodeWidth, Gma.QrCodeNet.Encoding.Windows.Render.QuietZoneModules.Two), new SolidBrush(Color.Black), new SolidBrush(Color.White));

            MemoryStream strem = new MemoryStream();

            if (point.HasValue)
            {
                renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, strem, point.Value);
            }
            else
            {
                renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, strem);
            }

            return strem;
        }
        #endregion 导出二维码 

        [HttpPost]
        public async Task<JsonResult> DelShop(long mallID, long id)
        {
            await DepositBusiness.DelShop(id);
            return Json(new { success = true });

        }


        //[CheckPermission(PermissionList.LeaseOrderList)]
        [HttpPost]
        public async Task<ActionResult> ShowOrderLog(long mallId, string orderNo)
        {
            var order = await DepositBusiness.GetOrderAsync(mallId, orderNo);
            var result = JsonConvert.SerializeObject(new { success = true, data = order.Logs }, new JsonSerializerSettings()
            {
                DateFormatString = "yyyy-MM-dd HH:mm:ss"
            });
            return Content(result, "application/json", System.Text.Encoding.UTF8);
        }


        public async Task<ActionResult> ExportOrderList(long mallId, int pageIndex, int pageSize, string jsFunc, DepositCouponOrderStatus? status, string cardNo, string mobile, string shopName, string couponID, string orderNo, DateTime? payTimeStart, DateTime? payTimeEnd)
        {
            #region 下载通过服务器端任务

            //var taskID = RunExportAccountFinalData(search);
            //return Json(new { taskID = taskID });

            #endregion

            #region 直接下载
            try
            {

                var tuple = await DepositBusiness.GetOrderListAsync(mallId, status, cardNo, mobile, shopName, couponID, orderNo,payTimeStart,payTimeEnd, pageIndex, pageSize);

                using (var stream = new ExportUtil().Export(GetExchangeRecordDataTable(tuple.Item1)))
                {
                    var fileName = string.Format("储值卡订单 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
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
        private static DataTable GetExchangeRecordDataTable(List<DepositCouponOrder> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("订单号", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("订单金额", typeof(string));
            dt.Columns.Add("券名称", typeof(string));
            dt.Columns.Add("支付时间", typeof(string));
            dt.Columns.Add("订单状态", typeof(string));

            if (list != null)
            {
                foreach (var item in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["订单号"] = item.OrderNo;
                    dr["手机号"] = item.Mobile;
                    dr["会员卡号"] = item.CardNo;
                    dr["订单金额"] = item.Amount;
                    dr["券名称"] = item.CouponName;
                    dr["支付时间"] = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["订单状态"] = item.OrderStatus.GetDesc();
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        #endregion

        #region 积分兑换记录（储值卡兑换积分）
        /// <summary>
        /// 商户二维码列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomDepositExchangeRecordList)]
        public async Task<ActionResult> ExchangeRecordList(long mallId)
        {
            ViewBag.MallID = mallId;
            return View();
        }
        [CheckPermission(PermissionList.CustomDepositExchangeRecordList)]
        public async Task<ActionResult> ExchangeRecordListView(long MallID, string OrderNo, long? UserID, DateTime? TimeStart, DateTime? TimeEnd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tuple = await DepositBusiness.GetExchangeListAsync(MallID, OrderNo, UserID, TimeStart, TimeEnd, null, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(tuple.Item1);
        }

        [CheckPermission(PermissionList.CustomDepositExchangeRecordList)]
        public async Task<ActionResult> ShowExchangeOrderLog(long mallId, string orderNo)
        {
            var order = await DepositBusiness.GetExchangeOrderLogAsync(mallId, orderNo);
            var result = JsonConvert.SerializeObject(new { success = true, data = order }, new JsonSerializerSettings()
            {
                DateFormatString = "yyyy-MM-dd HH:mm:ss"
            });
            return Content(result, "application/json", System.Text.Encoding.UTF8);
        }
        /// <summary>
        /// 补发积分
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ReissuePoints(long mallId, string orderNo)
        {
            if (string.IsNullOrWhiteSpace(orderNo))
                return Json(new { success = false, message = "当前订单状态异常" });
            try
            {
                var order = await DepositBusiness.GetExchangeOrderAsync(mallId, orderNo);
                if (order.OrderStatus != DepositExchangeOrderStatus.Fail)
                {
                    return Json(new { success = false, message = "当前订单状态异常" });
                }

                //TODO:1、加积分
                var modifyRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
                {
                    Bonus = order.Bonus,
                    BonusAction = ClientUser.Enum.BonusAction.Others,
                    Reason = "储值余额兑换积分",
                    BonusTime = DateTime.Now,
                    MallID = mallId,
                    UserID = order.UID,
                    RefID = $"{mallId}_{orderNo}_{order.Bonus}"
                });

                var log = new CommonOrderLog
                {
                    MallID = order.MallID,
                    CollectionName = "DepositExchangeOrder",
                    OrderNo = orderNo,
                    UpdatorID = Identity.CMSUser.ID,
                    Updator = Identity.CMSUser.Name,
                    UpdateTime = DateTime.Now
                };
                if (modifyRes.Code == 1)
                {
                    //加积分成功
                    log.Operation = $"管理员【{Identity.CMSUser.Name}】手动处理，补发{order.Bonus}积分成功";
                    await DepositBusiness.InsertExchangeOrderLog(log);

                    order.OrderStatus = DepositExchangeOrderStatus.Success;
                    await DepositBusiness.UpdateExchangeOrder(order.MallID, orderNo, order.OrderStatus);

                    return Json(new { success = true });
                }
                else
                {
                    log.Operation = $"管理员【{Identity.CMSUser.Name}】手动处理，补发{order.Bonus}积分失败-{modifyRes.Message}";
                    await DepositBusiness.InsertExchangeOrderLog(log);

                    order.OrderStatus = DepositExchangeOrderStatus.Fail;
                    await DepositBusiness.UpdateExchangeOrder(order.MallID, orderNo, order.OrderStatus);

                    return Json(new { success = false, message = "积分发放失败" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }

        }


        [CheckPermission(PermissionList.CustomDepositExchangeConfig)]
        public async Task<ActionResult> ExchangeConfig(long mallID = 10232)
        {//储值卡 金额兑换积分配置
            ViewBag.MallID = mallID;
            var config = await DepositBusiness.GetExchangeConfig(mallID);
            if (config != null)
            {
                ViewBag.ShopIDs = JsonConvert.SerializeObject(new List<string>{ config.ShopID.ToString() });
                var ShopObj = new Dictionary<string, string>()
                {
                   { "ShopID", config.ShopID.ToString() },
                   { "ShopName", config.ShopName }
                };
                ViewBag.ShopObjs = JsonConvert.SerializeObject(new List<Dictionary<string, string>>{ ShopObj });
                return View(config);
            }
            var cModel = new DepositExchangeConfig();
            return View(cModel);
        }

        /// <summary>
        /// 保存内容
        /// </summary>
        /// <param name="postData">提交数据</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomDepositExchangeConfig)]
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveExchangeConfig(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            try
            {
                var submited = JsonConvert.DeserializeObject<Mc.Custom.Entity.Deposit.DepositExchangeConfig>(postData);
                if (submited.ID > 0)
                {
                    var config = await DepositBusiness.GetExchangeConfig(submited.MallID);
                    config.ShopID = submited.ShopID;
                    config.ShopName = submited.ShopName;
                    //config.BonusExchange = submited.BonusExchange;
                    config.Bonus = submited.Bonus;
                    config.Amount = submited.Amount;
                    config.BonusExchangeDes = submited.BonusExchangeDes;
                    config.StartTime = submited.StartTime;
                    config.EndTime = submited.EndTime;
                    config.UpdateTime = DateTime.Now;
                    config.Updator = Identity.CMSUser.Name;
                    config.UpdatorID = Identity.CMSUser.ID;

                    await DepositBusiness.SaveExchangeConfig(config);
                }
                else
                {
                    submited.Creator = Identity.CMSUser.Name;
                    submited.CreatorID = Identity.CMSUser.ID;
                    submited.CreateTime = DateTime.Now;

                    await DepositBusiness.InsertExchangeConfig(submited);
                }

                return Json(new { success = true, aid = submited.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        

        #endregion 积分兑换记录（储值卡兑换积分）

    }
}