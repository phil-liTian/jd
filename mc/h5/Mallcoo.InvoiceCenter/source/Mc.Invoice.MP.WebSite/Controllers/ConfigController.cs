using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using Mc.InvoiceCenter.Entity;
using Mc.InvoiceCenter.Enum;
using Mc.InvoiceCenter.MP.Business;
using Mc.InvoiceCenter.MP.WebSite.Filter;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.InvoiceCenter.MP.WebSite.Controllers
{
    public class ConfigController : BaseController
    {
        #region 配置列表
        /// <summary>
        /// 配置列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.InvoiceConfig)]
        public ActionResult List(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        public async Task<ActionResult> ListView(long mallID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tuple = await InvoiceConfigBusiness.GetInvoiceConfigList(mallID, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(tuple.Item2);
        }
        #endregion

        #region 更改状态
        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<JsonResult> UpdateConfigStatus(long id, int status)
        {
            var config = await InvoiceConfigBusiness.GetInvoiceConfigById(id);
            if (config == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }
            config.UpdatorID = Identity.CMSUser.ID;
            config.Updator = Identity.CMSUser.Name;
            config.UpdateTime = DateTime.Now;
            if (status == 1)
            {
                config.Status = Mall.Enum.Status.Normal;
            }
            else if (status == 0)
            {
                config.Status = Mall.Enum.Status.Freezed;
            }
            else if (status == -1)
            {
                config.IsDel = true;
            }
            await InvoiceConfigBusiness.UpdateInvoiceConfigStatus(config);
            return JsonResult(new { success = true });
        }
        #endregion

        #region 新增/编辑配置
        /// <summary>
        /// 新增/编辑配置
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActionResult> EditConfig(long mallid, long? id)
        {
            var config = new InvoiceConfig
            {
                MallID = mallid,
                Platform = InvoicePlatform.ZS,
            };
            if (id.HasValue && id.Value > 0)
            {
                config = await InvoiceConfigBusiness.GetInvoiceConfigById(id.Value);
                // 清除缓存
                var cache_key = string.Format("{0}{1}{2}", "InvoiceConfig:", config.MallID, (int)config.BusinessType);
                Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = 1,
                    Method = "RemoveCache",
                    Args = new List<string> { cache_key, WebConfig.Cache_InvoiceCenter_DB }
                });
            }
            if (config.Company == null)
            {
                config.Company = new TaxCompany();
            }
            // 区域编码
            var regions = await InvoiceConfigBusiness.GetRegionList();
            ViewBag.ParentRegions = regions.Where(e => e.AreaLevel == 1).ToList();
            ViewBag.ChildRegions = regions.Where(e => e.AreaLevel == 2 || e.AreaLevel == 3).ToList();
            return View(config);
        }

        public async Task<JsonResult> DoConfigEdit(string formData)
        {
            var flag = false;

            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = Newtonsoft.Json.JsonConvert.DeserializeObject<InvoiceConfig>(formData);
                    // 判断该业务类型 是否已存在
                    if (await InvoiceConfigBusiness.IsBusinessExist(model.ID, model.BusinessType, model.MallID))
                    {
                        if (string.IsNullOrWhiteSpace(model.BusinessNumber))
                        {
                            return Json(new { success = flag, message = $"({model.BusinessType.GetDesc()})在本商场已有信息配置，请前往修改" });
                        }
                        if (await InvoiceConfigBusiness.IsBusinessNumberExist(model.ID, model.BusinessType, model.MallID, model.BusinessNumber))
                        {
                            return Json(new { success = false, message = $"({model.BusinessType.GetDesc()}:{model.BusinessNumber})在本商场已有该业务编号开票配置，请确认后提交" });
                        }
                    }

                    if (model.ID > 0)//编辑
                    {
                        var config = await InvoiceConfigBusiness.GetInvoiceConfigById(model.ID);
                        if (config == null)
                        {
                            return Json(new { success = flag, message = "编辑的配置不存在" });
                        }
                        // 校验
                        //var param = new
                        //{
                        //    mid = config.MallID,
                        //    appId = config.Account,
                        //    appSecret = config.Secret
                        //};
                        //if(config.Platform!= InvoicePlatform.PT)
                        //{
                        //    var res = await Task.Run(() =>
                        //    {
                        //        return MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                        //        {
                        //            MallID = DataDict.PlatformMapper[model.Platform],
                        //            Method = "GetToken",
                        //            Args = new List<string> { param.ToJson() }
                        //        });
                        //    });
                        //    if (res.Code != 1)
                        //    {
                        //        return Json(new { success = flag, message = "账号验证失败：" + res.Message });
                        //    }
                        //}
                        config.BusinessType = model.BusinessType;
                        config.Platform = model.Platform;
                        config.SalesTaxShorter = model.SalesTaxShorter;
                        config.SalesTaxShorter = model.SalesTaxShorter;
                        config.SalesTaxPhone = model.SalesTaxPhone;
                        config.MaxInvoiceAmount = model.MaxInvoiceAmount;
                        config.WxInvoiceConfig = null;
                        #region 开票时间限制
                        config.TimeLimitedType = model.TimeLimitedType;
                        config.TimeLimitedValue = model.TimeLimitedValue;
                        config.IsTimeLimited = model.IsTimeLimited;
                        #endregion
                        config.UpdateTime = DateTime.Now;
                        config.UpdatorID = Identity.CMSUser.ID;
                        config.Updator = Identity.CMSUser.Name;
                        config.BusinessNumber = model.BusinessNumber;
                        config.InvoiceDesc = model.InvoiceDesc;
                        config.OpenRemark = model.OpenRemark;
                        config.Remark = model.Remark;
                        config.Email = true;
                        config.SMS = model.SMS;
                        config.WeChat = model.WeChat;
                        config.Alipay = model.Alipay;
                        await InvoiceConfigBusiness.Update(config);
                        flag = true;
                    }
                    else//新增
                    {
                        return Json(new { success = flag, message = "请先验证账号或者注册账号" });
                    }
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = flag, message = ex.Message });
            }

            return Json(new { success = flag });
        }

        private static List<InvoicePlatform> Platforms = new List<InvoicePlatform>()
        {
            InvoicePlatform.ZS,
            InvoicePlatform.BW,
            InvoicePlatform.BWJS,
            InvoicePlatform.ZSUKEY
        };

        public async Task<JsonResult> DoTaxCompany(InvoiceConfig config)
        {
            // 判断该业务类型 是否已存在
            if (await InvoiceConfigBusiness.IsBusinessExist(config.ID, config.BusinessType, config.MallID))
            {
                if (string.IsNullOrWhiteSpace(config.BusinessNumber))
                {
                    return Json(new { success = false, message = $"({config.BusinessType.GetDesc()})在本商场已有信息配置，请前往修改" });
                }
                if (await InvoiceConfigBusiness.IsBusinessNumberExist(config.ID, config.BusinessType, config.MallID, config.BusinessNumber))
                {
                    return Json(new { success = false, message = $"({config.BusinessType.GetDesc()}:{config.BusinessNumber})在本商场已有该业务编号开票配置，请确认后提交" });
                }
            }
            // 校验
            var isValidate = true;
            var config_status = Status.Freezed;
            var msg = config.Platform == InvoicePlatform.PT ? "提交成功" : "校验成功";
            if (Platforms.Contains(config.Platform))
            {
                var check_result = await CheckToken(config);
                isValidate = check_result.Item1;
                if (isValidate)
                {
                    config_status = Status.Normal;
                }
                msg = isValidate ? msg : check_result.Item2;
            }
            else if (config.Platform == InvoicePlatform.PT)
            {
                var check_result = await RegisterCompany(config.Company);
                isValidate = check_result.Item1;
                if (isValidate)
                {
                    // -1 审核中
                    config_status = Status.Normal;
                    if (check_result.Item2 == "9004")
                    {
                        config_status = Status.Normal;
                    }
                }

                msg = isValidate ? msg : check_result.Item2;
            }
            else
            {
                config_status = Status.Normal;
            }
            var cid = config.ID;
            // 校验失败 不保存
            if (isValidate)
            {
                if (cid > 0)// 编辑
                {
                    var src_config = await InvoiceConfigBusiness.GetInvoiceConfigById(config.ID);
                    src_config.Status = config_status;
                    src_config.Account = config.Company.Account;
                    src_config.Secret = config.Company.Secret;
                    src_config.SalesTaxName = config.Company.SalesTaxName;
                    src_config.SalesTaxNo = config.Company.SalesTaxNo;
                    src_config.Platform = config.Platform;
                    src_config.PlatformName = config.Platform.GetDesc();
                    src_config.BusinessType = config.BusinessType;
                    src_config.BusinessTypeName = config.BusinessType.GetDesc();
                    src_config.Company = config.Company;
                    src_config.UpdateTime = DateTime.Now;
                    src_config.UpdatorID = Identity.CMSUser.ID;
                    src_config.IsValidate = isValidate;
                    src_config.Updator = Identity.CMSUser.Name;
                    src_config.WxInvoiceConfig = null;
                    src_config.BusinessNumber = config.BusinessNumber;
                    src_config.InvoiceDesc = config.InvoiceDesc;
                    src_config.Company.LinkMan = config.Company.LinkMan.ToNullTrim();
                    src_config.Company.SkrName = config.Company.SkrName.ToNullTrim();
                    src_config.Company.FhrName = config.Company.FhrName.ToNullTrim();
                    src_config.Company.InvoicingTypes = config.Company.InvoicingTypes;
                    src_config.Company.KprName = config.Company.KprName.ToNullTrim();
                    src_config.Company.InvoiceDeviceType = config.Company.InvoiceDeviceType.ToNullTrim();
                    src_config.Company.TaxDiskNo = config.Company.TaxDiskNo.ToNullTrim();
                    src_config.Company.InvoiceTypeCode = config.Company.InvoiceTypeCode.ToNullTrim();
                    src_config.Company.PreferentialMark = config.Company.PreferentialMark.ToNullTrim();
                    src_config.SaltValue = config.Company.SaltValue.ToNullTrim();
                    src_config.Company.DevAppKey = config.Company.DevAppKey.ToNullTrim();
                    src_config.Company.DevAppSecret = config.Company.DevAppSecret.ToNullTrim();
                    src_config.Company.InvoiceTerminalCode = config.Company.InvoiceTerminalCode.ToNullTrim();
                    src_config.Company.OrgCode = config.Company.OrgCode;
                    src_config.TaxVersion = config.TaxVersion.ToNullTrim();
                    src_config.Company.BankNo = config.Company.BankNo.ToNullTrim();
                    src_config.Company.BankName = config.Company.BankName.ToNullTrim();
                    src_config.Email = true;
                    await InvoiceConfigBusiness.Update(src_config);
                }
                else
                {
                    var src_config = new InvoiceConfig();
                    src_config.MallID = config.MallID;
                    src_config.Status = config_status;
                    src_config.Account = config.Company.Account;
                    src_config.Secret = config.Company.Secret;
                    src_config.SalesTaxName = config.Company.SalesTaxName;
                    src_config.SalesTaxNo = config.Company.SalesTaxNo;
                    src_config.Platform = config.Platform;
                    src_config.PlatformName = config.Platform.GetDesc();
                    src_config.BusinessType = config.BusinessType;
                    src_config.BusinessTypeName = config.BusinessType.GetDesc();
                    src_config.Company = config.Company;
                    src_config.UpdateTime = src_config.CreateTime = DateTime.Now;
                    src_config.UpdatorID = src_config.CreatorID = Identity.CMSUser.ID;
                    src_config.Updator = src_config.Creator = Identity.CMSUser.Name;
                    src_config.IsValidate = isValidate;
                    src_config.BusinessNumber = config.BusinessNumber;
                    src_config.InvoiceDesc = config.InvoiceDesc;
                    src_config.Company.LinkMan = config.Company.LinkMan.ToNullTrim();
                    src_config.Company.SkrName = config.Company.SkrName.ToNullTrim();
                    src_config.Company.FhrName = config.Company.FhrName.ToNullTrim();
                    src_config.Company.KprName = config.Company.KprName.ToNullTrim();
                    src_config.Company.InvoicingTypes = config.Company.InvoicingTypes;
                    src_config.Company.InvoiceDeviceType = config.Company.InvoiceDeviceType.ToNullTrim();
                    src_config.Company.TaxDiskNo = config.Company.TaxDiskNo.ToNullTrim();
                    src_config.Company.InvoiceTypeCode = config.Company.InvoiceTypeCode.ToNullTrim();
                    src_config.Company.PreferentialMark = config.Company.PreferentialMark.ToNullTrim();
                    src_config.SaltValue = config.Company.SaltValue.ToNullTrim();
                    src_config.Company.DevAppKey = config.Company.DevAppKey.ToNullTrim();
                    src_config.Company.DevAppSecret = config.Company.DevAppSecret.ToNullTrim();
                    src_config.Company.InvoiceTerminalCode = config.Company.InvoiceTerminalCode.ToNullTrim();
                    src_config.Company.OrgCode = config.Company.OrgCode;
                    src_config.TaxVersion = config.TaxVersion.ToNullTrim();
                    src_config.Company.BankNo = config.Company.BankNo.ToNullTrim();
                    src_config.Company.BankName = config.Company.BankName.ToNullTrim();
                    src_config.Email = true;
                    await InvoiceConfigBusiness.Insert(src_config);
                    cid = src_config.ID;
                }
            }
            return Json(new { success = isValidate, message = msg, id = cid, nsrmc = config.Company.SalesTaxName, nsrsbh = config.Company.SalesTaxNo });
        }

        /// <summary>
        /// 注册公司
        /// </summary>
        /// <param name="company"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> RegisterCompany(TaxCompany company)
        {
            if (string.IsNullOrEmpty(company.SalesTaxName) || string.IsNullOrEmpty(company.SalesTaxNo))
            {
                return new Tuple<bool, string>(false, "纳税人或纳税人识别号不能为空");
            }
            var param = new
            {
                SalesTaxNo = company.SalesTaxNo,
                SalesTaxName = company.SalesTaxName,
                LegalName = company.LegalName,
                LinkMan = company.LinkMan,
                LinkEmail = company.LinkEmail,
                LinkMobile = company.LinkMobile,
                RegionCode = company.RegionCode,
                CityName = company.CityName,
                Address = company.Address,
                PhotoBase64 = company.PhotoBase64
            };
            var res = await Task.Run(() =>
            {
                return MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = DataDict.PlatformMapper[InvoicePlatform.PT],
                    Method = "RegisterCompany",
                    Args = new List<string> { param.ToJson() }
                });
            });
            if (res.Code == 1)
            {
                return new Tuple<bool, string>(true, res.Data);
            }
            return new Tuple<bool, string>(false, res.Message);
        }

        /// <summary>
        /// 校验账号
        /// </summary>
        /// <param name="account"></param>
        /// <param name="secret"></param>
        /// <returns></returns>
        public async Task<JsonResult> CheckAccount(long mallID, string account, string secret)
        {
            if (string.IsNullOrEmpty(account) || string.IsNullOrEmpty(secret))
            {
                return Json(new { success = false, message = "账号或密码不能为空" });
            }

            var param = new
            {
                mid = mallID,
                appId = account,
                appSecret = secret
            };
            var res = await Task.Run(() =>
            {
                return MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = DataDict.PlatformMapper[InvoicePlatform.ZS],
                    Method = "GetToken",
                    Args = new List<string> { param.ToJson() }
                });
            });
            if (res.Code == 1)
            {
                return Json(new { success = true, data = res.Data.ToObject<SignToken>() });
            }
            return Json(new { success = false, message = res.Message });
        }
        #endregion

        #region 校验账号
        /// <summary>
        /// 中税校验
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> CheckToken(InvoiceConfig config)
        {
            var param = new
            {
                mid = config.MallID,
                appId = config.Company.Account,
                appSecret = config.Company.Secret
            };
            var res = await Task.Run(() =>
            {
                return MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = DataDict.PlatformMapper[config.Platform],
                    Method = "GetToken",
                    Args = new List<string> { param.ToJson() }
                });
            });
            if (res.Code == 1)
            {
                if (config.Platform == InvoicePlatform.ZS || config.Platform == InvoicePlatform.ZSUKEY)
                {
                    var data = res.Data.ToObject<SignToken>();
                    config.Company.SalesTaxName = data.nsrmc;
                    config.Company.SalesTaxNo = data.nsrsbh;
                }
                return new Tuple<bool, string>(true, "");
            }
            return new Tuple<bool, string>(false, res.Message);
        }



        #endregion
    }
}