using Mc.Custom.Entity;
using Mc.Custom.Entity.YDYun;
using Mc.Custom.Enum;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Enum;
using MongoDB.Bson;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class YDYunController : BaseController
    {
        #region 轮播图管理
        /// <summary>
        /// 轮播图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.FocusPhotoList)]
        public async Task<ActionResult> FocusPhotoList(long mallid = 10069)
        {
            ViewBag.MallID = mallid;
            var photoList = await FocusPhotoBusiness.GetList(mallid, Module.YDYun);
            return View(photoList);
        }

        /// <summary>
        /// 轮播图
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="fid"></param>
        /// <returns></returns>
        public async Task<ActionResult> EditFocusPhoto(long mallid, long? fid)
        {
            var photo = new FocusPhoto() { MallID = mallid };
            if (fid.HasValue && fid.Value > 0)
            {
                photo = await FocusPhotoBusiness.GetFoucsPhotoById(fid.Value);
            }
            // 查询对应的Funcs
            var mallModule = await CustomModuleBusiness.GetMallModuleByMallID(mallid);
            var funcList = new List<ModuleFunc>();
            if (mallModule != null && mallModule.MallModuleList != null)
            {
                funcList = mallModule.MallModuleList.FirstOrDefault(e => e.Url.Contains("ydyun/focusphotolist"))?.FuncList;
            }
            if(funcList==null)
            {
                funcList = new List<ModuleFunc>();
            }
            ViewBag.FuncList = funcList;

            return View(photo);
        }

        public async Task<JsonResult> SaveFocusPhoto(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            try
            {
                var model = JsonConvert.DeserializeObject<FocusPhoto>(postData);
                if (!CheckMallPermission(model.MallID))
                {
                    return Json(new { success = false, message = "您无权限操作该商场" });
                }
                if (model.ID > 0)// 编辑
                {
                    var focusPhoto = await FocusPhotoBusiness.GetFoucsPhotoById(model.ID);
                    focusPhoto.Photo = model.Photo;
                    focusPhoto.Url = model.Url;
                    focusPhoto.Title = model.Title;
                    focusPhoto.Remark = model.Remark;
                    focusPhoto.Rank = model.Rank;
                    focusPhoto.UpdatorID = Identity.CMSUser.ID;
                    focusPhoto.Updator = Identity.CMSUser.Name;
                    focusPhoto.UpdateTime = DateTime.Now;
                    focusPhoto.FuncCode = model.FuncCode;
                    focusPhoto.FuncName = model.FuncName;

                    await FocusPhotoBusiness.Update(focusPhoto);
                }
                else
                {
                    model.Creator = Identity.CMSUser.Name;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.CreateTime = DateTime.Now;
                    model.Status = Mall.Enum.Status.Normal;
                    await FocusPhotoBusiness.Insert(model);
                }
                return Json(new { success = true, aid = model.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public async Task<JsonResult> UpdateFocusPhotoStatus(long id, int status)
        {
            var photo = await FocusPhotoBusiness.GetFoucsPhotoById(id);
            if (photo == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }
            photo.UpdatorID = Identity.CMSUser.ID;
            photo.Updator = Identity.CMSUser.Name;
            photo.UpdateTime = DateTime.Now;
            if (status == 1)
            {
                photo.Status = Mall.Enum.Status.Normal;
            }
            else if (status == 0)
            {
                photo.Status = Mall.Enum.Status.Freezed;
            }
            else if (status == -1)
            {
                photo.IsDel = true;
            }
            await FocusPhotoBusiness.UpdateFocusPhotoStatus(photo);
            return JsonResult(new { success = true });
        }

        #endregion

        #region 分类管理(暂未启用)
        /// <summary>
        /// 分类
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CategoryList)]
        public async Task<ActionResult> CategoryList(long mallID)
        {
            ViewBag.ParentCategoryList = await CategoryBusiness.ParentCategoryList(mallID);
            return View();
        }

        public async Task<ActionResult> CategoryListView(long mallId, Status? status, string name, long? parentId, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await CategoryBusiness.GetCategoryList(mallId, status, name, parentId, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;

            ViewBag.ParentCategoryList = await CategoryBusiness.ParentCategoryList(mallId);
            return View(listRet.Item2);
        }

        public async Task<ActionResult> CategoryEdit(long mallID, long? cid)
        {
            var category = new Entity.YDYun.Category();
            if (cid.HasValue && cid.Value > 0)
            {
                category = await CategoryBusiness.GetFoucsPhotoById(cid.Value);
            }
            ViewBag.ParentCategoryList = await CategoryBusiness.ParentCategoryList(mallID);
            return View(category);
        }

        public async Task<JsonResult> DoCategoryEdit(string formData)
        {
            var flag = false;

            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = Newtonsoft.Json.JsonConvert.DeserializeObject<Entity.YDYun.Category>(formData);
                    if (model.ID > 0)//编辑
                    {
                        var category = await CategoryBusiness.GetFoucsPhotoById(model.ID);
                        if (category == null)
                        {
                            return Json(new { success = flag, err = "分类不存在" });
                        }

                        category.Name = model.Name;
                        category.Order = model.Order;
                        category.Url = model.Url;
                        category.ParentID = model.ParentID;

                        category.Icon = model.Icon;
                        category.UpdateTime = DateTime.Now;
                        category.UpdatorID = Identity.CMSUser.ID;
                        category.Updator = Identity.CMSUser.Name;

                        await CategoryBusiness.Update(category);
                        flag = true;
                    }
                    else//新增
                    {
                        model.UpdateTime = model.CreateTime = DateTime.Now;
                        model.UpdatorID = model.CreatorID = Identity.CMSUser.ID;
                        model.Updator = model.Creator = Identity.CMSUser.Name;


                        await CategoryBusiness.Insert(model);
                        flag = true;
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }


        public async Task<JsonResult> UpdateCategoryStatus(long id, int status)
        {
            var category = await CategoryBusiness.GetFoucsPhotoById(id);
            if (category == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }
            category.UpdatorID = Identity.CMSUser.ID;
            category.Updator = Identity.CMSUser.Name;
            category.UpdateTime = DateTime.Now;
            if (status == 1)
            {
                category.Status = Mall.Enum.Status.Normal;
            }
            else if (status == 0)
            {
                category.Status = Mall.Enum.Status.Freezed;
            }
            else if (status == -1)
            {
                category.IsDel = true;
            }
            await CategoryBusiness.UpdateCategoryStatus(category);
            return JsonResult(new { success = true });
        }
        #endregion

        #region 勋章管理
        /// <summary>
        /// 勋章列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MedalList)]
        public ActionResult MedalList(long mallID)
        {
            return View();
        }

        public async Task<ActionResult> MedalListView(long mallId, Status? status, string name,
            string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await MedalBusiness.GetMedalList(mallId, status, name, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }

        /// <summary>
        /// 勋章新增或者编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="xid"></param>
        /// <returns></returns>
        public async Task<ActionResult> EditMedal(long mallID, long? xid)
        {
            var medal = new Medal();
            if ((xid ?? 0) > 0)
            {
                medal = await MedalBusiness.GetMedalById(xid.Value);
            }
            return View(medal);
        }


        public async Task<JsonResult> DoMedalEdit(string formData)
        {
            var flag = false;

            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = Newtonsoft.Json.JsonConvert.DeserializeObject<Medal>(formData);

                    if (model.ID > 0)//编辑
                    {
                        var medal = await MedalBusiness.GetMedalById(model.ID);
                        if (medal == null)
                        {
                            return Json(new { success = flag, err = "编辑的勋章不存在" });
                        }

                        medal.Name = model.Name;
                        medal.Order = model.Order;
                        medal.MedalType = model.MedalType;
                        medal.Count = model.Count;
                        medal.Url = model.Url;
                        medal.Description = model.Description;
                        medal.Icon = model.Icon;
                        medal.UpdateTime = DateTime.Now;
                        medal.UpdatorID = Identity.CMSUser.ID;
                        medal.Updator = Identity.CMSUser.Name;
                        medal.IsSendBonus = model.IsSendBonus;
                        medal.SendBonus = model.SendBonus;
                        medal.IsSendCoupon = model.IsSendCoupon;
                        
                        medal.IsSendGames = model.IsSendGames;
                        medal.SendGames = model.SendGames;

                        if (!medal.IsSendCoupon)
                        {
                            medal.SendCoupon = null;
                        }
                        if (model.SendCoupon != null)
                        {
                            // 投放券
                            medal.SendCoupon = model.SendCoupon;
                        }

                        await MedalBusiness.Update(medal);

                        if (medal.IsSendCoupon && medal.SendCoupon != null && string.IsNullOrEmpty(medal.SendCoupon.VoucherRealID))
                        {
                            // 投放券
                            var rs = await SendCoupon(medal);
                            if (!string.IsNullOrEmpty(rs))
                            {
                                return Json(new { success = false, err = rs });
                            }
                        }
                        flag = true;
                    }
                    else//新增
                    {
                        model.UpdateTime = model.CreateTime = DateTime.Now;
                        model.UpdatorID = model.CreatorID = Identity.CMSUser.ID;
                        model.Updator = model.Creator = Identity.CMSUser.Name;

                        await MedalBusiness.Insert(model);
                        flag = true;
                        if (flag)
                        {
                            var rs = await SendCoupon(model);
                            if (!string.IsNullOrEmpty(rs))
                            {
                                return Json(new { success = false, err = rs });
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        private async Task<string> SendCoupon(Medal medal)
        {
            // 初始化投放券
            var CardVoucherRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
            {
                AddPutInCoupon = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity> {
                            new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity {
                                CardVoucherRuleID= medal.SendCoupon.ID,
                                EDMaxGet = medal.SendCoupon.Count,
                                EPMaxGet = medal.SendCoupon.CountPerPerson,
                                IsEPMaxGetInfinite = true,
                                IsEDMaxGetInfinite = true,
                                PutInChannelID = 17,
                                StoreCount = medal.SendCoupon.Count,
                                ThirdPartyID = medal.ID,
                                ThirdPartyItemID = "",
                                ThirdPartyName = medal.Name,
                                Type = CouponCenter.Enum.CardVoucherType.Coupon,
                            }
                        },
                MallID = medal.MallID,
                UserID = Identity.CMSUser.ID,
                UserName = Identity.CMSUser.Name,
            });


            string error = "";
            if (CardVoucherRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                var voucher = CardVoucherRes.Data.ItemResult[medal.ID.ToString()];
                medal.SendCoupon.VoucherRealID = voucher.PutInID.ToString();
            }
            else
            {
                medal.IsDel = true;
                error = CardVoucherRes.Message;
            }
            // 更新勋章券信息
            await MedalBusiness.UpdateVoucher(medal);
            if (medal.IsDel)
            {
                return error;
            }
            return "";
        }

        public async Task<JsonResult> UpdateMedalStatus(long id, int status)
        {
            var medal = await MedalBusiness.GetMedalById(id);
            if (medal == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }
            medal.UpdatorID = Identity.CMSUser.ID;
            medal.Updator = Identity.CMSUser.Name;
            medal.UpdateTime = DateTime.Now;
            if (status == 1)
            {
                medal.Status = Mall.Enum.Status.Normal;
            }
            else if (status == 0)
            {
                medal.Status = Mall.Enum.Status.Freezed;
            }
            else if (status == -1)
            {
                medal.IsDel = true;
            }
            await MedalBusiness.UpdateMedalStatus(medal);
            return JsonResult(new { success = true });
        }
        #endregion

        #region 打卡点管理
        /// <summary>
        /// 打卡点列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ClockInPointList)]
        public async Task<ActionResult> ClockInList(long mallid = 10069)
        {
            ViewBag.MallID = mallid;
            var pointList = await ClockInPointBusiness.GetList(mallid);
            return View(pointList);
        }
        /// <summary>
        /// 打卡点
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="fid"></param>
        /// <returns></returns>
        public async Task<ActionResult> EditClockIn(long mallid, long? fid)
        {
            var photo = new ClockInPoint() { MallID = mallid };
            if (fid.HasValue && fid.Value > 0)
            {
                photo = await ClockInPointBusiness.GetClockInPointById(fid.Value);
            }
            return View(photo);
        }

        [ValidateInput(false)]
        public async Task<JsonResult> SaveClockInPoint(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            try
            {
                var model = JsonConvert.DeserializeObject<ClockInPoint>(postData);
                if (!CheckMallPermission(model.MallID))
                {
                    return Json(new { success = false, message = "您无权限操作该商场" });
                }
                if (model.ID > 0)// 编辑
                {
                    var clockPoint = await ClockInPointBusiness.GetClockInPointById(model.ID);
                    clockPoint.Title = model.Title;
                    clockPoint.PresentExp = model.PresentExp;
                    clockPoint.Description = model.Description;
                    clockPoint.ButtonText = model.ButtonText;
                    clockPoint.ButtonUrl = model.ButtonUrl;
                    clockPoint.ReDescription = model.ReDescription;
                    clockPoint.ReButtonText = model.ReButtonText;
                    clockPoint.ReButtonUrl = model.ReButtonUrl;
                    clockPoint.ADImage = model.ADImage;
                    clockPoint.ADUrl = model.ADUrl;
                    clockPoint.Remark = model.Remark;
                    clockPoint.UpdatorID = Identity.CMSUser.ID;
                    clockPoint.Updator = Identity.CMSUser.Name;
                    clockPoint.UpdateTime = DateTime.Now;

                    await ClockInPointBusiness.Update(clockPoint);
                }
                else
                {
                    model.Creator = Identity.CMSUser.Name;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.CreateTime = DateTime.Now;
                    model.Status = Mall.Enum.Status.Normal;
                    await ClockInPointBusiness.Insert(model);
                }
                return Json(new { success = true, aid = model.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public async Task<JsonResult> UpdateClockInPointStatus(long id, int status)
        {
            var point = await ClockInPointBusiness.GetClockInPointById(id);
            if (point == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }
            point.UpdatorID = Identity.CMSUser.ID;
            point.Updator = Identity.CMSUser.Name;
            point.UpdateTime = DateTime.Now;
            if (status == 1)
            {
                point.Status = Mall.Enum.Status.Normal;
            }
            else if (status == 0)
            {
                point.Status = Mall.Enum.Status.Freezed;
            }
            else if (status == -1)
            {
                point.Status = Mall.Enum.Status.Deleted;
                point.IsDel = true;
            }
            await ClockInPointBusiness.UpdateClockInPointStatus(point);
            return JsonResult(new { success = true });
        }

        #endregion


        #region 运动云设备管理
        /// <summary>
        /// 运动云设备管理列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.EquipmentList)]
        public async Task<ActionResult> EquipmentList(long mallid = 10069)
        {
            ViewBag.MallID = mallid;
            var pointList = await EquipmentBusiness.GetList(mallid);
            return View(pointList);
        }
        /// <summary>
        /// 运动云设备管理
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="fid"></param>
        /// <returns></returns>
        public async Task<ActionResult> EditEquipment(long mallid, long? fid)
        {
            var photo = new Equipment() { MallID = mallid };
            if (fid.HasValue && fid.Value > 0)
            {
                photo = await EquipmentBusiness.GetEquipmentById(fid.Value);
            }
            return View(photo);
        }

        [ValidateInput(false)]
        public async Task<JsonResult> SaveEquipmentIntroduction(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            try
            {
                var model = JsonConvert.DeserializeObject<Equipment>(postData);
                if (!CheckMallPermission(model.MallID))
                {
                    return Json(new { success = false, message = "您无权限操作该商场" });
                }
                if (model.ID > 0)// 编辑
                {
                    var clockPoint = await EquipmentBusiness.GetEquipmentById(model.ID);
                    clockPoint.Title = model.Title;
                    clockPoint.ImageURL = model.ImageURL;
                    clockPoint.Description = model.Description;
                    clockPoint.Remark = model.Remark;
                    clockPoint.ADImage = model.ADImage;
                    clockPoint.ADUrl = model.ADUrl;
                    clockPoint.IsShowFault = model.IsShowFault;
                    clockPoint.UpdatorID = Identity.CMSUser.ID;
                    clockPoint.Updator = Identity.CMSUser.Name;
                    clockPoint.UpdateTime = DateTime.Now;

                    await EquipmentBusiness.Update(clockPoint);
                }
                else
                {
                    model.Creator = Identity.CMSUser.Name;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.CreateTime = DateTime.Now;
                    model.Status = Mall.Enum.Status.Normal;
                    await EquipmentBusiness.Insert(model);
                }
                return Json(new { success = true, aid = model.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public async Task<JsonResult> UpdateEquipmentStatus(long id, int status)
        {
            var photo = await EquipmentBusiness.GetEquipmentById(id);
            if (photo == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }
            photo.UpdatorID = Identity.CMSUser.ID;
            photo.Updator = Identity.CMSUser.Name;
            photo.UpdateTime = DateTime.Now;
            if (status == 1)
            {
                photo.Status = Mall.Enum.Status.Normal;
            }
            else if (status == 0)
            {
                photo.Status = Mall.Enum.Status.Freezed;
            }
            else if (status == -1)
            {
                photo.IsDel = true;
            }
            await EquipmentBusiness.UpdateEquipmentStatus(photo);
            return JsonResult(new { success = true });
        }


        #endregion
    }
}