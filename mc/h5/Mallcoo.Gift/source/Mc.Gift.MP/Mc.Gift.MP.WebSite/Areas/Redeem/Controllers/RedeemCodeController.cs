using Mc.Gift.MP.WebSite.Controllers;
using Mc.Gift.MP.WebSite.Filters;
using Mc.Gift.MP.WebSite.Util;
using Mc.Redeem.Entity;
using Mc.Redeem.Enum;
using Mc.Redeem.MP.Business;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Gift.MP.WebSite.Areas.Redeem.Controllers
{
    public class RedeemCodeController : BaseController
    {
        #region 兑换码列表
        /// <summary>
        /// 兑换码列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.RedeemCodeList)]
        public ActionResult List(long mallID)
        {

            ViewBag.mallID = mallID;
            return View();
        }

        public async Task<PartialViewResult> ListView(long mallID, string Title, string Provider, ExportCodeStatus? exportCodeStatus, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var list = RedeemCodeBusiness.GetList(mallID, Title, Provider, exportCodeStatus, pageIndex, pageSize);
            var count = RedeemCodeBusiness.GetListCount(mallID, Title, Provider, exportCodeStatus);
            await Task.WhenAll(list, count);
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count.Result, jsFunc + "({0})");
            ViewBag.MallID = mallID;
            ViewBag.HasPMS_RedeemCodeEdit = Mc.Gift.MP.WebSite.Util.CheckLoginUtil.IsHasPermission(Mc.Gift.MP.WebSite.Util.PermissionList.RedeemCodeEdit);
            ViewBag.HasPMS_RedeemCodeExport = Mc.Gift.MP.WebSite.Util.CheckLoginUtil.IsHasPermission(Mc.Gift.MP.WebSite.Util.PermissionList.RedeemCodeExport);
            ViewBag.HasPMS_RedeemCodeView = Mc.Gift.MP.WebSite.Util.CheckLoginUtil.IsHasPermission(Mc.Gift.MP.WebSite.Util.PermissionList.RedeemCodeView);
            ViewBag.HasPMS_RedeemRecordList = Mc.Gift.MP.WebSite.Util.CheckLoginUtil.IsHasPermission(Mc.Gift.MP.WebSite.Util.PermissionList.RedeemRecordList);
            return PartialView(list.Result);
        }
        #endregion

        #region 新增或编辑
        /// <summary>
        /// 新增或编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.RedeemCodeEdit)]
        public async Task<ViewResult> Edit(long mallID, long? ID)
        {
            RedeemCode model = new RedeemCode();
            model.MallID = mallID;
            if (ID.HasValue)
            {
                model = await RedeemCodeBusiness.GetRedeemCodeDetail(ID.Value);
            }
            return View(model);
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        [CheckPermission(PermissionList.RedeemCodeEdit)]
        public async Task<JsonResult> SaveRedeemCode(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            try
            {
                var model = JsonConvert.DeserializeObject<RedeemCode>(postData);
                if (!CheckMallPermission(model.MallID))
                {
                    return Json(new { success = false, message = "您无权限操作该商场" });
                }
                var IsInputCoupon = true;
                if (model.RedeemType != RedeemType.Coupon)
                {
                    IsInputCoupon = false;
                }
                if (model.ID > 0)// 编辑
                {
                    var redeemCode = await RedeemCodeBusiness.GetRedeemCodeDetail(model.ID);
                    if (redeemCode == null)
                    {
                        return Json(new { success = false, message = "参数错误，不存在该数据" });
                    }
                    if (redeemCode.ExportCodeStatus == Mc.Redeem.Enum.ExportCodeStatus.Exported)
                    {
                        return Json(new { success = false, message = "兑换码已导出，不可编辑" });
                    }
                    if (model.RedeemType == RedeemType.Coupon && redeemCode.RedeemType == RedeemType.Coupon)
                    {//如果之前是券，现在也是券
                        if (model.RedeemVoucher.VoucherRuleID == redeemCode.RedeemVoucher.VoucherRuleID)
                        {
                            IsInputCoupon = false;
                        }
                        if (model.Count - redeemCode.Count != 0)// 修改数量
                        {
                            var voucherRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                            {
                                UpdatePutInCoupon = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity> {
                                new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity {
                                    CardVoucherRuleID = redeemCode.RedeemVoucher.VoucherRuleID,
                                    IsEDMaxGetInfinite = true,
                                    IsEPMaxGetInfinite = true,
                                    ID =redeemCode.RedeemVoucher.PutInVoucherID,
                                    StoreCount = model.Count - redeemCode.Count,
                                    ThirdPartyID = model.ID,
                                    ThirdPartyName=model.Title,
                                    ThirdPartyItemID=""
                                }
                            },
                                MallID = model.MallID,
                                UserID = Identity.CMSUser.ID,
                                UserName = Identity.CMSUser.Name
                            });
                            if (voucherRes.Code != Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                return Json(new { success = false, message = "投放库存修改失败" });
                            }
                        }
                    }
                    redeemCode.Title = model.Title;
                    redeemCode.Provider = model.Provider;
                    redeemCode.RedeemType = model.RedeemType;
                    redeemCode.Count = model.Count;
                    redeemCode.RedeemVoucher = model.RedeemVoucher;
                    redeemCode.RedeemLink = model.RedeemLink;
                    redeemCode.UpdatorID = Identity.CMSUser.ID;
                    redeemCode.Updator = Identity.CMSUser.Name;
                    redeemCode.UpdateTime = DateTime.Now;
                    await RedeemCodeBusiness.Update(redeemCode);
                    model = redeemCode;
                }
                else
                {
                    model.Status = Mall.Enum.Status.Normal;
                    model.Creator = Identity.CMSUser.Name;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.CreateTime = DateTime.Now;
                    model.UpdateTime = DateTime.Now;
                    model.ExportCodeStatus = ExportCodeStatus.NotGenerat;
                    await RedeemCodeBusiness.Add(model);
                }
                if (IsInputCoupon)
                {
                    // 初始化投放券
                    var CardVoucherRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                    {
                        AddPutInCoupon = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity> {
                                new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity {
                                    CardVoucherRuleID = model.RedeemVoucher.VoucherRuleID,
                                    IsEPMaxGetInfinite = true,
                                    IsEDMaxGetInfinite = true,
                                    PutInChannelID = 13,
                                    StoreCount = model.Count,
                                    Type = Mc.CouponCenter.Enum.CardVoucherType.ExchangeVoucher,
                                    ThirdPartyID = model.ID,
                                    ThirdPartyName=model.Title,
                                    ThirdPartyItemID=""
                                }
                            },
                        MallID = model.MallID,
                        UserID = Identity.CMSUser.ID,
                        UserName = Identity.CMSUser.Name
                    });

                    string error = "";
                    if (CardVoucherRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        var voucher = CardVoucherRes.Data.ItemResult[model.ID.ToString()];
                        model.RedeemVoucher.PutInVoucherID = voucher.PutInID;
                        model.RedeemVoucher.PutInCount = model.Count;// 投放券数量
                        model.RedeemVoucher.RemainCount = model.RedeemVoucher.AvailableCount - model.Count;
                    }
                    else
                    {
                        model.Status = Mall.Enum.Status.Deleted;
                        error = CardVoucherRes.Message;
                        await RedeemCodeBusiness.Update(model);
                        return Json(new { success = false, message = CardVoucherRes.Message });
                    }
                    await RedeemCodeBusiness.Update(model);
                }

                return Json(new { success = true, ID = model.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        #endregion

        #region 查看
        /// <summary>
        /// 查看
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.RedeemCodeView)]
        public async Task<ViewResult> View(long mallID, long ID)
        {
            var model = await RedeemCodeBusiness.GetRedeemCodeDetail(ID);
            return View(model);
        }
        #endregion

        #region 兑换码导出
        /// <summary>
        /// 兑换码导出
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.RedeemCodeExport)]
        public async Task<FileResult> Export(long mallID, long ID)
        {
            //try
            //{
                #region 异步生成券码
                await VoucherCodeBusiness.GenerateCode(ID);
                #endregion

                DataTable dt = new DataTable();
                dt.Columns.Add("兑换码", typeof(string));
                var model = await RedeemCodeBusiness.GetRedeemCodeDetail(ID);

                var codeListCount = await VoucherCodeBusiness.VoucherCodeListCount(mallID, model.ID);
                if (codeListCount > 0)
                {
                    int count = (int)codeListCount / 100 + 1;// 分页
                    for (var index = 1; index < (count + 1); index++)
                    {
                        var codeList = await VoucherCodeBusiness.GetVoucherCodeList(mallID, model.ID, index, 100);
                        if (codeList != null && codeList.Count > 0)
                        {
                            // 已生成券码
                            var hasCodeList = codeList.Where(e => !string.IsNullOrEmpty(e.Code)).Select(e => e.Code).ToList();
                            // 未生成券码
                            var noCodeList = codeList.Where(e => string.IsNullOrEmpty(e.Code)).ToList();
                            if (noCodeList != null && noCodeList.Count() > 0)
                            {
                                // 生成券码
                                var word8CodeResponse = await Mc.UniqueCode.Client.UniqueCodeAPIClient.GetInstance.GetManayWord8ByIDsAsync(UniqueCode.Client.UCodeType.RedeemCode, noCodeList.Select(e => e.ID).ToList<long>());
                                if (word8CodeResponse.Code == UniqueCode.Code.CodeEnum.Success)
                                {
                                    hasCodeList.AddRange(word8CodeResponse.Data.Values);
                                    foreach (var word8Code in word8CodeResponse.Data)
                                    {
                                        await VoucherCodeBusiness.UpdateVoucherCodeVCode(word8Code.Key, word8Code.Value);
                                    }
                                }
                                else
                                {
                                    return null;
                                }
                            }
                            foreach (var vCode in hasCodeList)
                            {
                                DataRow dr = dt.NewRow();
                                dr["兑换码"] = vCode;
                                dt.Rows.Add(dr);
                            }
                        }
                    }
                }
                // 数量校验
                if (dt.Rows.Count < model.Count)
                {
                    return null;
                }
                var sheet = ExcelUtil.ExportWorkbook(dt/* model.Title+"_"+ DateTime.Now.ToString("yyyyMMdd")*/);
                // 修改兑换码导出状态
                await RedeemCodeBusiness.UpdateRedeemCodeExportStatus(ID, ExportCodeStatus.Exported);
                // 写入到客户端 
                System.IO.MemoryStream ms = new System.IO.MemoryStream();
                sheet.Write(ms);
                ms.Seek(0, SeekOrigin.Begin);
                return File(ms, "applicationnd.ms-excel", string.Format("{0}_{1}.xls", model.Title, DateTime.Now.ToString("yyyyMMdd")));
            //}
            //catch (Exception ex){
            //    return null;
            //}
        }
        #endregion

        #region 兑换码全局配置
       // [CheckPermission(PermissionList.RedeemCodeConfig)]
        public async Task<ActionResult> Config(long mallID)
        {
            var model =await RedeemCodeBusiness.GetRedeemCodeConfig(mallID);
            if (model == null)
            {
                model = new RedeemConfig() { 
                   MallID=mallID,
                };
            }
            return View(model);
        }
        /// <summary>
        ///保存兑换码全局配置
        /// </summary>
        /// <returns></returns>
        [ValidateInput(false)]
        public async Task<ActionResult> SaveConfig(RedeemConfig config)
        {
            config.UpdateTime = config.CreateTime = DateTime.Now;
            config.Creator = config.Updator = Identity.CMSUser.Name;
            config.CreatorID = config.UpdatorID = Identity.CMSUser.ID;
            var result = await RedeemCodeBusiness.UpdateOrInsertConfig(config);
            return Json(new { success = result.Item1, message = result.Item1 });
        }
        #endregion
    }
}