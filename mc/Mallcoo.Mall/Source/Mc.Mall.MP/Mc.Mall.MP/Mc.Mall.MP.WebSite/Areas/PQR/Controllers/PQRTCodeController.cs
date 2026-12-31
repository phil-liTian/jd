using Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param;
using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Controllers;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using Mc.Mall.ViewModel;
using Mc.Web.Util;
using MongoDB.Bson;
using MongoDB.Driver.Linq;
using MongoDB.Repository;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;

namespace Mc.Mall.MP.WebSite.Areas.PQR.Controllers
{
    /// <summary>
    /// 小票二维码
    /// </summary>
    public class PQRTCodeController : BaseController
    {
        #region 仓储
        private DeliveryPointRepositoryAsync deliveryPointRepo
        {
            get
            {
                return RepositoryContainer.Resolve<DeliveryPointRepositoryAsync>();
            }
        }

        /// <summary>
        /// 小票二维码
        /// </summary>
        private SmallTicketQrCodeRepository smallTicketQrCodeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SmallTicketQrCodeRepository>();
            }
        }

        /// <summary>
        /// 生成二维码
        /// </summary>
        private GenerateQRCodeRepository generateqrcodeReop
        {
            get
            {
                return RepositoryContainer.Resolve<GenerateQRCodeRepository>();
            }
        }

        /// <summary>
        /// 小票二维码详细
        /// </summary>
        private SmallTicketQrCodeInfoRepository smallTicketQrCodeInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SmallTicketQrCodeInfoRepository>();
            }
        }

        /// <summary>
        /// 导出数据
        /// </summary>
        private ExportExcelRepo exportExcelRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ExportExcelRepo>();
            }
        }

        /// <summary>
        /// 商家
        /// </summary>
        private ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }

        /// <summary>
        /// 生成PDF任务表仓储
        /// </summary>
        private GeneratePDFRepositoryAsync generatePDFRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GeneratePDFRepositoryAsync>();
            }
        }


        /// <summary>
        /// 文件存储根目录
        /// </summary>
        private string path = "upload";

        #endregion

        #region 列表

        #region 列表
        [CheckPermission(PermissionList.cv_QRCodeList)]
        public ActionResult List(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }
        #endregion

        #region 列表
        /// <summary>
        /// 列表详细
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="ticketName">场景名称</param>
        /// <param name="pointName">投放名称</param>
        /// <param name="jsFunc">方法</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_QRCodeList)]
        public async Task<ActionResult> ListView(long mid, string ticketName, string pointName, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            //首先通过投放名称查询小票二维码ID GetSTQCIDListByName
            SmallTicketQrCode searchModel = new SmallTicketQrCode();
            searchModel.MallID = mid;
            searchModel.Name = ticketName;
            var pointIDList = new List<long>();
            if (!string.IsNullOrEmpty(pointName))
            {
                pointIDList = await deliveryPointRepo.GetSTQCIDListByName(mallid: mid, name: pointName);
                if (pointIDList.Count <= 0)
                {
                    ViewBag.List = new List<SmallTicketQrCode>();
                    ViewBag.PointList = new List<DeliveryPoint>();
                    ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, 0, jsFunc + "({0})");
                    return View();
                }
            }
            int skip = (pageIndex - 1) * pageSize;
            var returnTuple = await smallTicketQrCodeRepo.GetList(stqCode: searchModel, idList: pointIDList, skip: skip, limit: pageSize);
            if (returnTuple.Item1.Count > 0)
            {
                var ticketIdList = returnTuple.Item1.Select(o => o.ID).ToList();
                ViewBag.PointList = await deliveryPointRepo.GetByTicketIDList(idlist: ticketIdList);
                Dictionary<long, bool> IsDownLoad = new Dictionary<long, bool>();
                //List<SmallTicketQrCodeInfo> ticketInfoList = new List<SmallTicketQrCodeInfo>();
                foreach (var smid in ticketIdList)
                {
                    var turpInfo = await smallTicketQrCodeInfoRepo.GetByTicketIDIsDown(ticketID: smid);
                    IsDownLoad.Add(turpInfo.Item1, turpInfo.Item2);
                }
                ViewBag.IsDLInfo = IsDownLoad;

            }
            var ticketList = returnTuple.Item1;
            ViewBag.List = ticketList;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (Int32)returnTuple.Item2, jsFunc + "({0})");

            //return PartialView("~/Areas/PQR/Views/PQRCode/PQRSceneListView.cshtml", result.Result);
            return View("~/Areas/PQR/Views/PQRTCode/ListView.cshtml");
        }

        #endregion

        #region 导出投放点信息
        /// <summary>
        /// 导出投放点信息
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="ticketID"></param>
        /// <returns></returns>
        public async Task<JsonResult> DeliveryPointExport(long mid, int ticketID)
        {
            if (Identity.CMSUser != null && Identity.CMSUser.ID > 0 && mid > 0)
            {
                var minute = WebConfig.Search_Minute;
                if (IsInt(minute))
                {
                    var _minute = Convert.ToInt32(minute);
                    var conditions = new BsonDocument();
                    #region 拼接条件
                    conditions.Add(nameof(DeliveryPoint.MallID), mid);
                    conditions.Add("STQCID", ticketID);
                    #endregion

                    #region 查询条件是否在限定时间内再次查询
                    bool flag = await exportExcelRepo.SearchByTimeSlot(Identity.CMSUser.ID, conditions.ToJson(), _minute, Enum.ExportExcelType.DeliveryPointList);
                    if (flag)
                    {
                        return Json(new { success = true, mess = _minute + "分钟内已下载过" });
                    }
                    else
                    {
                        ExportExcel entity = new ExportExcel();
                        entity.FilterExp = conditions.ToJson();
                        entity.MallID = mid;
                        entity.UID = Identity.CMSUser.ID;
                        entity.ExportExcelType = Enum.ExportExcelType.DeliveryPointList;
                        entity.ExportExcelStatus = Enum.ExportExcelStatus.Queue;
                        //插入数据
                        await exportExcelRepo.InsertAsync(entity);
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

        #region 删除 已清理
        ///// <summary>
        ///// 删除数据
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //[CheckPermission(PermissionList.cv_QRCodeDel)]
        //public async Task<JsonResult> DelTicket(long id)
        //{
        //    //首先查询
        //    var entity = await ticketCodeSer.GetByID(id: id);
        //    if (entity.JumpType == JumpType.GetCouponPage)
        //    {
        //        // var putList = CouponPutIn(model: entity, addCount: _storeCount);
        //        //var result = await cardRuleSer.ResettingPutInStock(id: entity.PutInCouponManageID, mallID: entity.MallID, userID: Identity.CMSUser.ID, userName: Identity.CMSUser.Name);
        //        var result = await cardRuleSer.ResettingPutInStockNew(entity.MallID, entity.ID, entity.Name, new List<long>() { entity.PutInCouponManageID }, Identity.CMSUser.ID, Identity.CMSUser.Name);
        //        if (result.Code == Code.Success)
        //        {
        //            bool isFlag = await ticketCodeSer.DelTicket(id, isDel: false);
        //            return Json(new { success = isFlag });
        //        }
        //        else
        //        {
        //            return Json(new { success = false, mess = "重置券库存失败！" });
        //        }
        //    }
        //    else
        //    {
        //        bool isFlag = await ticketCodeSer.DelTicket(id, isDel: false);
        //        return Json(new { success = isFlag });
        //    }
        //}
        #endregion

        #endregion

        #region 编辑
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_QRCodeEdit)]
        public ActionResult TicketEdit(long mallid)
        {
            ViewBag.mallID = mallid;

            try
            {
                //出参小程序名称Name，小程序AppID，小程序版本号Version
                Mallcoo.LiteApp.Service.ContractModel.APIResponse<List<Mallcoo.LiteApp.Service.ContractModel.DTO.WxMiniAppModel>> weAppResult = Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.AcquireWxMiniAppList(new Mallcoo.LiteApp.Service.ContractModel.DTO.GetWxMiniAppRequest
                {
                    MallID = mallid,
                    IsPublish = true,
                });
                if (weAppResult.Code == Mallcoo.LiteApp.Code.ApiReponseCode.Success)
                {
                    Mallcoo.LiteApp.Service.ContractModel.DTO.WxMiniAppModel thirdWeApp = new Mallcoo.LiteApp.Service.ContractModel.DTO.WxMiniAppModel();
                    thirdWeApp.AppID = "-100";
                    thirdWeApp.Name = "第三方小程序";
                    weAppResult.Data.Insert(weAppResult.Data.Count, thirdWeApp);

                    ViewData["weAppData"] = weAppResult.Data;
                }
            }
            catch { }

            return View();
        }
        #endregion

        #region 获取接口数据

        /// <summary>
        /// 获取接口数据
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="type">1:抽奖;4:活动;5:优惠;</param>
        /// <param name="keyword">关键字查询</param>
        /// <param name="pageIndex">当前页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<ActionResult> GetInterfaceData(long mid, int id, int type, string keyword, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            long count = 0;//总记录数
            List<InterfaceDataModel> list = new List<InterfaceDataModel>();
            switch (type)
            {
                case 1://1:抽奖
                    //WebConfig.loadUrl = WebConfig.SiteDomain_SPLuckDraw;
                    pageSize = int.MaxValue;
                    //list = new List<InterfaceDataModel>();// Util.ReadApiClient.GetInstance.GetLotteryList(mid);
                    var tupleItem =await GetLotteryList(mid,id,type);
                    list = tupleItem.Item1;
                    count = tupleItem.Item2;
                    break;
                case 4://活动

                    break;
                case 5://优惠

                    break;
            }
            ViewBag.List = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (Int32)count, jsFunc + "({0})");
            return View("~/Areas/PQR/Views/PQRTCode/GetInterfaceData.cshtml");
        }

        #endregion

        #region 调用客户端
        /// <summary>
        /// 调用抽Service客户端
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="name"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private async Task<Tuple<List<InterfaceDataModel>, long>> GetLotteryList(long mallId,long id,int type)
        {
            List<InterfaceDataModel> lotteryList = new List<InterfaceDataModel>();
            long lotteryCount = 0;
            var param = new LotteryParam
            {
                mallID = mallId,
                TypeIDsList = new List<TypeIDs>() { new TypeIDs { BIIDList=new List<long> { id},lotteryType=type } }
            };

            var result = await Mallcoo.Fun.Service.Client.APIClient.GetInstance.GetLotteryInfoByIDList(param: param);
            if (result.Code == 1 && result.Data != null && result.Data.Count > 0)
            {
                lotteryCount = result.Data.Count;
                foreach (var item in result.Data)
                {
                    lotteryList.Add(new InterfaceDataModel()
                    {
                        ID = item.LotteryID,
                        Name = item.LotteryName,
                        TypeName = item.LotteryTypeName,
                        Status=1,
                        TypeID=item.LotteryType,
                        Url=item.Url,
                        TicketTime = item.LotteryStartTime.ToString("yyyy-MM-dd HH:mm:ss") + "|" + item.LotteryEndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        DisplayTime = ""
                    });
                }
            }

            return new Tuple<List<InterfaceDataModel>, long>(lotteryList, lotteryCount);

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private string GetTypeName(int type)
        {
            var str = string.Empty;
            switch (type)
            {
                case 4://大转盘
                    str = "大转盘";
                    break;
                case 5://刮刮乐
                    str = "刮刮乐";
                    break;
                case 6://老虎机
                    str = "老虎机";
                    break;
                case 9://摇一摇
                    str = "摇一摇";
                    break;
            }
            return str;
        }

        #endregion


        #region 新增数据
        /// <summary>
        /// 保存数据(新增)
        /// </summary>
        /// <param name="strform"></param>
        /// <param name="pointform"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_QRCodeEdit)]
        public async Task<JsonResult> DataChange(string strform, string pointform)
        {
            string mess = string.Empty;
            SmallTicketQrCode entity = JsonConvert.DeserializeObject<SmallTicketQrCode>(strform);

            List<DeliveryPoint> deliveryList = JsonConvert.DeserializeObject<List<DeliveryPoint>>(pointform);
            if (entity.DPType == Enum.PQRTPutInType.Shop)
            {
                #region 商家判断id有效
                //判断有效性
                List<string> _shopIDList = deliveryList.Select(o => o.ThirdPartyID).ToList();
                HashSet<string> hs = new HashSet<string>(_shopIDList);
                if (_shopIDList.Count == hs.Count)//判断是否有重复数据
                {
                    List<long> _idlist = new List<long>();
                    _idlist = _shopIDList.ConvertAll(s => long.Parse(s));
                    var shopIDList = await shopRepo.GetByIDList(IDList: _idlist, mid: entity.MallID);//判断有效性
                    if (shopIDList.Count == _shopIDList.Count)//存在无效数据
                    {
                        var _shopList = await shopRepo.GetByIDList(IDList: _idlist, mid: entity.MallID);//判断有效性
                        if (_shopList.Count != _idlist.Count)
                        {
                            return Json(new { IsSuccess = false, mess = "存在没有的ID或已失效的ID(在当前商场下)" });
                        }
                        //return Json(new { IsSuccess = false, mess = "存在没有的ID或已失效的ID(在当前商场下)", d = towList });
                    }
                    else
                    {
                        return Json(new { IsSuccess = false, mess = "存在无效ID的项" });
                    }
                }
                else
                {
                    return Json(new { IsSuccess = false, mess = "存在相同ID的项" });
                }
                #endregion
            }
            else
            {
                List<string> nameList = deliveryList.Select(o => o.ThirdPartyName).ToList();
                HashSet<string> hs = new HashSet<string>(nameList);
                if (nameList.Count != hs.Count)
                {
                    return Json(new { IsSuccess = false, mess = "投放点存在相同投放名称的项" });
                }
            }

            var storeCountList = deliveryList.Select(o => o.StoreCount).ToList();
            var _storeCount = 0;
            foreach (var item in storeCountList)
            {
                _storeCount += item;
            }
            entity.StoreCount = _storeCount;
            //entity.StoreOveryCount = _storeCount;
            //新增二维码
            try
            {
                try
                {
                    //await smallTicketQrCodeRepo.Insert_SmallTicketQrCode(entity: entity, id: Identity.CMSUser.ID, name: Identity.CMSUser.Name);
                    await smallTicketQrCodeRepo.InsertAsync(entity: entity);
                }
                catch(Exception ex)
                {
                    return Json(new { IsSuccess = false, mess = "1"+ex.Message + ex.StackTrace });
                }
                if (entity.JumpType == JumpType.GetCouponPage)
                {//如果是券则需要投放库存
                    #region 如果是券则需投放库存                
                    //投放
                    var putList = CouponPutIn(model: entity, addCount: _storeCount);
                    //var returnResult = await cardSer.InitPutIn(putList);
                    var putinResult = await InitPutInNew(entity.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name, putList);

                    await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutListByIDsAsync(new Coupon.API.ContractModel.DTO.V1.PutIn.GetPutListByIDsParam() { });

                    //如果投放成功则更新投放ID
                    bool isTrue = false;
                    if (putinResult.Code != APIClientCode.Success || !string.IsNullOrEmpty(putinResult.Data.FailKey))
                    {
                        isTrue = true;
                        mess = putinResult.Message.ToString();
                        await smallTicketQrCodeRepo.DelTicket(entity.ID);
                    }
                    else
                    {
                        //修改投放ID
                        foreach (var item in putinResult.Data.ItemResult)
                        {
                            await smallTicketQrCodeRepo.ModifyPutID(entity.ID, item.Value.PutInID);
                        }
                    }
                    if (!isTrue)
                    {
                        var pointList = ReturnPointList(list: deliveryList, smallID: entity.ID);
                        await deliveryPointRepo.InsertBatchAsync(pointList);
                    }
                    else
                    {
                        return Json(new { IsSuccess = false, mess = mess });
                    }
                    #endregion
                }
                else
                {
                    var pointList = ReturnPointList(list: deliveryList, smallID: entity.ID);
                    await deliveryPointRepo.InsertBatchAsync(pointList);
                }
            }
            catch(Exception ex)
            {
                return Json(new { IsSuccess = false,mess=ex.Message+ex.StackTrace});
            }
            return Json(new { IsSuccess = true });
        }
        #endregion

        #region 投放券

        /// <summary>
        /// 初始投放
        /// </summary>
        /// <param name="couponModel"></param>
        /// <param name="putID"></param>
        /// <param name="addCount"></param>
        /// <returns></returns>
        private List<CardVoucher.ContractModel.PutInCoupon> CouponPutIn(SmallTicketQrCode model, long putID = 0, int addCount = 0)
        {
            List<CardVoucher.ContractModel.PutInCoupon> putList = new List<CardVoucher.ContractModel.PutInCoupon>();
            long cardRuleID = 0;
            long.TryParse(model.ThirdPartyID, out cardRuleID);
            CardVoucher.ContractModel.PutInCoupon initCoupon = new CardVoucher.ContractModel.PutInCoupon();
            initCoupon.CardVoucherRuleID = cardRuleID;
            initCoupon.EDMaxGet = 0;
            initCoupon.EPMaxGet = model.EPCount;
            initCoupon.IsEDMaxGetInfinite = true;
            initCoupon.IsEPMaxGetInfinite = !(model.EPCount > 0);
            initCoupon.MallID = model.MallID;
            initCoupon.PutInChannelID = 8;
            initCoupon.ID = putID;
            initCoupon.StoreCount = addCount;
            initCoupon.ThirdPartyID = model.ID;
            initCoupon.ThirdPartyName = model.Name;
            initCoupon.Type = (CardVoucher.Enum.CardVoucherType)(model.CardType);
            initCoupon.UpdateID = Identity.CMSUser.ID;
            initCoupon.UpdateName = Identity.CMSUser.Name;
            putList.Add(initCoupon);

            return putList;
        }

        /// <summary>
        /// 初始化投放【对接最新Coupon.API】
        /// </summary>
        /// <returns></returns>
        private async Task<APIResponse<PutInCouponBatchModel>> InitPutInNew(long mallID, long userID, string userName, List<CardVoucher.ContractModel.PutInCoupon> picList)
        {
            var result = new APIResponse<PutInCouponBatchModel>();

            #region 参数验证

            if (picList.Count <= 0 || mallID <= 0)
            {
                result.Code = APIClientCode.ParamError;
                result.Message = result.Code.Description();
                return result;
            }
            #endregion 

            var opeParamList = new List<PutInCouponEntity>();

            foreach (var putInCoupon in picList)
            {
                PutInCouponEntity opeParam = new PutInCouponEntity();

                opeParam.CardVoucherRuleID = putInCoupon.CardVoucherRuleID;
                opeParam.EPMaxGet = putInCoupon.EPMaxGet;
                opeParam.EDMaxGet = putInCoupon.EPMaxGet;
                opeParam.ID = putInCoupon.ID;
                opeParam.IsEDMaxGetInfinite = putInCoupon.IsEDMaxGetInfinite;
                opeParam.IsEPMaxGetInfinite = putInCoupon.IsEPMaxGetInfinite;
                opeParam.PutInChannelID = putInCoupon.PutInChannelID;
                opeParam.StoreCount = (int)putInCoupon.StoreCount;
                opeParam.ThirdPartyID = putInCoupon.ThirdPartyID;
                opeParam.ThirdPartyName = putInCoupon.ThirdPartyName;
                opeParam.ThirdPartyItemID = putInCoupon.ThirdPartyItemID;
                opeParamList.Add(opeParam);
            }

            PutInCouponsParam putInCouponsParam = new PutInCouponsParam()
            {
                MallID = mallID,
                UserID = userID,
                UserName = userName,
                AddPutInCoupon = opeParamList
            };

            ///调用批量投发接口
            return await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(putInCouponsParam);

        }

        #endregion

        #region 修改投放点中的二维码ID
        /// <summary>
        /// 修改投放点中的二维码ID
        /// </summary>
        /// <param name="list"></param>
        /// <param name="smallID"></param>
        /// <returns></returns>
        private List<DeliveryPoint> ReturnPointList(List<DeliveryPoint> list, long smallID)
        {
            var returnList = new List<DeliveryPoint>();
            foreach (var item in list)
            {
                item.SmallTicketQrCodeID = smallID;
                returnList.Add(item);
            }
            return returnList;
        }

        #endregion

        #region 导入数据
        /// <summary>
        /// 导入数据
        /// </summary>
        /// <param name="mallID">商场</param>
        /// <param name="dpType">投放类型</param>
        /// <returns></returns>
        public async Task<JsonResult> ExcelImport(long mallID, int dpType)
        {
            //判断是否登录
            if (Identity.CMSUser == null)
            {
                return Json(new { Code =602, Message = "您尚未登录，请先登录后再进行操作" });
            }
            var file = Request.Files["FileData"];
            path += "/TicketQrCode";
            string localPath = AppDomain.CurrentDomain.BaseDirectory + path;
            if (Directory.Exists(localPath) == false)
            {
                Directory.CreateDirectory(localPath);
            }
            //生成文件名称
            string fileName = Guid.NewGuid().ToString("N");
            //文件后缀
            string type = file.FileName.Substring(file.FileName.LastIndexOf(".") + 1);
            //文件存储路径
            string fileSrc = localPath + "/" + fileName + "." + type;
            //保存文件
            file.SaveAs(fileSrc);
            //读取文件并转换成DataTable
            //var dt = Mc.CardVoucher.Entity.Util.ExcelToDataTable(Server.MapPath("~/" + path + "/" + fileName + "." + type), isFirstRowColumn: true);

            var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(Server.MapPath("~/" + path + "/" + fileName + "." + type), isFirstRowColumn: true);

            if (dt == null)
            {
                return Json(new { e = false, m = "文件为空" });
            }
            var CodeList = new List<DeliveryModel>();
            try
            {
                CodeList = ModelConvertHelper<DeliveryModel>.ConvertToModel(dt);
            }
            catch (Exception ex)
            {
                System.IO.File.Delete(fileSrc);//删除上传的文件
                return Json(new { e = false, m = "存在没有的ID或已失效的ID(在当前商场下)" });
            }

            if (CodeList.Find(x => x.DeliveryName == null) != null)
            {
                System.IO.File.Delete(fileSrc);//删除上传的文件
                return Json(new { e = false, m = "投放名称不能为空" });
            }

            if (CodeList.Find(x => x.DeliveryName.Contains("/") || x.DeliveryName.Contains("\\")) != null)
            {
                System.IO.File.Delete(fileSrc);//删除上传的文件
                return Json(new { e = false, m = "投放名称不能包含斜杠与反斜杠" });
            }

            if (CodeList.Find(x => x.DeliveryCount == null) != null)
            {
                System.IO.File.Delete(fileSrc);//删除上传的文件
                return Json(new { e = false, m = "投放数量不能为空" });
            }

            List<int> _intlist = new List<int>();
            try
            {
                _intlist = CodeList.ConvertAll(s => Int32.Parse(s.DeliveryCount));
            }
            catch
            {
                System.IO.File.Delete(fileSrc);//删除上传的文件
                return Json(new { e = false, m = "投放数量存在非数字" });
            }


            //原始数据数量
            int OriginalCount = CodeList.Count;
            //记录重复数据的数量
            int DRQCount = CodeList.Count;
            if (dpType == 1)
            {
                if (CodeList.Find(x => x.ShopID == null) != null)
                {
                    System.IO.File.Delete(fileSrc);//删除上传的文件
                    return Json(new { e = false, m = "商户ID不能为空" });
                }

                CodeList = CodeList.Where((x, i) => CodeList.FindIndex(z => z.ShopID == x.ShopID) == i).ToList();
                DRQCount = DRQCount - CodeList.Count;

                if (DRQCount == 0)
                {
                    //判断ID是否存在
                    List<long> _idlist = new List<long>();
                    try
                    {
                        _idlist = CodeList.ConvertAll(s => long.Parse(s.ShopID));
                    }
                    catch
                    {
                        System.IO.File.Delete(fileSrc);//删除上传的文件
                        return Json(new { e = false, m = "存在无效商户ID的项" });
                    }
                    if (_idlist.Count == CodeList.Count)
                    {
                        var _shopList = await shopRepo.GetByIDList(IDList: _idlist, mid: mallID);//判断有效性
                        if (_shopList.Count != _idlist.Count)
                        {
                            System.IO.File.Delete(fileSrc);//删除上传的文件
                            return Json(new { e = false, m = "存在非正常商户ID数据" });
                        }
                    }
                    else
                    {
                        System.IO.File.Delete(fileSrc);//删除上传的文件
                        return Json(new { e = false, m = "存在无效商户ID的项" });
                    }
                }
                else
                {
                    System.IO.File.Delete(fileSrc);//删除上传的文件
                    return Json(new { e = false, m = "商户ID重复" });
                }
            }
            else
            {
                //去重
                CodeList = CodeList.Where((x, i) => CodeList.FindIndex(z => z.DeliveryName == x.DeliveryName) == i).ToList();
                //取得重复数据的数量
                DRQCount = DRQCount - CodeList.Count;
                if (DRQCount != 0)
                {
                    System.IO.File.Delete(fileSrc);//删除上传的文件
                    return Json(new { e = false, m = "投放名称重复" });
                }
            }
            System.IO.File.Delete(fileSrc);//删除上传的文件
            return Json(new { e = true, d = CodeList });

        }
        #endregion

        #region 编辑相关
        /// <summary>
        /// 根据id查询(修改)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_QRCodeEdit)]
        public async Task<ActionResult> TicketModify(long id)
        {
            var ticketModel = await smallTicketQrCodeRepo.GetAsync(id: id);
            ViewBag.DeliveryPointList = await deliveryPointRepo.GetListByStqcID(stqcID: id);
            if (ticketModel != null && ticketModel.JumpType == JumpType.GetCouponPage)
            {
                //获取领券数据
                #region 获取券投放信息
                var putIDList = new List<long>();
                putIDList.Add(ticketModel.PutInCouponManageID);

                GetPutListByIDsParam getPutListByIDsParam = new GetPutListByIDsParam()
                {
                    MallID = ticketModel.MallID,
                    PICMIDList = putIDList
                };

                var PutInCouponManageList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutListByIDsAsync(getPutListByIDsParam);

                List<PutInCouponManageModel> putlist = new List<PutInCouponManageModel>();
                PutInCouponManageList.Data.ForEach(p => {
                    PutInCouponManageModel putInManage = new PutInCouponManageModel()
                    {
                        StoreCount = p.StoreCount,
                        StoreOverGount = p.StoreOverGount,
                        EPMaxGet = p.EPMaxGet,
                        CardVoucherRuleID = p.CardVoucherRuleID
                    };
                    putlist.Add(putInManage);
                });
                #endregion

                //var putlist = await putinSer.GetList(putIDList);
                ViewBag.PutList = putlist;
                //获取卡券模板信息用于显示（只投放一次）
                if (putlist != null && putlist.Count > 0)
                {
                    var putEn = putlist.FirstOrDefault();

                    #region 获取券模板信息

                    GetCouponRuleListParam getCouponRuleListParam = new GetCouponRuleListParam()
                    {
                        GetCouponRuleInList = new List<GetCouponRuleList_In>() {
                            new GetCouponRuleList_In(){
                                CVRID=putEn.CardVoucherRuleID,
                                PutInID=ticketModel.PutInCouponManageID
                            }
                        }
                    };

                    var responseResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(getCouponRuleListParam);

                    CardVoucherRuleModel cardRuleEn = new CardVoucherRuleModel();
                    if (responseResult.Code == APIClientCode.Success && responseResult.Data != null && responseResult.Data.GetCouponRuleOutList != null && responseResult.Data.GetCouponRuleOutList.Count > 0)
                    {
                        cardRuleEn.Verification = (Mc.CardVoucher.Enum.VerificationType)responseResult.Data.GetCouponRuleOutList.FirstOrDefault().Verification;
                        cardRuleEn.Type = (Mc.CardVoucher.Enum.CardVoucherType)responseResult.Data.GetCouponRuleOutList.FirstOrDefault().Type;
                        cardRuleEn.RuleNo = responseResult.Data.GetCouponRuleOutList.FirstOrDefault().RuleNo;
                        cardRuleEn.Name = responseResult.Data.GetCouponRuleOutList.FirstOrDefault().Name;
                    }

                    #endregion

                    ViewBag.CardRuleEN = cardRuleEn;
                    //ViewBag.CardRuleEN = await cardRuleSer.GetByID(id: putEn.CardVoucherRuleID);
                }
            }
            if (ticketModel != null && ticketModel.JumpType == JumpType.Lottery)
            {
                //WebConfig.loadUrl = WebConfig.SiteDomain_SPLuckDraw;
                //var lotterylist = ReadApiClient.GetInstance.GetLotteryList(ticketModel.MallID);
                //ViewBag.LotteryM = lotterylist.Find(x => x.ID == Convert.ToInt64(ticketModel.ThirdPartyID));

                var tupleItem =await GetLotteryList(ticketModel.MallID, int.Parse(ticketModel.ThirdPartyID),ticketModel.ThirdPartyTypeID);
                if(tupleItem.Item1!=null && tupleItem.Item1.Count>0)
                {
                    ViewBag.LotteryM = tupleItem.Item1.Find(x => x.ID == Convert.ToInt64(ticketModel.ThirdPartyID));
                }

            }
            try
            {
                //出参小程序名称Name，小程序AppID，小程序版本号Version
                Mallcoo.LiteApp.Service.ContractModel.APIResponse<List<Mallcoo.LiteApp.Service.ContractModel.DTO.WxMiniAppModel>> weAppResult = Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.AcquireWxMiniAppList(new Mallcoo.LiteApp.Service.ContractModel.DTO.GetWxMiniAppRequest
                {
                    MallID = ticketModel.MallID,
                    IsPublish = true,
                });
                if (weAppResult.Code == Mallcoo.LiteApp.Code.ApiReponseCode.Success)
                {
                    Mallcoo.LiteApp.Service.ContractModel.DTO.WxMiniAppModel thirdWeApp = new Mallcoo.LiteApp.Service.ContractModel.DTO.WxMiniAppModel();
                    thirdWeApp.AppID = "-100";
                    thirdWeApp.Name = "第三方小程序";
                    weAppResult.Data.Insert(weAppResult.Data.Count, thirdWeApp);

                    ViewData["weAppData"] = weAppResult.Data;
                }
            }
            catch { }

            ViewBag.SmallTicketModel = ticketModel;

            if(ticketModel!=null && ticketModel.MessageType==0)
            {
                return View("~/Areas/PQR/Views/PQRTCode/TicketModifyOld.cshtml");
            }

            return View();
        }

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="strform"></param>
        /// <returns></returns>
        public async Task<JsonResult> TicketModifyPost(string strform)
        {
            SmallTicketQrCode entity = JsonConvert.DeserializeObject<SmallTicketQrCode>(strform);
            var sucess = await smallTicketQrCodeRepo.Modify_SmallTickQrCode(entity: entity, uid: Identity.CMSUser.ID, uName: Identity.CMSUser.Name);
            return Json(new { IsSuccess = sucess });
        }

        #endregion

        #region 设置模板

        #region 新增模板
        /// <summary>
        /// 新增模版
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallid"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_QRCodeEdit)]
        public ActionResult SetTempContent(long id, long mallid)
        {
            ViewBag.SmallTicketQRCID = id;
            ViewBag.MallID = mallid;
            return View();
        }
        #endregion

        #region 重设模板
        /// <summary>
        /// 重设模版
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallid"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_QRCodeEdit)]
        public async Task<ActionResult> ModifyTempContent(long id, long mallid)
        {
            ViewBag.TicketEntity = await smallTicketQrCodeRepo.GetByID(id: id);
            return View();
        }
        #endregion

        #region 设置模板
        /// <summary>
        /// 保存模板设置
        /// </summary>
        /// <param name="id"></param>
        /// <param name="strform"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_QRCodeEdit)]
        public async Task<JsonResult> PostSetTemp(long id, string strform)
        {
            TemplateContent entity = JsonConvert.DeserializeObject<TemplateContent>(strform);
            if (!string.IsNullOrEmpty(entity.DescList))
            {
                entity.DescList = entity.DescList.Replace("\n", "");
            }
            bool success = await smallTicketQrCodeRepo.ModifyTempContent(id: id, tempEntity: entity);

            return Json(new { success = success });
        }
        #endregion


        #endregion

        #region 下载二维码

        #region 下载二维码View
        /// <summary>
        /// 下载
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ticketID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_QRCodeEdit)]
        public async Task<ActionResult> DownLoadView(long ticketID)
        {
            var entity = await smallTicketQrCodeRepo.GetByID(id: ticketID);
            ViewBag.TicketEntity = entity;


            if (entity.TemplateContent == null || string.IsNullOrEmpty(entity.TemplateContent.PageSelected) || string.IsNullOrEmpty(entity.TemplateContent.TempSelected))
            {
                return Redirect("/Home/Error?msg=请选择模板");
            }

            //查询是否可以下载数据了 
            ViewBag.TicketInfoList = await smallTicketQrCodeInfoRepo.GetByTicketID_IsDL(ticketID: ticketID);


            return View();
        }

        /// <summary>
        /// 下载列表
        /// </summary>
        /// <param name="ticketID"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_QRCodeEdit)]
        public async Task<ActionResult> DownLoadListView(long ticketID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var entity = await smallTicketQrCodeRepo.GetByID(id: ticketID);
            ViewBag.TicketEntity = entity;
            //Mc.Web.Util.QRCode
            int skip = (pageIndex - 1) * pageSize;
            var trupItem = await deliveryPointRepo.GetList(stqcID: ticketID, skip: skip, limit: pageSize);
            ViewBag.PaperList = trupItem.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)trupItem.Item2, jsFunc + "({0})");

            if (trupItem.Item1 != null && trupItem.Item1.Count > 0)
            {
                List<long> idList = new List<long>();
                idList = trupItem.Item1.Select(o => o.ID).ToList();
                if (idList.Count > 0)
                {
                    Dictionary<long, long> allInfo = new Dictionary<long, long>();//已生成
                    Dictionary<long, long> isDLInfo = new Dictionary<long, long>();//已下载

                    foreach (var cid in idList)
                    {
                        var turpInfo = await smallTicketQrCodeInfoRepo.GetByDPIDAIsGeneTrue(dpID: cid);
                        allInfo.Add(cid, turpInfo.Item1);
                        isDLInfo.Add(cid, turpInfo.Item2);
                    }

                    ViewBag.AllInfo = allInfo;
                    ViewBag.IsDLInfo = isDLInfo;
                }
            }

            ViewBag.CreateQrCodeList = await generateqrcodeReop.GetByTicketID(ticketID: ticketID);


            return View("~/Areas/PQR/Views/PQRTCode/DownLoadListView.cshtml");
        }
        #endregion

        #region 生成二维码
        /// <summary>
        /// 生成二维码
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="ticketID">小票ID</param>
        /// <param name="downLoadCount">下载数量(零或null:全部；)</param>
        /// <param name="pointID">投放点ID</param>
        /// <param name="isDLAll">false:下载未下载的；True:下载全部</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_QRCodeEdit)]
        public async Task<JsonResult> GeneratePQRCode(long ticketID, long pointID, long putID, DateTime endTime)
        {
            bool isExists = await generateqrcodeReop.SearchByTimeSlot(ticketCodeID: ticketID, deliverPointID: pointID);
            if (isExists)
            {
                return Json(new { success = false, mess = "已经在生成过程中,请耐心等待..." });
            }
            else
            {
                GenerateQRCode entity = new GenerateQRCode();
                entity.SmallTicketQrCodeID = ticketID;
                entity.DeliveryPointID = pointID;
                entity.EndTime = endTime;
                entity.PutInCouponManageID = putID;
                entity.ErrCount = 0;
                entity.IsBackGroudOpe = false;
                await generateqrcodeReop.InsertAsync(entity: entity);
                return Json(new { success = true, mess = "已启动生成,请耐心等待..." });
            }
        }
        #endregion

        #region 继续生成二维码
        /// <summary>
        /// 继续生成二维码
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="ticketID">小票ID</param>
        /// <param name="downLoadCount">下载数量(零或null:全部；)</param>
        /// <param name="pointID">投放点ID</param>
        /// <param name="isDLAll">false:下载未下载的；True:下载全部</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_QRCodeEdit)]
        public async Task<JsonResult> ContinueGenerate(long ticketID, long pointID)
        {
            bool isExists = await generateqrcodeReop.SearchByTimeSlot(ticketCodeID: ticketID, deliverPointID: pointID);
            if (isExists)
            {
                bool isComplate = await generateqrcodeReop.ContinueGenerate(ticketCodeID: ticketID, deliverPointID: pointID);
                return Json(new { success = isComplate, mess = "已经重启生成中,请耐心等待..." });
            }
            else
            {
                return Json(new { success = false, mess = "请先生成二维码..." });
            }
        }
        #endregion

        #endregion


        #region 插入生成PDF任务
        /// <summary>
        /// 生成PDF
        /// </summary>
        /// <param name="mid">商场</param>
        /// <param name="ticketID">二维码ID</param>
        /// <param name="dpointID">投放点ID</param>
        /// <param name="dltype">下载类型</param>
        /// <param name="pageStartIndex">开始</param>
        /// <param name="pageEndIndex">结束</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_QRCodeEdit)]
        public async Task<JsonResult> GeneratePDF(long mid, long ticketID, long? dpointID, PQRTDownloadType dltype, int pageStartIndex = 0, int pageEndIndex = 0)
        {
            GeneratePDF entity = new GeneratePDF();
            entity.UID = Identity.CMSUser.ID;
            entity.MallID = mid;
            entity.Type = dltype;
            entity.SmallTicketQrCodeID = ticketID;
            entity.DeliveryPointID = dpointID.HasValue ? dpointID.Value : 0;
            entity.StartIndex = pageStartIndex;
            entity.EndIndex = pageEndIndex == 0 ? int.MaxValue : pageEndIndex;
            entity.Status = ExportExcelStatus.Queue;
            await generatePDFRepo.InsertAsync(entity: entity);

            return Json(new { success = true });
        }
        #endregion

        #region PDF文件下载
        /// <summary>
        /// PDF文件下载
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public ActionResult PDFList(long mallID)
        {
            ViewBag.Title = "PDF下载";
            ViewBag.MallID = mallID;
            return View();
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="isSuccess"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> PDFListView(long mid, DateTime? startTime, DateTime? endTime, ExportExcelStatus status, string jsFunc, bool? isSuccess = null, int pageIndex = 1, int pageSize = 10)
        {
            int skip = (pageIndex - 1) * pageSize;
            var turpItem = await generatePDFRepo.GetTupleList(mid: mid, uid: Identity.CMSUser.ID, status: status, startTime: startTime, endTime: endTime, isSuccess: isSuccess, skip: skip, limit: pageSize);
            ViewBag.CurrentUserName = Identity.CMSUser.Name;
            ViewBag.List = turpItem.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)turpItem.Item2, jsFunc + "({0})");
            return View("~/Areas/PQR/Views/PQRTCode/PDFListView.cshtml");
        }

        #endregion

    }


    #region 类型数据
    public class CardVoucherRuleModel
    {
        public Mc.CardVoucher.Enum.VerificationType Verification { get; set; }

        public Mc.CardVoucher.Enum.CardVoucherType Type { get; set; }

        public string RuleNo { get; set; }

        public string Name { get; set; }
    }


    /// <summary>
    /// 投放实体
    /// </summary>
    public class PutInCouponManageModel
    {
        /// <summary>
        /// 投放库存
        /// </summary>
        public int StoreCount { get; set; }
        /// <summary>
        /// 投放库存剩余
        /// </summary>
        public int StoreOverGount { get; set; }
        /// <summary>
        /// 每人最多领取数量
        /// </summary>
        public int EPMaxGet { get; set; }
        /// <summary>
        /// 卡券模板ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }
    }


    /// <summary>
    /// 小票二维码投放点导入
    /// </summary>
    public class DeliveryModel
    {
        /// <summary>
        /// 导入投放的商户ID
        /// </summary>
        public string ShopID { get; set; }
        /// <summary>
        /// 投放名称
        /// </summary>
        public string DeliveryName { get; set; }

        /// <summary>
        /// 投放数量
        /// </summary>
        public string DeliveryCount { get; set; }

    }

    #endregion

}