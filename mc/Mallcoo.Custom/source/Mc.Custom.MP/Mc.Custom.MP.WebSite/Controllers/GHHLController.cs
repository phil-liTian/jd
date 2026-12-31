using Mc.Custom.Entity.GHHL;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class GHHLController : BaseController
    {
        // GET: 港汇恒隆
        #region 港汇恒隆
        /// <summary>
        /// 会员升级列表
        /// </summary>
        /// <returns></returns>
        public ActionResult MemberTypeUpList(long? mallId)
        {
            return View();
        }


        /// <summary>
        /// 小票拍照积分列表
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> MemberTypeUpListView(long mallId, string mobile, DateTime? startTime, DateTime? endTime, Custom.Enum.GHHL.MemberTypeUpStatus? status, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tuple = await GHHLBusiness.GetListAsync(mallID: mallId, mobile: mobile, startTime: startTime, endTime: endTime, status: status, pageIndex: pageIndex, pageSize: pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");

            ViewBag.MemberTypeUpList = tuple.Item1;
            ViewBag.pager = pager;
            return View();
        }

        public async Task<ActionResult> MemberTypeUpEdit(long mallId, long id)
        {
            ViewBag.mallID = mallId;
            var model = await GHHLBusiness.GetOneAsync(mallId, id);
            if (model != null)
            {
                long nextid = 0;
                var nextOne = await GHHLBusiness.GetNextOneAsync(mallId, id);
                if (nextOne != null)
                {
                    nextid = nextOne.ID;
                }
                ViewBag.NextID = nextid;
                return View(model);
            }
            else
            {
                return RedirectToAction("MemberTypeUpList");
            }
        }

        [HttpPost]
        public async Task<ActionResult> MemberTypeUpApprove(long mallId, long id, long uid, string mobile, int approve, string remark)
        {
            var memberTypeUpInfo = await GHHLBusiness.GetOneAsync(mallId, id);
            if (memberTypeUpInfo != null)
            {
                if (memberTypeUpInfo.Status == Enum.GHHL.MemberTypeUpStatus.WaitApprove)
                {
                    bool updateDB = false;
                    var statusEnum = (Enum.GHHL.MemberTypeUpStatus)approve;
                    if (statusEnum == Enum.GHHL.MemberTypeUpStatus.Approved)
                    {
                        var updateResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(new ClientUser.Service.ContractModel.UpdateMallCardRequest()
                        {
                            MallID = mallId,
                            UID = uid,
                            Mobile = mobile,
                            UpdterID = Identity.CMSUser.ID,
                            Updator = Identity.CMSUser.Name,
                            UpdateDic = new Dictionary<string, string>()
                            {
                                { "VipGrade","2"}
                            }
                        });
                        if (updateResult.Code == 1)
                        {
                            updateDB = true;
                        }
                    }
                    else
                    {
                        updateDB = true;
                    }
                    if (updateDB)
                    {
                        var flag = await GHHLBusiness.ApproveOneAsync(mallId, id, statusEnum, Identity.CMSUser.Creator, Identity.CMSUser.CreatorID, remark);
                        if (flag)
                        {
                            return JsonResult(new { c = 1 });
                        }
                    }
                }
                else
                {
                    return JsonResult(new { c = 0, e = "已完成审核，无法再次操作" });
                }
            }
            return JsonResult(new { c = 0, e = "审核失败，找不到此数据" });
        }
        #endregion

        #region 恒隆瀑布流 后台列表
        /// <summary> 
        /// 恒隆瀑布流 后台列表
        /// </summary>
        /// <returns></returns>
        public ActionResult LongList(long mallID = 10232)
        {
            ViewBag.MallID = mallID;
            return View();
        }


        /// <summary>
        /// 恒隆瀑布流 后台列表
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> LongListView(long mallID, string ShopName, string Title, DateTime? startTime, DateTime? endTime, Custom.Enum.GHHL.MemberTypeUpStatus? status, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tuple = await GHHLBusiness.GetLongList(MallID: mallID, ShopName: ShopName, Title: Title, ShowTimeStart: startTime, ShowTimeEnd: endTime, pageIndex: pageIndex, pageSize: pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item1, jsFunc + "({0})");

            ViewBag.pager = pager;
            return View(tuple.Item2);
        }

        public async Task<ActionResult> LongEdit(long MallID, long? id)
        {
            ViewBag.MallID = MallID;
         
            if (CheckLoginUtil.IsHasPermission(Mc.Custom.MP.WebSite.Util.PermissionList.WaterFallEmpty))
            {
                ViewBag.IsWaterFallEmpty = 1;
            }
            else
            {
                ViewBag.IsWaterFallEmpty = 0;
            }
            var mallShop = await Mc.Mall.Client.APIClient.GetInstance.GetShopListAsync(new Mall.Service.ContractModel.GetShopListRequest
            {
                MallID = MallID,
            });
            if (mallShop.Code == 1)
            {
                ViewBag.MallShopList = Mc.Util.ModelConverter.ConvertObject<List<Mall.Service.ContractModel.ShopInfoModel>, List<ShopInfo>>(mallShop.Data);
            }

            if (id.HasValue)
            {
                var model = await GHHLBusiness.GetLongPictureByID(MallID, id.Value);
                if (model != null)
                {
                    return View(model);
                }
            }
            return View(new LongPicture());
        }

        public async Task<JsonResult> DeleteRow(long MallID, long ID)
        {
            await GHHLBusiness.DeleteRow(MallID, ID);
            return JsonResult(new { success = true });
        }

        #region 保存 
        [HttpPost]
        //[CheckPermission(PermissionList.CustomBirthdayGiftCouponAddGroupSave)]
        public async Task<JsonResult> Save(string fromdata)
        {
            if (string.IsNullOrWhiteSpace(fromdata))
                return Json(new { success = false, err = "提交的数据为空" });
            try
            {
                var submitGroup = JsonConvert.DeserializeObject<LongPicture>(fromdata);

                if (submitGroup.ID > 0)
                {
                    var group = await GHHLBusiness.GetLongPictureByID(submitGroup.MallID, submitGroup.ID);
                    if (group != null)
                    {
                        // 更新 分组信息
                        group.UpdateTime = DateTime.Now;
                        group.UpdatorID = Identity.CMSUser.ID;
                        group.Updator = Identity.CMSUser.Name;

                        group.ShopID = submitGroup.ShopID;
                        group.ShopName = submitGroup.ShopName;
                        group.ShopDoorNo = submitGroup.ShopDoorNo;
                        group.ShopLogo = submitGroup.ShopLogo;

                        group.Title = submitGroup.Title;
                        group.ShowTimeStart = submitGroup.ShowTimeStart;
                        group.ShowTimeEnd = submitGroup.ShowTimeEnd;
                        group.Photo = submitGroup.Photo;
                        group.OuterLinkUrl = submitGroup.OuterLinkUrl;

                        await GHHLBusiness.Update(group);

                        return Json(new { success = true });
                    }
                }

                submitGroup.Creator = Identity.CMSUser.Name;
                submitGroup.CreatorID = Identity.CMSUser.ID;
                submitGroup.CreateTime = DateTime.Now;

                await GHHLBusiness.Insert(submitGroup);

                return Json(new { success = true, groupID = submitGroup.ID });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
        #endregion


        #endregion

        #region 恒隆地锁


        /// <summary>
        /// 会员车牌号列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.HLCarNoList)]
        public ActionResult CarNoList(long? mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        /// <summary>
        /// 会员车牌号列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.HLCarNoList)]
        public async Task<ActionResult> CarNoListView(long mallId, string mobile, string carNo, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tuple = await GHHLBusiness.GetCarNoListAsync(mallID: mallId, mobile: mobile, carNo: carNo, pageIndex: pageIndex, pageSize: pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(tuple.Item1);

        }

        [CheckPermission(PermissionList.HLCarNoList)]
        public async Task<JsonResult> DeleteCarNoRow(long MallID, long ID)
        {
            await GHHLBusiness.DeleteCarNoRow(MallID, ID);
            return JsonResult(new { success = true });
        }

        [ValidateInput(false)]
        [HttpPost]
        [CheckPermission(PermissionList.HLCarNoList)]
        public async Task<JsonResult> SaveCarNo(string postData)
        {

            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });

            try
            {

                var entity = JsonConvert.DeserializeObject<MemberCarNo>(postData);

                if (entity.ID == 0)
                {

                    var memberCarNo = await GHHLBusiness.GetMemberCarNoByMobile(entity.MallID, entity.Mobile);
                    if (memberCarNo != null)
                    {
                        return Json(new { success = false, message = "当前手机号已存在绑定记录!" });
                    }

                    //核验 手机号 是否会员，是否存在
                    var userRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = entity.MallID,
                        Mobile = entity.Mobile,
                    });
                    if (userRes.Code == 1 && userRes.Data != null && !string.IsNullOrEmpty(userRes.Data.CardNo))
                    {
                        entity.CardNo = userRes.Data.CardNo;
                        entity.UID = userRes.Data.UID;
                        entity.CreateTime = DateTime.Now;
                        entity.Creator = Identity.CMSUser.Name;
                        entity.CreatorID = Identity.CMSUser.ID;
                        await GHHLBusiness.InsertMemberCarNo(entity);
                        return Json(new { success = true });
                    }
                    else
                    {
                        return Json(new { success = false, message = "当前手机号查询会员异常!" });
                    }
                }
                else
                {
                    entity.UpdateTime = DateTime.Now;
                    entity.Updator = Identity.CMSUser.Name;
                    entity.UpdatorID = Identity.CMSUser.ID;
                }

                var res = await GHHLBusiness.UpdateMemberCarNo(entity);
                return Json(new { success = res });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }

        }


        /// <summary>
        /// 降锁列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.HLUpdownlist)]
        public ActionResult UpdownList(long mallId, long? uid)
        {
            ViewBag.MallID = mallId;
            ViewBag.UserID = uid;
            if (mallId == 10208 || mallId == 10209 || mallId == 10233 || mallId == 11692)
            {
                return View("GHUpdownList");
            }
            return View();
        }


        /// <summary>
        /// 降锁列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.HLUpdownlist)]
        public async Task<ActionResult> UpdownListView(long mallId, long? uid, string carNo, int? state, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tuple = await GHHLBusiness.GetFloorLockLiftRecordAsync(mallID: mallId, uid: uid, carNo:carNo, state: state, pageIndex: pageIndex, pageSize: pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            if (mallId == 10208 || mallId == 10209 || mallId == 10233 || mallId == 11692)
            {
                return View("GHUpdownListView", tuple.Item1);
            }
            return View(tuple.Item1);
        }



        #endregion

        #region 导入Excel 文件
        [HttpPost]
        [CheckPermission(PermissionList.HLCarNoList)]
        public async Task<ActionResult> Import(long mallID)
        {
            if (Request.Files.Count == 1)
            {
                var upLoadFile = Request.Files[0];
                string fileName = upLoadFile.FileName.ToLower();
                if (fileName.EndsWith(".xls") || fileName.EndsWith(".xlsx"))
                {
                    if (!Directory.Exists(Server.MapPath("~/Temp")))
                    {
                        Directory.CreateDirectory(Server.MapPath("~/Temp"));
                    }
                    string file = Server.MapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), upLoadFile.FileName));
                    upLoadFile.SaveAs(file);
                    var carNoList = new List<MemberCarNo>();

                    StringBuilder sb = null;
                    StringBuilder sbError = new StringBuilder();
                    int nI = 2;
                    MemberCarNo entity = null;

                    var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(file, "sheet1", true);
                    if (dt != null)
                    {
                        foreach (DataRow row in dt.Rows)
                        {

                            sb = new StringBuilder();

                            if (string.IsNullOrEmpty(row[0].ToString()) || string.IsNullOrEmpty(row[1].ToString()))
                            {

                                if (string.IsNullOrEmpty(row[0].ToString()))
                                {
                                    sb.AppendFormat("第{0}行的用户手机号没填</br>", nI);
                                }
                                if (string.IsNullOrEmpty(row[1].ToString()))
                                {
                                    sb.AppendFormat("第{0}行的车牌号没填</br>", nI);
                                }
                                sbError.Append(sb);
                                continue;
                            }
                            entity = new MemberCarNo();
                            entity.MallID = mallID;
                            entity.Mobile = row[0].ToString();
                            var carNo = row[1].ToString().ToUpper().Split(',');
                            entity.CarNoList = new List<string>(carNo);
                            entity.CreateTime = DateTime.Now;
                            entity.Creator = Identity.CMSUser.Name;
                            entity.CreatorID = Identity.CMSUser.ID;
                            carNoList.Add(entity);

                            nI++;

                        }


                        if (carNoList.Count > 0)
                        {
                            var tuple = await GHHLBusiness.Adds(carNoList);
                            if ((tuple.Item1 != null && tuple.Item1.Count > 0) || (tuple.Item2 != null && tuple.Item2.Count > 0))
                            {
                                string errmsg = "导入异常数据信息";// "已存在的手机号绑定车牌信息更新</br>";
                                sb.AppendFormat(errmsg);
                                sbError.Append(sb);

                                if (System.IO.File.Exists(file))
                                {
                                    System.IO.File.Delete(file);
                                }

                                return Json(new { IsSuccess = true, err = sbError.ToString(), updateData = tuple.Item1.Select(o => o.Mobile), errData = tuple.Item2.Select(e => e.Mobile) });
                            }

                            sbError.Append(sb);

                            if (System.IO.File.Exists(file))
                            {
                                System.IO.File.Delete(file);
                            }
                            return Json(new { IsSuccess = true, err = sbError.ToString() });

                        }

                    }

                    if (System.IO.File.Exists(file))
                    {
                        System.IO.File.Delete(file);
                    }
                    return Json(new { IsSuccess = false, err = "请选择正确的文件" });

                }
                else
                {
                    return Json(new { IsSuccess = false, err = "请选择正确的文件" });
                }
            }
            return Json(new { IsSuccess = false, err = "未选择文件" });
        }
        #endregion

        #region 导出降锁记录
        [CheckPermission(PermissionList.HLUpdownlist)]
        public async Task<ActionResult> ExporUpdownLockRecordData(long MallID, long? UID, string CarNo, int? State, int pageIndex = 1, int pageSize = 1000000)
        {
            #region 直接下载
            try
            {
                var listRet = await GHHLBusiness.GetFloorLockLiftRecordAsync(MallID, UID, CarNo, State, pageIndex, pageSize);
                if (MallID == 10208 || MallID == 10209 || MallID == 10233 || MallID == 11692)
                {
                    //港汇 降锁列表导出
                    using (var stream = new ExportUtil().Export(GetExchangeRecordDataTableByGH(listRet.Item1)))
                    {
                        var fileName = string.Format("降锁记录列表{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                    }
                }

                using (var stream = new ExportUtil().Export(GetExchangeRecordDataTable(listRet.Item1)))
                {
                    var fileName = string.Format("降锁记录列表{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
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
        /// 导出降锁列表信息
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetExchangeRecordDataTable(List<FloorLockLiftRecord> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("用户ID", typeof(string));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("车位锁名称", typeof(string));
            dt.Columns.Add("降锁时间", typeof(string));
            dt.Columns.Add("降锁状态", typeof(string));

            if (list != null)
            {
                foreach (var account in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["用户ID"] = account.UID;
                    dr["车牌号"] = account.CarNo;
                    dr["车位锁名称"] = account.LockName;
                    dr["降锁时间"] = account.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["降锁状态"] = account.State == 1 ? "降锁成功" : (account.State == 2 ? "降锁失败" : "");
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        /// <summary>
        /// 导出降锁列表信息
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetExchangeRecordDataTableByGH(List<FloorLockLiftRecord> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("用户ID", typeof(string));
            //dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("车位锁名称", typeof(string));
            dt.Columns.Add("请求时间", typeof(string));
            dt.Columns.Add("离场时间", typeof(string));
            dt.Columns.Add("停车时间", typeof(string));
            dt.Columns.Add("降锁状态", typeof(string));

            if (list != null)
            {
                foreach (var account in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["用户ID"] = account.UID;
                    //dr["手机号"] = account.Mobile;
                    dr["会员卡号"] = account.CardNo;
                    dr["车位锁名称"] = account.LockName;
                    dr["请求时间"] = account.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["离场时间"] = account.DepartureTime.HasValue?account.DepartureTime.Value.ToString("yyyy-MM-dd HH:mm:ss"):"";
                    dr["停车时间"] = account.ParkingTime;
                    dr["降锁状态"] = account.State == 1 ? "降锁成功" : (account.State == 2 ? "降锁失败" : "");
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }



        #endregion

    }
}