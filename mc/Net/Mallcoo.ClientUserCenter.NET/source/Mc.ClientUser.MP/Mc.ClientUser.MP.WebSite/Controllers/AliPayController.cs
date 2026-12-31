using Mallcoo.PMS.Client;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business.AliPay;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Repository.AliPay;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.ClientUser.Util.AliPay;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public partial class AliPayController : BaseController
    {
        #region 自定义对象
        public class PageItem
        {
            /// <summary>
            /// 系统功能资源ID
            /// </summary>
            public int SysfunctionResID { get; set; }
            /// <summary>
            /// 名称
            /// </summary>
            public string Name { get; set; }
            /// <summary>
            /// 系统功能结果描述，如优惠>优惠分类>餐饮优惠，或自定义链接URL（页面上也叫打开内容）
            /// </summary>
            public string ResDesc { get; set; }
            /// <summary>
            /// 系统功能组件共用实体
            /// </summary>
            public object SysfunctionRes { get; set; }


        }

        public class PrivilegePageItem
        {
            /// <summary>
            /// 系统功能资源ID
            /// </summary>
            public int SysfunctionResID { get; set; }
            /// <summary>
            /// 名称
            /// </summary>
            public string Name { get; set; }
            /// <summary>
            /// 权益描述
            /// </summary>
            public string PrivilegeDesc { get; set; }
            /// <summary>
            /// 权益开始时间
            public DateTime PrivilegeStartTime { get; set; }
            /// <summary>
            /// 权益结束时间
            /// </summary>
            public DateTime PrivilegeEndTime { get; set; }
            /// <summary>
            /// 系统功能结果描述，如优惠>优惠分类>餐饮优惠，或自定义链接URL（页面上也叫打开内容）
            /// </summary>
            public string ResDesc { get; set; }
            /// <summary>
            /// 系统功能组件共用实体
            /// </summary>
            public object SysfunctionRes { get; set; }
        }
        #endregion

        #region 仓储
        private static AliPayCRMConfigRepo aliPayCRMConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AliPayCRMConfigRepo>();
            }
        }
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private static MemberCardConfigSNSRepo memberCardConfigSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigSNSRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        #endregion

        [CheckPermission(PermissionList.AliPayMemberCardConfig)]
        public async Task<ActionResult> AliPayMemberCardConfig(long mallId)
        {
            var aliPayCRMConfig = await aliPayCRMConfigRepo.GetAsync(t => t.MallID == mallId);
            ViewBag.AliPayCRMConfig = aliPayCRMConfig;
            ViewBag.MallID = mallId;
            await FillCardVersionView(mallId, aliPayCRMConfig);
            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.AliPayMemberCardConfigEdit)]
        public async Task<JsonResult> AliPayCRMConfigDoEdit(string formData, string resListData, string resActionListData, string resPrivilegeListData)
        {
            try
            {
                var model = JsonConvert.DeserializeObject<AliPayCRMConfig>(formData, settings);
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                {
                    return Json(new { success = false, err = "没有权限" });
                }

                var (existingCardConfig, resolveError) = await AliPayConfigSaveBusiness.ResolveAsync(model, LoadConfigForSaveAsync);
                if (resolveError != null)
                {
                    return Json(new { success = false, err = resolveError });
                }
                var isNewCardUi = existingCardConfig == null
                    || AliPayCardRules.IsNewUi(existingCardConfig.CardVersion, existingCardConfig.UpgradeStatus);

                List<PageItem> resList = null;
                List<PageItem> resActionList = null;
                List<PrivilegePageItem> resPrivilegeList = null;
                if (!string.IsNullOrEmpty(resListData) && resListData != "[]")
                {
                    resList = JsonConvert.DeserializeObject<List<PageItem>>(resListData, settings);
                }
                if (!string.IsNullOrEmpty(resActionListData) && resActionListData != "[]")
                {
                    resActionList = JsonConvert.DeserializeObject<List<PageItem>>(resActionListData, settings);
                }
                if (!string.IsNullOrEmpty(resPrivilegeListData) && resPrivilegeListData != "[]")
                {
                    resPrivilegeList = JsonConvert.DeserializeObject<List<PrivilegePageItem>>(resPrivilegeListData, settings);
                }

                List<SysfunctionResModel> resModelList = new List<SysfunctionResModel>();
                List<SysFunctionRes> sysList = new List<SysFunctionRes>();
                List<SysFunctionRes> sysActionList = new List<SysFunctionRes>();
                List<SysFunctionResPrivilege> sysPrivilegeList = new List<SysFunctionResPrivilege>();
                //自定义入口列表
                if (resList != null && resList.Count > 0)
                {
                    foreach (var item in resList)
                    {
                        if (item.SysfunctionRes != null)
                        {
                            var tRes = JsonConvert.DeserializeObject<SysfunctionRes>(item.SysfunctionRes.ToString());
                            tRes.ID = item.SysfunctionResID;
                            tRes.MallID = model.MallID;

                            var resModel = ModelConverter.ConvertObject<SysfunctionRes, SysfunctionResModel>(tRes);
                            resModelList.Add(resModel);
                        }
                    }

                    if (resModelList != null && resModelList.Count > 0)
                    {
                        Mc.Mall.Service.ContractModel.UpdateSysfunctionResRequest request = new Mall.Service.ContractModel.UpdateSysfunctionResRequest()
                        {
                            UpdateList = resModelList
                        };


                        var response = Mc.Mall.Client.APIClient.GetInstance.UpdateSysfunctionRes(request);
                        if (response.Code == 1)
                        {
                            var responseList = response.Data;

                            int index = 0;
                            if (responseList != null && responseList.Count > 0)
                            {
                                foreach (var item in resList)
                                {
                                    if (item.SysfunctionRes != null)
                                    {
                                        sysList.Add(new SysFunctionRes()
                                        {
                                            SysfunctionResID = responseList[index],
                                            Name = item.Name,
                                            ResDesc = item.ResDesc
                                        });
                                        index++;
                                    }
                                    else
                                    {
                                        sysList.Add(new SysFunctionRes()
                                        {
                                            SysfunctionResID = item.SysfunctionResID,
                                            Name = item.Name,
                                            ResDesc = item.ResDesc
                                        });
                                    }
                                }
                            }
                        }
                        else
                        {
                            return Json(new { success = false, err = response.Message });
                        }
                    }
                    else
                    {
                        foreach (var item in resList)
                        {
                            sysList.Add(new SysFunctionRes()
                            {
                                SysfunctionResID = item.SysfunctionResID,
                                Name = item.Name,
                                ResDesc = item.ResDesc
                            });
                        }
                    }
                }
                //卡行动点列表
                if (resActionList != null && resActionList.Count > 0)
                {
                    resModelList = new List<SysfunctionResModel>();
                    foreach (var item in resActionList)
                    {
                        if (item.SysfunctionRes != null)
                        {
                            var tRes = JsonConvert.DeserializeObject<SysfunctionRes>(item.SysfunctionRes.ToString());
                            tRes.ID = item.SysfunctionResID;
                            tRes.MallID = model.MallID;

                            var resModel = ModelConverter.ConvertObject<SysfunctionRes, SysfunctionResModel>(tRes);
                            resModelList.Add(resModel);
                        }
                    }

                    if (resModelList != null && resModelList.Count > 0)
                    {
                        Mc.Mall.Service.ContractModel.UpdateSysfunctionResRequest request = new Mall.Service.ContractModel.UpdateSysfunctionResRequest()
                        {
                            UpdateList = resModelList
                        };


                        var response = Mc.Mall.Client.APIClient.GetInstance.UpdateSysfunctionRes(request);
                        if (response.Code == 1)
                        {
                            var responseList = response.Data;

                            int index = 0;
                            if (responseList != null && responseList.Count > 0)
                            {
                                foreach (var item in resActionList)
                                {
                                    if (item.SysfunctionRes != null)
                                    {
                                        sysActionList.Add(new SysFunctionRes()
                                        {
                                            SysfunctionResID = responseList[index],
                                            Name = item.Name,
                                            ResDesc = item.ResDesc
                                        });
                                        index++;
                                    }
                                    else
                                    {
                                        sysActionList.Add(new SysFunctionRes()
                                        {
                                            SysfunctionResID = item.SysfunctionResID,
                                            Name = item.Name,
                                            ResDesc = item.ResDesc
                                        });
                                    }
                                }
                            }
                        }
                        else
                        {
                            return Json(new { success = false, err = response.Message });
                        }
                    }
                    else
                    {
                        foreach (var item in resActionList)
                        {
                            sysActionList.Add(new SysFunctionRes()
                            {
                                SysfunctionResID = item.SysfunctionResID,
                                Name = item.Name,
                                ResDesc = item.ResDesc
                            });
                        }
                    }
                }
                //外部权益列表
                if (resPrivilegeList != null && resPrivilegeList.Count > 0)
                {
                    resModelList = new List<SysfunctionResModel>();
                    foreach (var item in resPrivilegeList)
                    {
                        if (item.SysfunctionRes != null)
                        {
                            var tRes = JsonConvert.DeserializeObject<SysfunctionRes>(item.SysfunctionRes.ToString());
                            tRes.ID = item.SysfunctionResID;
                            tRes.MallID = model.MallID;

                            var resModel = ModelConverter.ConvertObject<SysfunctionRes, SysfunctionResModel>(tRes);
                            resModelList.Add(resModel);
                        }
                    }

                    if (resModelList != null && resModelList.Count > 0)
                    {
                        Mc.Mall.Service.ContractModel.UpdateSysfunctionResRequest request = new Mall.Service.ContractModel.UpdateSysfunctionResRequest()
                        {
                            UpdateList = resModelList
                        };


                        var response = Mc.Mall.Client.APIClient.GetInstance.UpdateSysfunctionRes(request);
                        if (response.Code == 1)
                        {
                            var responseList = response.Data;

                            int index = 0;
                            if (responseList != null && responseList.Count > 0)
                            {
                                foreach (var item in resPrivilegeList)
                                {
                                    if (item.SysfunctionRes != null)
                                    {
                                        sysPrivilegeList.Add(new SysFunctionResPrivilege()
                                        {
                                            SysfunctionResID = responseList[index],
                                            Name = item.Name,
                                            PrivilegeDesc = item.PrivilegeDesc,
                                            PrivilegeStartTime = item.PrivilegeStartTime,
                                            PrivilegeEndTime = item.PrivilegeEndTime,
                                            ResDesc = item.ResDesc
                                        });
                                        index++;
                                    }
                                    else
                                    {
                                        sysPrivilegeList.Add(new SysFunctionResPrivilege()
                                        {
                                            SysfunctionResID = item.SysfunctionResID,
                                            Name = item.Name,
                                            PrivilegeDesc = item.PrivilegeDesc,
                                            PrivilegeStartTime = item.PrivilegeStartTime,
                                            PrivilegeEndTime = item.PrivilegeEndTime,
                                            ResDesc = item.ResDesc
                                        });
                                    }
                                }
                            }
                        }
                        else
                        {
                            return Json(new { success = false, err = response.Message });
                        }
                    }
                    else
                    {
                        foreach (var item in resPrivilegeList)
                        {
                            sysPrivilegeList.Add(new SysFunctionResPrivilege()
                            {
                                SysfunctionResID = item.SysfunctionResID,
                                Name = item.Name,
                                PrivilegeDesc = item.PrivilegeDesc,
                                PrivilegeStartTime = item.PrivilegeStartTime,
                                PrivilegeEndTime = item.PrivilegeEndTime,
                                ResDesc = item.ResDesc
                            });
                        }
                    }
                }

                if (isNewCardUi)
                {
                    var prepared = await PrepareTemplateImagesAsync(model.MallID, model.UnifiedBackgroundImage);
                    if (prepared.Error != null) return Json(new { success = false, err = prepared.Error });
                    existingCardConfig = await LoadConfigForSaveAsync(model.MallID, model.ID);
                    if (existingCardConfig == null || AliPayCardRules.IsSaveBlocked(existingCardConfig.UpgradeStatus)
                        || !AliPayCardRules.IsNewUi(existingCardConfig.CardVersion, existingCardConfig.UpgradeStatus))
                        return Json(new { success = false, err = "配置状态已变化，请刷新页面后重试" });
                    model.ID = existingCardConfig.ID;
                    model.UnifiedBackgroundImage = prepared.Config.UploadedBackgroundImageUrl;
                    AliPayTemplateImageBusiness.CopyUploads(prepared.Config, model);
                }

                var templateRequest = new SaveAliPayProjectTemplateRequest
                {
                    MallID = model.MallID,
                    UnifiedBackgroundImage = model.UnifiedBackgroundImage,
                    CardNoShowWays = model.CardNoShowWays,
                    IsDiyCardTitile = model.IsDiyCardTitile,
                    DiyCardTitle = model.DiyCardTitle,
                    IsShowInfoBar = model.IsShowInfoBar,
                    InfoShowContent = model.InfoShowContent,
                    SysFunctionResList = sysList == null ? null : ModelConverter.ConvertObject<List<SysFunctionRes>, List<SysFunctionResModel>>(sysList),
                    SysFunctionResActionList = sysActionList == null ? null : ModelConverter.ConvertObject<List<SysFunctionRes>, List<SysFunctionResModel>>(sysActionList)
                };
                var isThirdCRM = await IsThirdCRMAsync(model.MallID);
                var beforeCard = existingCardConfig == null ? null : CopyCardDetail(existingCardConfig);
                var savedConfig = existingCardConfig ?? model;
                var saveError = await AliPayConfigSaveBusiness.SaveAsync(savedConfig, 2, templateRequest, async () =>
                {
                    AliPayConfigSaveBusiness.MergeCardDetailFields(savedConfig, model, isNewCardUi,
                        sysList != null && sysList.Count > 0 ? sysList : null,
                        sysActionList != null && sysActionList.Count > 0 ? sysActionList : null,
                        sysPrivilegeList != null && sysPrivilegeList.Count > 0 ? sysPrivilegeList : null);
                    if (existingCardConfig != null)
                    {
                        savedConfig.UpdatorID = Identity.CMSUser.ID;
                        savedConfig.Updator = Identity.CMSUser.Name;
                        var writeError = await SaveConfigWithCasAsync(existingCardConfig, savedConfig, isThirdCRM);
                        if (writeError != null) return writeError;
                        await ApplyAutoRecheck(savedConfig);
                    }
                    else
                    {
                        savedConfig.CreatorID = Identity.CMSUser.ID;
                        savedConfig.Creator = Identity.CMSUser.Name;
                        await aliPayCRMConfigRepo.InsertAsync(savedConfig);
                    }
                    await WriteConfigChangeLog(model.MallID, 2, CardDetailChanges(beforeCard, savedConfig), true, null);
                    return null;
                }, isNewCardUi ? NotifyAliPayConfigAsync : ClientUser.Service.Client.APIClient.GetInstance.MemberCardConfigNotifyAsync,
                    isThirdCRM: isThirdCRM);
                if (saveError != null)
                {
                    await WriteConfigChangeLog(model.MallID, 2, CardDetailChanges(beforeCard, model), false, saveError);
                    return Json(new { success = false, err = saveError });
                }

                if (!isNewCardUi)
                {
                var memberConfigList = await memberCardConfigRepo.GetListAsync(t => t.MallID == model.MallID && t.Status == Status.Normal);

                if (memberConfigList != null && memberConfigList.Count > 0)
                {
                    foreach (var item in memberConfigList)
                    {
                        //推送口碑
                        Service.ContractModel.MemberCardConfigNotifyRequest request = new Service.ContractModel.MemberCardConfigNotifyRequest
                        {
                            MallID = item.MallID.Value,
                            MemberCardConfigID = item.ID,
                            Act = 2
                        };

                        var benefitList = Mc.Util.ModelConverter.ConvertObject<List<SysFunctionResPrivilege>, List<Service.ContractModel.AliPayMemberBenefitModel>>(sysPrivilegeList);

                        Service.ContractModel.AliPayMemberBenefitRequest apRequest = new Service.ContractModel.AliPayMemberBenefitRequest
                        {
                            MallID = item.MallID.Value,
                            MemberCardConfigID = item.ID,
                            BenefitList = benefitList
                        };
                        try
                        {
                            var response = await ClientUser.Service.Client.APIClient.GetInstance.MemberCardConfigNotifyAsync(request);
                            if (response.Code == 1)
                            {
                                await ClientUser.Service.Client.APIClient.GetInstance.AliPayMemberBenefitAsync(apRequest);
                            }
                        }
                        catch { }
                    }

                }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            return Json(new { success = true });
        }

        /// <summary>
        /// 支付宝开卡配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.AliPayMemberCardConfig)]
        public async Task<ActionResult> AliPayOpenCardConfig(long mallId)
        {
            var aliPayCRMConfig = await aliPayCRMConfigRepo.GetAsync(t => t.MallID == mallId, readPreference: ReadPreference.Primary);
            ViewBag.AliPayCRMConfig = aliPayCRMConfig;
            ViewBag.MallID = mallId;
            await FillCardVersionView(mallId, aliPayCRMConfig);

            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == mallId);
            ViewBag.MallConfig = mallConfig;

            var memberConfigList = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallId && t.Status == Status.Normal, sortExp: t => t.CardLevel, sortType: SortType.Ascending, readPreference: ReadPreference.Primary);
            if (memberConfigList != null && memberConfigList.Count > 0)
            {
                ViewBag.MemberCardConfigList = memberConfigList;
                ViewBag.MemberCardConfigSNSList = await LoadAliPayTemplates(mallId, memberConfigList.Select(t => t.ID), (int)AliPayCardVersion.V3_0);
            }
            ViewBag.NativeOpenCardLink = await AliPayNativeOpenCardLinkBuilder.BuildAsync(mallId, aliPayCRMConfig,
                memberConfigList, (List<MemberCardConfigSNS>)ViewBag.MemberCardConfigSNSList, (string)ViewBag.ProjectTemplateId);
            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.AliPayMemberCardConfigEdit)]
        public async Task<JsonResult> AliPayOpenCardConfigDoEdit(string formData)
        {
            try
            {
                var model = JsonConvert.DeserializeObject<AliPayCRMConfig>(formData, settings);
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                {
                    return Json(new { success = false, err = "没有权限" });
                }
                var urlError = ValidateRedirect(model);
                if (urlError != null)
                {
                    return Json(new { success = false, err = urlError });
                }
                var (existingOpenConfig, resolveError) = await AliPayConfigSaveBusiness.ResolveAsync(model, LoadConfigForSaveAsync);
                if (resolveError != null)
                {
                    return Json(new { success = false, err = resolveError });
                }
                var isThirdCRM = await IsThirdCRMAsync(model.MallID);
                var beforeOpen = existingOpenConfig == null ? null : CopyOpenCard(existingOpenConfig);
                var savedConfig = existingOpenConfig ?? AliPayConfigSaveBusiness.CreateOpenCardConfig(model);
                var saveError = await AliPayConfigSaveBusiness.SaveAsync(savedConfig, 1, null, async () =>
                {
                    AliPayConfigSaveBusiness.MergeOpenCardFields(savedConfig, model);
                    if (existingOpenConfig != null)
                    {
                        savedConfig.UpdatorID = Identity.CMSUser.ID;
                        savedConfig.Updator = Identity.CMSUser.Name;
                        var writeError = await SaveConfigWithCasAsync(existingOpenConfig, savedConfig, isThirdCRM);
                        if (writeError != null) return writeError;
                    }
                    else
                    {
                        savedConfig.CreatorID = Identity.CMSUser.ID;
                        savedConfig.Creator = Identity.CMSUser.Name;
                        await aliPayCRMConfigRepo.InsertAsync(savedConfig);
                    }
                    await WriteConfigChangeLog(model.MallID, 1, OpenCardChanges(beforeOpen, savedConfig), true, null);
                    return null;
                }, AliPayCardRules.IsNewUi(savedConfig.CardVersion, savedConfig.UpgradeStatus)
                    ? NotifyAliPayConfigAsync : ClientUser.Service.Client.APIClient.GetInstance.MemberCardConfigNotifyAsync,
                    isThirdCRM: isThirdCRM);
                if (saveError != null)
                {
                    await WriteConfigChangeLog(model.MallID, 1, OpenCardChanges(beforeOpen, model), false, saveError);
                    return Json(new { success = false, err = saveError });
                }
                if (AliPayCardRules.ResolveCardVersion(true, savedConfig.CardVersion) == (int)AliPayCardVersion.V3_1)
                {
                    return Json(new { success = true });
                }

                var memberConfigList = await memberCardConfigRepo.GetListAsync(t => t.MallID == model.MallID && t.Status == Status.Normal);

                if (memberConfigList != null && memberConfigList.Count > 0)
                {
                    foreach (var item in memberConfigList)
                    {
                        //推送口碑
                        Service.ContractModel.MemberCardConfigNotifyRequest request = new Service.ContractModel.MemberCardConfigNotifyRequest
                        {
                            MallID = item.MallID.Value,
                            MemberCardConfigID = item.ID,
                            Act = 2
                        };

                        try
                        {
                            var response = await ClientUser.Service.Client.APIClient.GetInstance.MemberCardConfigNotifyAsync(request);
                        }
                        catch { }
                    }
                    #region 支付宝开卡表单设置推送

                    var cardVersion = AliPayCardRules.ResolveCardVersion(true, savedConfig.CardVersion);
                    var mccsnsList = await LoadAliPayTemplates(model.MallID, memberConfigList.Select(t => t.ID), cardVersion);
                    if (mccsnsList != null && mccsnsList.Count > 0)
                    {
                        var requiredList = new List<string>();
                        var optionalList = new List<string>();
                        if (model.AliPayOpenCardFieldList != null && model.AliPayOpenCardFieldList.Count > 0)
                        {
                            foreach (var item in model.AliPayOpenCardFieldList)
                            {
                                var fieldName = "";
                                switch (item.Field)
                                {
                                    case AliPayOpenCardField.Mobile:
                                        fieldName = "OPEN_FORM_FIELD_MOBILE";
                                        break;
                                    case AliPayOpenCardField.Gender:
                                        fieldName = "OPEN_FORM_FIELD_GENDER";
                                        break;
                                    case AliPayOpenCardField.UserName:
                                        fieldName = "OPEN_FORM_FIELD_NAME";
                                        break;
                                    case AliPayOpenCardField.Birthday:
                                        fieldName = "OPEN_FORM_FIELD_BIRTHDAY_WITH_YEAR";
                                        break;
                                    case AliPayOpenCardField.IDNum:
                                        fieldName = "OPEN_FORM_FIELD_IDCARD";
                                        break;
                                    case AliPayOpenCardField.Email:
                                        fieldName = "OPEN_FORM_FIELD_EMAIL";
                                        break;
                                    case AliPayOpenCardField.Address:
                                        fieldName = "OPEN_FORM_FIELD_ADDRESS";
                                        break;
                                };
                                if (item.IsMust && item.IsOpenCard)
                                {
                                    requiredList.Add(fieldName);
                                }
                                else if (!item.IsMust && item.IsOpenCard)
                                {
                                    optionalList.Add(fieldName);
                                }
                            }
                        }

                        var formError = (string)null;
                        foreach (var item in mccsnsList)
                        {
                            var bizContent = "";
                            dynamic ss = new
                            {
                                template_id = item.RefID,
                                fields = new
                                {
                                    required = new
                                    {
                                        common_fields = requiredList.ToArray()
                                    },
                                    optional = new
                                    {
                                        common_fields = optionalList.ToArray()
                                    }
                                }
                            };
                            bizContent = JsonConvert.SerializeObject(ss);
                            OPService.ContractModel.Ali.AliRequest aliRequest = new OPService.ContractModel.Ali.AliRequest()
                            {
                                MallID = item.MallID,
                                BizContent = bizContent
                            };

                            try
                            {
                                ///支付宝开卡表单设置
                                var response = await Mc.OPService.Client.APIClient.GetInstance.CardFormTemplateSetAsync(aliRequest);
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Trace.TraceError("支付宝开卡表单同步失败。MallID=" + item.MallID + " " + ex);
                                if (cardVersion == (int)AliPayCardVersion.V3_1)
                                {
                                    formError = string.IsNullOrWhiteSpace(ex.Message) ? "支付宝开卡表单同步失败" : ex.Message;
                                }
                            }
                        }
                        if (formError != null)
                        {
                            return Json(new { success = false, err = formError });
                        }
                    }

                    #endregion
                }



            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            return Json(new { success = true });
        }
        /// <summary>
        /// 支付宝会员卡模板编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mccSnsDataList"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.AliPayMemberCardConfigEdit)]
        public async Task<JsonResult> DoEditAlipayTemplateID(long mallID, string mccSnsDataList)
        {
            if (mallID <= 0 || !CheckLoginUtil.CheckCurrentUserHasMallPermission(mallID, Identity.CMSUser))
                return Json(new { success = false, err = "没有权限" });
            try
            {
                if (string.IsNullOrEmpty(mccSnsDataList) || mccSnsDataList == "[]")
                {
                    return Json(new { success = true });
                }
                var mccSnsList = JsonConvert.DeserializeObject<List<Entity.MemberCardConfigSNS>>(mccSnsDataList, settings);
                if (mccSnsList == null || mccSnsList.Count == 0)
                {
                    return Json(new { success = true });
                }

                var mccList = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                if (mccList == null || mccList.Count == 0)
                {
                    return Json(new { success = true });
                }

                var gradeIds = mccList.Select(t => t.ID).ToArray();
                foreach (var item in mccSnsList)
                {
                    if (item == null || item.ID < 0 || item.MemberCardConfigID <= 0 || !gradeIds.Contains(item.MemberCardConfigID))
                        return Json(new { success = false, err = "等级模板关联无效，请刷新后重试" });
                    if (item.ID > 0 && await memberCardConfigSNSRepo.GetAsync(
                        MemberCardConfigSNSRepo.AliPayGradeTemplateEditFilter(mallID, item.ID, gradeIds),
                        readPreference: ReadPreference.Primary) == null)
                        return Json(new { success = false, err = "该记录不是可编辑的3.0等级模板，请刷新后重试" });
                }

                List<Entity.MemberCardConfigSNS> newMccSnsList = new List<Entity.MemberCardConfigSNS>();
                foreach (var item in mccSnsList)
                {
                    if (item.ID == 0)
                    {
                        var mcc = mccList.FirstOrDefault(t => t.ID == item.MemberCardConfigID);
                        if (mcc == null)
                        {
                            continue;
                        }

                        newMccSnsList.Add(new Entity.MemberCardConfigSNS()
                        {
                            MallID = mallID,
                            SNSType = SNSType.AliPay,
                            RefID = item.RefID,
                            MemberCardConfigID = mcc.ID
                        });

                        continue;
                    }
                    
                    var updated = await memberCardConfigSNSRepo.FindOneAndUpdateAsync(
                        MemberCardConfigSNSRepo.AliPayGradeTemplateEditFilter(mallID, item.ID, gradeIds),
                        MemberCardConfigSNSRepo.Update.Set(t => t.RefID, item.RefID));
                    if (updated == null) return Json(new { success = false, err = "等级模板关联已变化，请刷新后重试" });
                }

                //新增
                if (newMccSnsList?.Count > 0)
                {
                    await memberCardConfigSNSRepo.InsertBatchAsync(newMccSnsList);
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            return Json(new { success = true });
        }

        [HttpPost]
        [CheckPermission(PermissionList.AliPayMemberCardConfigEdit)]
        public async Task<JsonResult> AliPayAdvancedConfigDoEdit(long id, long mallId, bool enableAliPayPointMultiple, bool enableAliPayPointExpireNotify)
        {
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(mallId, Identity.CMSUser))
            {
                return Json(new { success = false, err = "没有权限" });
            }
            if (await IsThirdCRMAsync(mallId))
            {
                return Json(new { success = false, err = "第三方 CRM 不支持高级配置" });
            }
            var config = await aliPayCRMConfigRepo.GetAsync(t => t.ID == id && t.MallID == mallId);
            if (config == null || !AliPayCardRules.IsNewUi(config.CardVersion, config.UpgradeStatus))
            {
                return Json(new { success = false, err = "高级配置仅适用于 3.1" });
            }
            if (AliPayCardRules.IsSaveBlocked(config.UpgradeStatus))
            {
                return Json(new { success = false, err = "升级处理中，暂不能保存" });
            }
            var before = CopyAdvanced(config);
            var expectedCardVersion = config.CardVersion;
            var expectedUpgradeStatus = config.UpgradeStatus;
            var expectedUpdateTime = config.UpdateTime;
            config.EnableAliPayPointMultiple = enableAliPayPointMultiple;
            config.EnableAliPayPointExpireNotify = enableAliPayPointExpireNotify;
            config.UpdatorID = Identity.CMSUser.ID;
            config.Updator = Identity.CMSUser.Name;
            config.UpdateTime = DateTime.Now;
            try
            {
                // 定向更新不经过平台 BzLog，审计依赖 AliPayCardConfigChangeLog
                // 存量文档可能缺失 CardVersion，放宽为「等于期望值或字段缺失」。
                var advancedFilter = Builders<AliPayCRMConfig>.Filter.And(
                    Builders<AliPayCRMConfig>.Filter.Eq(t => t.ID, config.ID),
                    Builders<AliPayCRMConfig>.Filter.Eq(t => t.MallID, mallId),
                    Builders<AliPayCRMConfig>.Filter.Eq(t => t.UpgradeStatus, expectedUpgradeStatus),
                    Builders<AliPayCRMConfig>.Filter.Or(
                        Builders<AliPayCRMConfig>.Filter.Eq(t => t.CardVersion, expectedCardVersion),
                        Builders<AliPayCRMConfig>.Filter.Exists(t => t.CardVersion, false)),
                    Builders<AliPayCRMConfig>.Filter.Eq(t => t.UpdateTime, expectedUpdateTime));
                var result = await aliPayCRMConfigRepo.UpdateOneAsync(
                    advancedFilter,
                    Builders<AliPayCRMConfig>.Update
                        .Set(t => t.EnableAliPayPointMultiple, config.EnableAliPayPointMultiple)
                        .Set(t => t.EnableAliPayPointExpireNotify, config.EnableAliPayPointExpireNotify)
                        .Set(t => t.UpdatorID, config.UpdatorID)
                        .Set(t => t.Updator, config.Updator)
                        .Set(t => t.UpdateTime, config.UpdateTime));
                if (result == null || result.MatchedCount == 0)
                {
                    var conflictMessage = "配置已变化，请刷新后重试";
                    await WriteConfigChangeLog(mallId, 3, AdvancedChanges(before, config), false, conflictMessage);
                    return Json(new { success = false, err = conflictMessage });
                }

                await WriteConfigChangeLog(mallId, 3, AdvancedChanges(before, config), true, null);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                await WriteConfigChangeLog(mallId, 3, AdvancedChanges(before, config), false, ex.Message);
                return Json(new { success = false, err = "保存失败" });
            }
        }

        private async Task FillCardVersionView(long mallId, AliPayCRMConfig config)
        {
            var version = config == null ? (int)AliPayCardVersion.V3_1 : config.CardVersion;
            var status = config == null ? (int)AliPayCardUpgradeStatus.None : config.UpgradeStatus;
            ViewBag.IsNewUi = AliPayCardRules.IsNewUi(version, status);
            ViewBag.IsThirdCRM = await IsThirdCRMAsync(mallId);
            ViewBag.IsSaveBlocked = config != null && AliPayCardRules.IsSaveBlocked(status);
            ViewBag.ShowUpgradeBanner = AliPayCardRules.ShowsUpgradeBanner(status);
            ViewBag.UpgradeBanner = UpgradeBanner(status);
            var mall = await RepositoryContainer.Resolve<MallRepo>().GetAsync(t => t.ID == mallId);
            ViewBag.MallName = mall == null ? "" : mall.Name;
            ViewBag.UpgradeStatus = status;
            var editStore = new AliPayProjectTemplateEditStore();
            var editConfig = await editStore.GetConfigAsync(mallId);
            var task = editConfig?.UpgradeTaskID > 0 ? await editStore.GetTaskAsync(editConfig.UpgradeTaskID) : null;
            var projects = await editStore.GetTemplatesAsync(mallId);
            var project = projects?.Count == 1 ? projects[0] : null;
            var editError = projects == null || projects.Count > 1 ? "项目模板关联异常，请先核对重复记录"
                : AliPayProjectTemplateEditRules.ValidateState(editConfig, task, DateTime.Now);
            if (editError == null && AliPayProjectTemplateEditRules.IsPreparation(editConfig)
                && task.DispatchLease != null && (!task.LeaseExpiresAt.HasValue || task.LeaseExpiresAt > DateTime.Now))
                editError = "任务正在调度中，请稍后重试";
            ViewBag.ProjectTemplateId = project?.RefID ?? "";
            ViewBag.ProjectTemplateRecordId = project?.ID ?? 0L;
            ViewBag.ProjectTemplateUpgradeTaskId = editConfig?.UpgradeTaskID ?? 0L;
            ViewBag.CanEditProjectTemplate = editError == null;
            ViewBag.ProjectTemplateEditError = editError;
            ViewBag.HasProjectTemplateEditPermission = CheckLoginUtil.IsHasPermission(PermissionList.AliPayMemberCardConfigEdit);
        }

        private static async Task<bool> IsThirdCRMAsync(long mallId)
        {
            var setting = await RepositoryContainer.Resolve<MallCardSettingRepo>().GetAsync(
                t => t.MallID == mallId, includeFieldExp: t => new { t.IsThirdCRM, t.CRMType });
            return AliPayAdvancedConfigRules.IsThirdCRM(setting);
        }

        private static string UpgradeBanner(int status)
        {
            if (status == (int)AliPayCardUpgradeStatus.PendingCheck)
            {
                return "已加入升级名单，点击【检查配置】开始";
            }
            if (status == (int)AliPayCardUpgradeStatus.WaitingConfig)
            {
                return "配置未完成，请按提示补齐后检查";
            }
            if (status == (int)AliPayCardUpgradeStatus.Configured)
            {
                return "配置已就绪，可开始升级";
            }
            if (status == (int)AliPayCardUpgradeStatus.Upgrading)
            {
                return "升级处理中";
            }
            if (status == (int)AliPayCardUpgradeStatus.Paused)
            {
                return "升级已暂停";
            }
            if (status == (int)AliPayCardUpgradeStatus.Failed)
            {
                return "升级失败，请联系研发处理";
            }
            return "";
        }

        private static string ValidateRedirect(AliPayCRMConfig model)
        {
            if (model.KouBeiOpenCardRedirect == AliPayOpenCardRedirectType.DiyUrl && !IsHttpUrl(model.RedirectUrl))
            {
                return "跳转地址必须以 http:// 或 https:// 开头";
            }
            if (model.CloudMallOpenCardRedirect == AliPayOpenCardRedirectType.DiyUrl && !IsHttpUrl(model.CloudMallRedirectUrl))
            {
                return "跳转地址必须以 http:// 或 https:// 开头";
            }
            return null;
        }

        private async Task<List<MemberCardConfigSNS>> LoadAliPayTemplates(long mallId, IEnumerable<long> cardIds, int cardVersion)
        {
            var list = new List<MemberCardConfigSNS>();
            if (cardVersion == (int)AliPayCardVersion.V3_1)
            {
                var project = await memberCardConfigSNSRepo.GetAliPayProjectTemplateAsync(mallId);
                if (project != null && project.CardVersion == (int)AliPayCardVersion.V3_1 && project.MemberCardConfigID == 0)
                {
                    list.Add(project);
                }
                return list;
            }

            foreach (var cardId in cardIds ?? Enumerable.Empty<long>())
            {
                var template = await memberCardConfigSNSRepo.GetAliPayGradeTemplate(mallId, cardId);
                if (template != null && list.All(t => t.ID != template.ID))
                {
                    list.Add(template);
                }
            }
            return list;
        }

        private static bool IsHttpUrl(string url)
        {
            return !string.IsNullOrWhiteSpace(url)
                && (url.StartsWith("http://") || url.StartsWith("https://"))
                && url.Length <= 500;
        }

        private Task<AliPayCRMConfig> LoadConfigForSaveAsync(long mallId, long id)
        {
            return id > 0
                ? aliPayCRMConfigRepo.GetAsync(t => t.ID == id && t.MallID == mallId, readPreference: ReadPreference.PrimaryPreferred)
                : aliPayCRMConfigRepo.GetAsync(t => t.MallID == mallId, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 保存配置：按读到的版本和升级状态做 CAS，期间被运营层改动则拒绝本次写入
        /// </summary>
        private async Task<string> SaveConfigWithCasAsync(AliPayCRMConfig readSnapshot, AliPayCRMConfig merged, bool isThirdCRM)
        {
            const string changedMessage = "配置的升级状态已变化，请刷新页面后重试";
            var current = await aliPayCRMConfigRepo.GetAsync(t => t.ID == merged.ID && t.MallID == merged.MallID, readPreference: ReadPreference.PrimaryPreferred);
            if (current == null)
            {
                return changedMessage;
            }

            if (current.UpgradeStatus != readSnapshot.UpgradeStatus
                || current.CardVersion != readSnapshot.CardVersion
                || AliPayCardRules.IsSaveBlocked(current.UpgradeStatus))
            {
                return changedMessage;
            }

            if (merged.UpgradeStatus != readSnapshot.UpgradeStatus || merged.CardVersion != readSnapshot.CardVersion)
            {
                return changedMessage;
            }

            // 存量 3.0 文档没有 CardVersion/UpgradeStatus 字段，等值过滤不会命中缺失字段；
            // 这里对两字段放宽为「等于期望值或字段缺失」，保证 3.0 商场仍可保存。
            var casFilter = Builders<AliPayCRMConfig>.Filter.And(
                Builders<AliPayCRMConfig>.Filter.Eq(t => t.ID, merged.ID),
                Builders<AliPayCRMConfig>.Filter.Or(
                    Builders<AliPayCRMConfig>.Filter.Eq(t => t.CardVersion, current.CardVersion),
                    Builders<AliPayCRMConfig>.Filter.Exists(t => t.CardVersion, false)),
                Builders<AliPayCRMConfig>.Filter.Or(
                    Builders<AliPayCRMConfig>.Filter.Eq(t => t.UpgradeStatus, current.UpgradeStatus),
                    Builders<AliPayCRMConfig>.Filter.Exists(t => t.UpgradeStatus, false)),
                Builders<AliPayCRMConfig>.Filter.Eq(t => t.UpdateTime, current.UpdateTime));
            var update = Builders<AliPayCRMConfig>.Update
                    .Set(t => t.CardNoShowWays, merged.CardNoShowWays)
                    .Set(t => t.IsShowInfoBar, merged.IsShowInfoBar)
                    .Set(t => t.InfoShowContent, merged.InfoShowContent)
                    .Set(t => t.SysFunctionResList, merged.SysFunctionResList)
                    .Set(t => t.SysFunctionResActionList, merged.SysFunctionResActionList)
                    .Set(t => t.SysFunctionResPrivilegeList, merged.SysFunctionResPrivilegeList)
                    .Set(t => t.IsDiyCardTitile, merged.IsDiyCardTitile)
                    .Set(t => t.DiyCardTitle, merged.DiyCardTitle)
                    .Set(t => t.UnifiedBackgroundImage, merged.UnifiedBackgroundImage)
                    .Set(t => t.KouBeiOpenCardRedirect, merged.KouBeiOpenCardRedirect)
                    .Set(t => t.RedirectUrl, merged.RedirectUrl)
                    .Set(t => t.CloudMallOpenCardRedirect, merged.CloudMallOpenCardRedirect)
                    .Set(t => t.CloudMallRedirectUrl, merged.CloudMallRedirectUrl)
                    .Set(t => t.AliPayOpenCardFieldList, merged.AliPayOpenCardFieldList)
                    .Set(t => t.UpdatorID, merged.UpdatorID)
                    .Set(t => t.Updator, merged.Updator)
                    .Set(t => t.UpdateTime, DateTime.Now);
            var result = await aliPayCRMConfigRepo.UpdateOneAsync(
                casFilter, AliPayAdvancedConfigRules.ApplyForSave(update, isThirdCRM));
            if (result == null || result.MatchedCount == 0)
            {
                return changedMessage;
            }

            return null;
        }

        private async Task ApplyAutoRecheck(AliPayCRMConfig config)
        {
            if (config == null || !AliPayCardRules.CanAutoRecheck(config.UpgradeStatus))
            {
                return;
            }
            try
            {
                var reachable = false;
                if (!string.IsNullOrWhiteSpace(config.UnifiedBackgroundImage))
                {
                    using (var http = new HttpClient())
                    {
                        http.Timeout = TimeSpan.FromSeconds(3);
                        var response = await http.GetAsync(config.UnifiedBackgroundImage);
                        reachable = response.IsSuccessStatusCode;
                    }
                }
                var mall = await RepositoryContainer.Resolve<MallRepo>().GetAsync(t => t.ID == config.MallID);
                var projectCount = await memberCardConfigSNSRepo.CountAliPayProjectTemplates(config.MallID);
                var project = projectCount == 1
                    ? await memberCardConfigSNSRepo.GetAliPayProjectTemplateAsync(config.MallID)
                    : null;
                var failed = AliPayCardConfigChecker.Check(new AliPayCardCheckInput
                {
                    UnifiedBackgroundImage = config.UnifiedBackgroundImage,
                    BackgroundReachable = reachable,
                    IsDiyCardTitle = config.IsDiyCardTitile,
                    DiyCardTitle = config.DiyCardTitle,
                    MallName = mall == null ? null : mall.Name,
                    CardNoShowWays = config.CardNoShowWays,
                    ProjectTemplateCount = projectCount > int.MaxValue ? int.MaxValue : (int)projectCount,
                    ProjectTemplateRefId = project == null || project.CardVersion != 31 ? null : project.RefID
                });
                var expectedStatus = config.UpgradeStatus;
                config.UpgradeStatus = failed.Count == 0
                    ? (int)AliPayCardUpgradeStatus.Configured
                    : (int)AliPayCardUpgradeStatus.WaitingConfig;
                // 存量文档可能缺失 CardVersion，放宽为「等于期望值或字段缺失」。
                var recheckFilter = Builders<AliPayCRMConfig>.Filter.And(
                    Builders<AliPayCRMConfig>.Filter.Eq(t => t.ID, config.ID),
                    Builders<AliPayCRMConfig>.Filter.Or(
                        Builders<AliPayCRMConfig>.Filter.Eq(t => t.CardVersion, config.CardVersion),
                        Builders<AliPayCRMConfig>.Filter.Exists(t => t.CardVersion, false)),
                    Builders<AliPayCRMConfig>.Filter.Eq(t => t.UpgradeStatus, expectedStatus),
                    Builders<AliPayCRMConfig>.Filter.Or(
                        Builders<AliPayCRMConfig>.Filter.Eq(t => t.UpgradeStatus, (int)AliPayCardUpgradeStatus.WaitingConfig),
                        Builders<AliPayCRMConfig>.Filter.Eq(t => t.UpgradeStatus, (int)AliPayCardUpgradeStatus.Configured)));
                await aliPayCRMConfigRepo.UpdateOneAsync(
                    recheckFilter,
                    Builders<AliPayCRMConfig>.Update
                        .Set(t => t.UpgradeStatus, config.UpgradeStatus)
                        .Set(t => t.UpdateTime, DateTime.Now));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("支付宝配置自动回检失败。MallID=" + config.MallID + " " + ex);
            }
        }

        private async Task WriteConfigChangeLog(long mallId, int configType, List<AliPayFieldChange> changes, bool success, string failReason)
        {
            if ((changes == null || changes.Count == 0) && success)
            {
                return;
            }
            try
            {
                await RepositoryContainer.Resolve<AliPayCardConfigChangeLogRepo>().InsertAsync(new AliPayCardConfigChangeLog
                {
                    MallID = mallId,
                    ConfigType = configType,
                    OperatorID = Identity.CMSUser.ID,
                    Operator = Identity.CMSUser.Name,
                    Changes = (changes ?? new List<AliPayFieldChange>()).Select(t => new AliPayConfigFieldChange
                    {
                        Field = t.Field,
                        FieldLabel = t.FieldLabel,
                        Before = t.Before,
                        After = t.After
                    }).ToList(),
                    Result = success ? 1 : 2,
                    FailReason = failReason,
                    CreateTime = DateTime.Now
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("支付宝配置变更日志写入失败。MallID=" + mallId + " " + ex);
            }
        }

        private static AliPayCRMConfig CopyCardDetail(AliPayCRMConfig source)
        {
            return new AliPayCRMConfig
            {
                CardNoShowWays = source.CardNoShowWays,
                IsShowInfoBar = source.IsShowInfoBar,
                InfoShowContent = source.InfoShowContent,
                IsDiyCardTitile = source.IsDiyCardTitile,
                DiyCardTitle = source.DiyCardTitle,
                UnifiedBackgroundImage = source.UnifiedBackgroundImage,
                SysFunctionResList = source.SysFunctionResList,
                SysFunctionResActionList = source.SysFunctionResActionList,
                SysFunctionResPrivilegeList = source.SysFunctionResPrivilegeList,
                EnableAliPayPointMultiple = source.EnableAliPayPointMultiple,
                EnableAliPayPointExpireNotify = source.EnableAliPayPointExpireNotify
            };
        }

        private static AliPayCRMConfig CopyOpenCard(AliPayCRMConfig source)
        {
            return new AliPayCRMConfig
            {
                KouBeiOpenCardRedirect = source.KouBeiOpenCardRedirect,
                RedirectUrl = source.RedirectUrl,
                CloudMallOpenCardRedirect = source.CloudMallOpenCardRedirect,
                CloudMallRedirectUrl = source.CloudMallRedirectUrl,
                AliPayOpenCardFieldList = source.AliPayOpenCardFieldList,
                EnableAliPayPointMultiple = source.EnableAliPayPointMultiple,
                EnableAliPayPointExpireNotify = source.EnableAliPayPointExpireNotify
            };
        }

        private static AliPayCRMConfig CopyAdvanced(AliPayCRMConfig source)
        {
            return new AliPayCRMConfig
            {
                EnableAliPayPointMultiple = source.EnableAliPayPointMultiple,
                EnableAliPayPointExpireNotify = source.EnableAliPayPointExpireNotify
            };
        }

        private static List<AliPayFieldChange> CardDetailChanges(AliPayCRMConfig before, AliPayCRMConfig after)
        {
            return AliPayConfigDiff.Collect(new[]
            {
                ("CardNoShowWays", "卡号展示方式", Value(before?.CardNoShowWays), Value(after.CardNoShowWays)),
                ("IsShowInfoBar", "是否展示信息栏", Value(before?.IsShowInfoBar), Value(after.IsShowInfoBar)),
                ("InfoShowContent", "信息栏展示内容", SerializeValue(before?.InfoShowContent), SerializeValue(after.InfoShowContent)),
                ("IsDiyCardTitile", "是否自定义卡标题", Value(before?.IsDiyCardTitile), Value(after.IsDiyCardTitile)),
                ("DiyCardTitle", "自定义卡标题", before?.DiyCardTitle, after.DiyCardTitle),
                ("UnifiedBackgroundImage", "统一背景图", before?.UnifiedBackgroundImage, after.UnifiedBackgroundImage),
                ("SysFunctionResList", "自定义入口", SerializeValue(before?.SysFunctionResList), SerializeValue(after.SysFunctionResList)),
                ("SysFunctionResActionList", "卡行动点", SerializeValue(before?.SysFunctionResActionList), SerializeValue(after.SysFunctionResActionList)),
                ("SysFunctionResPrivilegeList", "外部权益", SerializeValue(before?.SysFunctionResPrivilegeList), SerializeValue(after.SysFunctionResPrivilegeList)),
                ("EnableAliPayPointMultiple", "支付宝支付积分倍数", Value(before?.EnableAliPayPointMultiple), Value(after.EnableAliPayPointMultiple)),
                ("EnableAliPayPointExpireNotify", "支付宝积分过期提醒", Value(before?.EnableAliPayPointExpireNotify), Value(after.EnableAliPayPointExpireNotify))
            });
        }

        private static List<AliPayFieldChange> OpenCardChanges(AliPayCRMConfig before, AliPayCRMConfig after)
        {
            return AliPayConfigDiff.Collect(new[]
            {
                ("KouBeiOpenCardRedirect", "口碑开卡跳转", Value(before?.KouBeiOpenCardRedirect), Value(after.KouBeiOpenCardRedirect)),
                ("RedirectUrl", "口碑跳转地址", before?.RedirectUrl, after.RedirectUrl),
                ("CloudMallOpenCardRedirect", "云mall开卡跳转", Value(before?.CloudMallOpenCardRedirect), Value(after.CloudMallOpenCardRedirect)),
                ("CloudMallRedirectUrl", "云mall跳转地址", before?.CloudMallRedirectUrl, after.CloudMallRedirectUrl),
                ("AliPayOpenCardFieldList", "开卡字段", SerializeValue(before?.AliPayOpenCardFieldList), SerializeValue(after.AliPayOpenCardFieldList)),
                ("EnableAliPayPointMultiple", "支付宝支付积分倍数", Value(before?.EnableAliPayPointMultiple), Value(after.EnableAliPayPointMultiple)),
                ("EnableAliPayPointExpireNotify", "支付宝积分过期提醒", Value(before?.EnableAliPayPointExpireNotify), Value(after.EnableAliPayPointExpireNotify))
            });
        }

        private static List<AliPayFieldChange> AdvancedChanges(AliPayCRMConfig before, AliPayCRMConfig after)
        {
            return AliPayConfigDiff.Collect(new[]
            {
                ("EnableAliPayPointMultiple", "支付宝支付积分倍数", Value(before.EnableAliPayPointMultiple), Value(after.EnableAliPayPointMultiple)),
                ("EnableAliPayPointExpireNotify", "支付宝积分过期提醒", Value(before.EnableAliPayPointExpireNotify), Value(after.EnableAliPayPointExpireNotify))
            });
        }

        private static string Value(object value)
        {
            return value == null ? null : value.ToString();
        }

        private static string SerializeValue(object value)
        {
            return value == null ? null : JsonConvert.SerializeObject(value);
        }

    }
}
