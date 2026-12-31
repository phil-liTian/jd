using Mallcoo.PMS.Client;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Util;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Repository;
using Newtonsoft.Json;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class AliPayController : BaseController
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

                //编辑
                if (model.ID > 0)
                {
                    var aliPayCrmModel = await aliPayCRMConfigRepo.GetAsync(t => t.ID == model.ID && t.MallID==model.MallID);
                    if (aliPayCrmModel != null)
                    {

                        var oldomcc = aliPayCrmModel.ToBsonDocument();

                        aliPayCrmModel.CardNoShowWays = model.CardNoShowWays;
                        aliPayCrmModel.IsShowInfoBar = model.IsShowInfoBar;
                        aliPayCrmModel.InfoShowContent = model.InfoShowContent;
                        aliPayCrmModel.SysFunctionResList = (sysList != null && sysList.Count > 0 ? sysList : null);
                        aliPayCrmModel.SysFunctionResActionList = (sysActionList != null && sysActionList.Count > 0 ? sysActionList : null);
                        aliPayCrmModel.SysFunctionResPrivilegeList = (sysPrivilegeList != null && sysPrivilegeList.Count > 0 ? sysPrivilegeList : null);
                        aliPayCrmModel.UpdatorID = Identity.CMSUser.ID;
                        aliPayCrmModel.Updator = Identity.CMSUser.Name;
                        aliPayCrmModel.UpdateTime = DateTime.Now;
                        //aliPayCrmModel.IsDefaultRedirect = model.IsDefaultRedirect;
                        //aliPayCrmModel.RedirectUrl = model.RedirectUrl;
                        aliPayCrmModel.IsDiyCardTitile = model.IsDiyCardTitile;
                        aliPayCrmModel.DiyCardTitle = model.DiyCardTitle;

                        await aliPayCRMConfigRepo.UpdateAsync(t => t.ID == aliPayCrmModel.ID, aliPayCrmModel, oldomcc);
                    }
                }
                else
                {
                    //新增
                    model.SysFunctionResList = (sysList != null && sysList.Count > 0 ? sysList : null);
                    model.SysFunctionResActionList = (sysActionList != null && sysActionList.Count > 0 ? sysActionList : null);
                    model.SysFunctionResPrivilegeList = (sysPrivilegeList != null && sysPrivilegeList.Count > 0 ? sysPrivilegeList : null);
                    model.CreatorID = Identity.CMSUser.ID;
                    model.Creator = Identity.CMSUser.Name;

                    await aliPayCRMConfigRepo.InsertAsync(model);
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
            var aliPayCRMConfig = await aliPayCRMConfigRepo.GetAsync(t => t.MallID == mallId);
            ViewBag.AliPayCRMConfig = aliPayCRMConfig;
            ViewBag.MallID = mallId;

            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == mallId);
            ViewBag.MallConfig = mallConfig;

            var memberConfigList = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallId && t.Status == Status.Normal, sortExp: t => t.CardLevel, sortType: SortType.Ascending);
            if (memberConfigList != null && memberConfigList.Count > 0)
            {
                var memberConfigIDList = memberConfigList.Select(t => t.ID).ToList();
                var msnsList = await memberCardConfigSNSRepo.GetListAsync(x => x.MallID == mallId && memberConfigIDList.Contains(x.MemberCardConfigID) && x.SNSType == SNSType.AliPay);

                ViewBag.MemberCardConfigList = memberConfigList;
                ViewBag.MemberCardConfigSNSList = msnsList;
            }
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
                //编辑
                if (model.ID > 0)
                {
                    var aliPayCrmModel = await aliPayCRMConfigRepo.GetAsync(t => t.ID == model.ID && t.MallID == model.MallID);
                    if (aliPayCrmModel != null)
                    {
                        var oldomcc = aliPayCrmModel.ToBsonDocument();
                        aliPayCrmModel.UpdatorID = Identity.CMSUser.ID;
                        aliPayCrmModel.Updator = Identity.CMSUser.Name;
                        aliPayCrmModel.UpdateTime = DateTime.Now;
                        //aliPayCrmModel.IsDefaultRedirect = model.IsDefaultRedirect;
                        aliPayCrmModel.KouBeiOpenCardRedirect = model.KouBeiOpenCardRedirect;
                        aliPayCrmModel.RedirectUrl = model.RedirectUrl;
                        //aliPayCrmModel.IsCloudMallDefaultRedirect = model.IsCloudMallDefaultRedirect;
                        aliPayCrmModel.CloudMallOpenCardRedirect = model.CloudMallOpenCardRedirect;
                        aliPayCrmModel.CloudMallRedirectUrl = model.CloudMallRedirectUrl;
                        aliPayCrmModel.AliPayOpenCardFieldList = model.AliPayOpenCardFieldList;

                        await aliPayCRMConfigRepo.UpdateAsync(t => t.ID == aliPayCrmModel.ID, aliPayCrmModel, oldomcc);
                    }
                }
                else
                {
                    //新增
                    model.CreatorID = Identity.CMSUser.ID;
                    model.Creator = Identity.CMSUser.Name;

                    await aliPayCRMConfigRepo.InsertAsync(model);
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

                    var mcIDList = memberConfigList.Select(t => t.ID).ToList();
                    var mccsnsList = await memberCardConfigSNSRepo.GetListAsync(t => mcIDList.Contains(t.MemberCardConfigID) && t.MallID == model.MallID);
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
                            catch (Exception ex) { }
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
                    
                    await memberCardConfigSNSRepo.FindOneAndUpdateAsync(t => t.ID == item.ID && t.MallID == mallID,
                        MemberCardConfigSNSRepo.Update.Set(t => t.RefID, item.RefID));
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

    }
}