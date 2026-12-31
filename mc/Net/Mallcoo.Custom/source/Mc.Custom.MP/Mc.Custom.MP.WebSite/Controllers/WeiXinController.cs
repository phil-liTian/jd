using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using System.Threading.Tasks;
using Mc.Custom.MP.Business;
using Newtonsoft.Json;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.Custom.WeiXin;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class WeiXinController : BaseController
    {
        /// <summary>
        /// 微信支付即会员功能Ex配置Key
        /// </summary>
        const string WeiXinMemberCardPayGiveMember = "WeiXinMemberCard_PayGiveMemberCard";

        #region 微信会员卡

        [CheckPermission(PermissionList.WeiXinMemberCardConfigList)]
        public async Task<ActionResult> MemberCardList(long? mallID)
        {
            if (mallID.HasValue && mallID > 0)
            {
                if (!CheckMallPermission(mallID))
                    Util.CommonBLL.GotoError();
                var model = await WeiXinBusiness.GetMemberCardConfigAsync(mallID.Value);
                if (model == null)
                {
                    model = new Entity.WeiXin.WeiXinMemberCardConfig() { MallID = mallID.Value };
                }

                bool payGiveMember = false;
                var exConfig = await MallExtentionConfigBusiness.GetMallExtentionConfig(mallID.Value, WeiXinMemberCardPayGiveMember);
                if (exConfig != null)
                {
                    bool.TryParse(exConfig.ConfigValue, out payGiveMember);
                }
                ViewBag.PayGiveMember = payGiveMember;
                if (payGiveMember)
                {
                    var payGiveMemberConfig = await WeiXinBusiness.GetPayGiveMemberConfig(mallID.Value);
                    if (payGiveMemberConfig != null)
                    {
                        ViewBag.PayGiveMemberStatus = payGiveMemberConfig.Enable;
                    }
                }

                return View(model);
            }
            else
            {
                Util.CommonBLL.GotoError(2);
            }
            return View();
        }
        public async Task<ActionResult> MemberCardListView(long? mallID)
        {
            if (mallID.HasValue && mallID > 0)
            {
                if (!CheckMallPermission(mallID))
                    Util.CommonBLL.GotoError();
                var list = await WeiXinBusiness.GetList(mallID);

                var mallList = Mc.Mall.Client.APIClient.GetInstance.GetMallList(new Mall.Service.ContractModel.GetMallListRequest
                {
                    Status = 1,
                    MallIDList = new List<long> { mallID.Value },
                    PageIndex = 1,
                    PageSize = 5000
                });
                if (mallList.Code != 1)
                {
                    ViewBag.MallList = new List<Mall.GeneralEntity.Mall>();
                }
                else
                {
                    ViewBag.MallList = mallList.Data.Select(e => new Mall.GeneralEntity.Mall
                    {
                        ID = e.MallID,
                        Name = e.MallName,
                    }).ToList();
                }

                return View(list);
            }
            return View();
        }
        [CheckPermission(PermissionList.WeiXinMemberCardConfigEdit)]
        public async Task<ActionResult> OneClickCreateMemberCard(long? mallID)
        {
            if (!CheckMallPermission(mallID))
                Util.CommonBLL.GotoError();
            var customWeiXinMemberCard = default(Entity.WeiXin.WeiXinMemberCardConfigCreateRequest);
            if (mallID.HasValue && mallID > 0)
            {
                var mallInfo = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
                {
                    MallID = mallID.Value
                });
                customWeiXinMemberCard = new Entity.WeiXin.WeiXinMemberCardConfigCreateRequest();
                var oldCardConfig = await WeiXinBusiness.GetMemberCardConfigAsync(mallID.Value);
                if (oldCardConfig == null)
                {
                    string host = "https://m-t.mallcoo.cn/";
                    //正式环境
                    if (Request.Url.Host == "custom.mp.mallcoo.cn")
                    {
                        host = "https://m.mallcoo.cn/";
                    }


                    customWeiXinMemberCard = new Entity.WeiXin.WeiXinMemberCardConfigCreateRequest()
                    {
                        MallID = mallID.Value,
                        prerogative = "详见商场会员权益说明",
                        title = "电子会员卡",
                        color = "Color010",
                        notice = "在商场消费时请出示本卡",
                        description = "在商场消费时请出示本卡，如有疑问请联系工作人员",
                        brand_name = mallInfo.Data.MallName,
                        code_type = "CODE_TYPE_QRCODE",
                        supply_bonus = false,
                        custom_field_level = false,
                        custom_field_coupon = false,
                        custom_cell1 = new Entity.WeiXin.Custom_Cell
                        {
                            name = "会员中心",
                            sysfuncResName = "个人中心>会员首页",
                            url = $"{host}a/user/{mallID}/center"
                        },
                        custom_cell2 = new Entity.WeiXin.Custom_Cell
                        {
                            name = "积分详情",
                            sysfuncResName = "积分>积分查询",
                            url = $"{host}a/user/{mallID}/Point/List"
                        },
                        custom_cell3 = new Entity.WeiXin.Custom_Cell
                        {
                            name = "商场首页",
                            sysfuncResName = "商场首页",
                            url = $"{host}a/home/{mallID}"
                        },
                        date_info = new Entity.WeiXin.Date_Info()
                        {
                            type = "DATE_TYPE_PERMANENT"
                        }
                    };

                }
                else
                {
                    if (string.IsNullOrEmpty(customWeiXinMemberCard.brand_name))
                    {
                        customWeiXinMemberCard.brand_name = mallInfo.Data.MallName;
                    }
                    if (string.IsNullOrEmpty(customWeiXinMemberCard.title))
                    {
                        customWeiXinMemberCard.title = "电子会员卡";
                    }
                    customWeiXinMemberCard.SetMemberCardConfig(oldCardConfig);
                    if (customWeiXinMemberCard.date_info == null)
                    {
                        customWeiXinMemberCard.date_info = new Entity.WeiXin.Date_Info()
                        {
                            type = "DATE_TYPE_PERMANENT"
                        };
                    }
                    if (string.IsNullOrWhiteSpace(customWeiXinMemberCard.date_info.type))
                    {
                        customWeiXinMemberCard.date_info.type = "DATE_TYPE_PERMANENT";
                    }

                    ////debug
                    //return View(customWeiXinMemberCard);

                    //card_id不为空时，检查开卡组件
                    if (!string.IsNullOrEmpty(customWeiXinMemberCard.card_id))
                    {
                        //开卡组件Url为空时，调用接口生成
                        if (string.IsNullOrEmpty(customWeiXinMemberCard.ActivateUrl))
                        {
                            //设置开卡字段
                            var wxAccessToken = await WeiXinCommon.GetAccessTokenAsync(mallID.Value);
                            var setActivateInfo = await
                                WeiXin.WeiXinCommon.SetMemberCardActivateInfo(wxAccessToken, customWeiXinMemberCard.card_id);
                            if (setActivateInfo.errcode == Senparc.Weixin.ReturnCode.请求成功)
                            {
                                //获取开卡组件Url
                                var getActivateUrl = await WeiXin.WeiXinCommon.GetActivateURL(wxAccessToken, customWeiXinMemberCard.card_id, "01");
                                if (getActivateUrl.errcode == Senparc.Weixin.ReturnCode.请求成功)
                                {
                                    ViewBag.ActivateUrl = getActivateUrl.url;
                                    customWeiXinMemberCard.ActivateUrl = getActivateUrl.url;
                                    await WeiXinBusiness.SaveMemberCardConfigAsync(customWeiXinMemberCard);
                                }
                                else
                                {
                                    ViewBag.Flag = true;
                                    ViewBag.Title = "获取开卡组件Url失败";
                                    ViewBag.Message = JsonConvert.SerializeObject(getActivateUrl);
                                }
                            }
                            else
                            {
                                ViewBag.Flag = true;
                                ViewBag.Title = "设置开卡字段失败";
                                ViewBag.Message = JsonConvert.SerializeObject(setActivateInfo);
                            }
                        }
                        else
                        {
                            ViewBag.ActivateUrl = customWeiXinMemberCard.ActivateUrl;
                        }
                        return View(customWeiXinMemberCard);
                    }
                }
                //加载会员卡类型
                //var memberCardTypes = WeiXin.MallCardType.GetMallCardTypes(mallID.Value);
                var memberCardTypes = new Dictionary<long, Entity.MallcooOpenPlatform.CardType.GetMallCardTypeModel>();
                //if (memberCardTypes == null)
                //{
                var memberCardTypeResult = await Mc.ClientUser.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest() { MallID = mallID.Value });
                if (memberCardTypeResult.Code == 1)
                {
                    //MallCardType.SetMallCardType(mallID.Value, memberCardTypeResult.Data.Select(o => new Entity.MallcooOpenPlatform.CardType.GetMallCardTypeModel()
                    //{
                    //    MallCardTypeID = o.ID,
                    //    MallCardName = o.Title
                    //}).ToList());
                    //memberCardTypes = WeiXin.MallCardType.GetMallCardTypes(mallID.Value);
                    memberCardTypes = memberCardTypeResult.Data.Select(o => new Entity.MallcooOpenPlatform.CardType.GetMallCardTypeModel()
                    {
                        MallCardTypeID = o.ID,
                        MallCardName = o.Title
                    }).ToDictionary(o => o.MallCardTypeID, p => p);
                }
                //}

                if (customWeiXinMemberCard.background_pic_urls == null || customWeiXinMemberCard.background_pic_urls.Count == 0)
                {
                    customWeiXinMemberCard.background_pic_urls = memberCardTypes.Values.Select(o => new Entity.WeiXin.Background_Pic_Url()
                    {
                        CardTypeID = o.MallCardTypeID,
                        CardTypeName = o.MallCardName
                    }).ToList();
                }
                else
                {
                    foreach (var item in memberCardTypes.Values)
                    {
                        var oldItem = customWeiXinMemberCard.background_pic_urls.FirstOrDefault(o => o.CardTypeID == item.MallCardTypeID);
                        if (oldItem != null)
                        {
                            oldItem.CardTypeID = item.MallCardTypeID;
                            oldItem.CardTypeName = item.MallCardName;
                        }
                        else
                        {
                            customWeiXinMemberCard.background_pic_urls.Add(new Entity.WeiXin.Background_Pic_Url()
                            {
                                CardTypeID = item.MallCardTypeID,
                                CardTypeName = item.MallCardName
                            });
                        }
                    }
                }
            }
            return View(customWeiXinMemberCard);
        }
        [HttpPost]
        [CheckPermission(PermissionList.WeiXinMemberCardConfigEdit)]
        public async Task<ActionResult> OneClickCreateMemberCard(Mc.Custom.Entity.WeiXin.WeiXinMemberCardConfigCreateRequest requestModel)
        {
            long mallID = requestModel.MallID;
            if (!CheckMallPermission(mallID))
                Util.CommonBLL.GotoError();
            if (mallID > 0)
            {
                try
                {
                    var mallInfo = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
                    {
                        MallID = mallID
                    });

                    var wxAccessToken = await WeiXinCommon.GetAccessTokenAsync(mallID);
                    var oldCardConfig = await WeiXinBusiness.GetMemberCardConfigAsync(mallID);
                    var customWeiXinMemberCard = new Entity.WeiXin.WeiXinMemberCardConfigCreateRequest();
                    if (oldCardConfig == null || string.IsNullOrEmpty(oldCardConfig.card_id))
                    {
                        customWeiXinMemberCard.SetMemberCardConfig(requestModel.GetMemberCardConfig());
                        if (string.IsNullOrEmpty(customWeiXinMemberCard.brand_name))
                        {
                            customWeiXinMemberCard.brand_name = mallInfo.Data.MallName;
                        }
                        if (string.IsNullOrEmpty(customWeiXinMemberCard.title))
                        {
                            customWeiXinMemberCard.title = "电子会员卡";
                        }
                        customWeiXinMemberCard.background_pic_urls_value = requestModel.background_pic_urls_value;

                        //生成固定Url
                        string host = "https://m-t.mallcoo.cn/";
                        //正式环境
                        if (Request.Url.Host == "custom.mp.mallcoo.cn")
                        {
                            host = "https://m.mallcoo.cn/";
                        }
                        ///微信激活回调地址
                        if (string.IsNullOrWhiteSpace(customWeiXinMemberCard.wx_activate_after_submit_url))
                        {
                            customWeiXinMemberCard.wx_activate_after_submit_url = $"{host}a/custom/{mallID}/weixin/activate";
                        }
                        ///积分链接
                        if (string.IsNullOrWhiteSpace(customWeiXinMemberCard.bonus_url))
                        {
                            customWeiXinMemberCard.bonus_url = $"{host}a/user/{mallID}/Point/List";
                        }
                        ///等级链接
                        if (string.IsNullOrWhiteSpace(customWeiXinMemberCard.custom_field_level_url))
                        {
                            customWeiXinMemberCard.custom_field_level_url = $"{host}a/user/{mallID}/center";
                        }
                        ///券包链接
                        if (string.IsNullOrWhiteSpace(customWeiXinMemberCard.custom_field_coupon_url))
                        {
                            customWeiXinMemberCard.custom_field_coupon_url = $"{host}a/home/{mallID}/Coupon/Index";
                        }

                        var flag = await WeiXinBusiness.SaveMemberCardConfigAsync(customWeiXinMemberCard.GetMemberCardConfig());
                        if (!flag)
                        {
                            //ViewBag.Flag = true;
                            //ViewBag.Title = "保存会员卡信息失败";
                            //return View(requestModel);
                            return Json(new { code = -1, message = "保存会员卡信息失败" });
                        }

                        var memberCardData = WeiXin.WeiXinCommon.BuildCreateMemberCardData(customWeiXinMemberCard);
                        ////debug
                        //return View(requestModel);
                        //WX-创建会员卡
                        var cardCreateResult = await WeiXin.WeiXinCommon.CreateMemberCard(wxAccessToken, memberCardData);
                        if (cardCreateResult.errcode == Senparc.Weixin.ReturnCode.请求成功)
                        {
                            //更新卡信息
                            customWeiXinMemberCard.SetMemberCardConfig(await WeiXinBusiness.GetMemberCardConfigAsync(mallID));
                            customWeiXinMemberCard.card_id = cardCreateResult.card_id;
                            flag = await WeiXinBusiness.SaveMemberCardConfigAsync(customWeiXinMemberCard.GetMemberCardConfig());
                            if (!flag)
                            {
                                //ViewBag.Flag = true;
                                //ViewBag.Title = "保存card_id失败";
                                //ViewBag.Message = JsonConvert.SerializeObject(cardCreateResult);
                                //return View(customWeiXinMemberCard);
                                return Json(new { code = 0, message = "保存card_id失败", data = JsonConvert.SerializeObject(cardCreateResult) });
                            }
                        }
                        else
                        {
                            //ViewBag.Flag = true;
                            //ViewBag.Title = "创建会员卡失败";
                            //ViewBag.Message = JsonConvert.SerializeObject(cardCreateResult);
                            //return View(customWeiXinMemberCard);
                            return Json(new { code = 0, message = cardCreateResult.errcode, data = JsonConvert.SerializeObject(cardCreateResult) });
                        }
                    }
                    else
                    {
                        customWeiXinMemberCard.SetMemberCardConfig(oldCardConfig);
                    }

                    var setActivateInfo = await WeiXin.WeiXinCommon.SetMemberCardActivateInfo(wxAccessToken, customWeiXinMemberCard.card_id);
                    if (setActivateInfo.errcode == Senparc.Weixin.ReturnCode.请求成功)
                    {
                        var getActivateUrl = await WeiXin.WeiXinCommon.GetActivateURL(wxAccessToken, customWeiXinMemberCard.card_id, "01");
                        if (getActivateUrl.errcode == Senparc.Weixin.ReturnCode.请求成功)
                        {
                            ViewBag.ActivateUrl = getActivateUrl.url;
                            //更新卡信息
                            var _dbConfig = await WeiXinBusiness.GetMemberCardConfigAsync(mallID);
                            customWeiXinMemberCard.SetMemberCardConfig(_dbConfig);
                            customWeiXinMemberCard.ActivateUrl = getActivateUrl.url;
                            _dbConfig.ActivateUrl = getActivateUrl.url;
                            await WeiXinBusiness.SaveMemberCardConfigAsync(_dbConfig);
                            //return RedirectToAction("MemberCardList", new { mallID });
                            return Json(new { code = 1, message = "" });
                        }
                        else
                        {
                            //ViewBag.Flag = true;
                            //ViewBag.Title = "获取开卡组件Url失败";
                            //ViewBag.Message = JsonConvert.SerializeObject(getActivateUrl);
                            return Json(new { code = 0, message = getActivateUrl.errmsg, data = JsonConvert.SerializeObject(getActivateUrl) });
                        }
                    }
                    else
                    {
                        //ViewBag.Flag = true;
                        //ViewBag.Title = "设置开卡字段失败";
                        //ViewBag.Message = JsonConvert.SerializeObject(setActivateInfo);
                        return Json(new { code = setActivateInfo.errcode, message = setActivateInfo.errmsg, data = JsonConvert.SerializeObject(setActivateInfo) });
                    }
                }
                catch (Senparc.Weixin.Exceptions.ErrorJsonResultException ex)
                {
                    return Json(new { code = 0, message = ex.Message, data = JsonConvert.SerializeObject(ex) });
                }
                catch (Senparc.Weixin.Exceptions.WeixinException ex)
                {
                    return Json(new { code = 0, message = ex.Message, data = JsonConvert.SerializeObject(ex) });
                }
                catch (Exception ex)
                {
                    return Json(new { code = 0, message = "保存会员卡信息失败", data = JsonConvert.SerializeObject(ex) });
                }
                //return View(customWeiXinMemberCard);
            }
            //return View(requestModel);
            return Json(new { code = 0, message = "保存会员卡信息失败" });
        }
        //public async Task<ActionResult> CreateMemberCard(long? mallID)
        //{
        //    var customWeiXinMemberCard = default(Entity.WeiXin.WeiXinMemberCardConfigCreateRequest);
        //    if (mallID.HasValue && mallID > 0)
        //    {
        //        customWeiXinMemberCard = new Entity.WeiXin.WeiXinMemberCardConfigCreateRequest();
        //        var oldCardConfig = await WeiXinBusiness.GetMemberCardConfigAsync(mallID.Value);
        //        if (oldCardConfig == null)
        //        {
        //            customWeiXinMemberCard = new Entity.WeiXin.WeiXinMemberCardConfigCreateRequest()
        //            {
        //                MallID = mallID.Value,
        //                prerogative = "详见商场会员权益说明",
        //                title = "电子会员卡",
        //                color = "Color010",
        //                notice = "在商场消费时请出示本卡",
        //                description = "在商场消费时请出示本卡，如有疑问请联系工作人员",
        //                brand_name = Mall.MP.Business.MallBusiness.GetMall(mallID.Value).Name,
        //                custom_cell1 = new Entity.WeiXin.Custom_Cell()
        //                {
        //                    name = "个人中心",
        //                    tips = "查看会员详情",
        //                    url = ""
        //                },
        //                custom_url_name = "积分详情",
        //                custom_url_sub_title = "查看积分详情",
        //                promotion_url_name = "商场首页",
        //                promotion_url_sub_title = "了解更多优惠"
        //            };
        //        }
        //        else
        //        {
        //            customWeiXinMemberCard.SetMemberCardConfig(oldCardConfig);
        //            if (string.IsNullOrEmpty(customWeiXinMemberCard.brand_name))
        //            {
        //                customWeiXinMemberCard.brand_name = Mall.MP.Business.MallBusiness.GetMall(mallID.Value).Name;
        //            }
        //            if (string.IsNullOrEmpty(customWeiXinMemberCard.title))
        //            {
        //                customWeiXinMemberCard.title = "电子会员卡";
        //            }
        //        }
        //    }
        //    return View(customWeiXinMemberCard);
        //}
        //[HttpPost]
        //public async Task<ActionResult> CreateMemberCard(long? mallID, Mc.Custom.Entity.WeiXin.WeiXinMemberCardConfigCreateRequest requestModel)
        //{
        //    if (mallID.HasValue && mallID > 0 && requestModel.MallID == mallID.Value)
        //    {
        //        var oldCardConfig = await WeiXinBusiness.GetMemberCardConfigAsync(mallID.Value);
        //        if (oldCardConfig == null || string.IsNullOrEmpty(oldCardConfig.card_id))
        //        {
        //            var customWeiXinMemberCard = new Entity.WeiXin.WeiXinMemberCardConfigCreateRequest();
        //            customWeiXinMemberCard.SetMemberCardConfig(requestModel.GetMemberCardConfig());
        //            if (string.IsNullOrEmpty(customWeiXinMemberCard.brand_name))
        //            {
        //                customWeiXinMemberCard.brand_name = Mall.MP.Business.MallBusiness.GetMall(mallID.Value).Name;
        //            }
        //            if (string.IsNullOrEmpty(customWeiXinMemberCard.title))
        //            {
        //                customWeiXinMemberCard.title = "电子会员卡";
        //            }
        //            var flag = await WeiXinBusiness.SaveMemberCardConfigAsync(customWeiXinMemberCard.GetMemberCardConfig());
        //            if (!flag)
        //            {
        //                return View(customWeiXinMemberCard);
        //            }
        //            var memberCardData = WeiXin.WeiXinCommon.BuildCreateMemberCardData(customWeiXinMemberCard);
        //            var cardCreateResult = await WeiXin.WeiXinCommon.CreateMemberCard(mallID.Value, memberCardData);
        //            if (cardCreateResult.errcode == Senparc.Weixin.ReturnCode.请求成功)
        //            {
        //                //更新卡信息
        //                customWeiXinMemberCard.SetMemberCardConfig(await WeiXinBusiness.GetMemberCardConfigAsync(mallID.Value));
        //                customWeiXinMemberCard.card_id = cardCreateResult.card_id;
        //                await WeiXinBusiness.SaveMemberCardConfigAsync(customWeiXinMemberCard.GetMemberCardConfig());
        //                return View(customWeiXinMemberCard);
        //            }
        //        }
        //        else
        //        {
        //            return JsonResult(new Senparc.Weixin.MP.AdvancedAPIs.Card.CardCreateResultJson() { errcode = Senparc.Weixin.ReturnCode.不合法的参数, errmsg = "无法在此更新卡信息，请使用更新卡信息页面" });
        //        }
        //    }
        //    return View();
        //}
        [CheckPermission(PermissionList.WeiXinMemberCardConfigEdit)]
        public async Task<ActionResult> UpdateMemberCard(long? mallID)
        {
            if (!CheckMallPermission(mallID))
                Util.CommonBLL.GotoError();
            var customWeiXinMemberCard = new Entity.WeiXin.WeiXinMemberCardConfigUpdateRequest();
            if (mallID.HasValue && mallID > 0)
            {
                var cardConfig = await WeiXinBusiness.GetMemberCardConfigAsync(mallID.Value);
                if (cardConfig == null)
                {
                    return RedirectToAction("OneClickCreateMemberCard", new { mallID });
                }
                customWeiXinMemberCard.SetMemberCardConfig(cardConfig);
            }

            //旧数据默认值处理
            var mallInfo = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
            {
                MallID = mallID.Value
            });
            if (string.IsNullOrEmpty(customWeiXinMemberCard.brand_name))
            {
                customWeiXinMemberCard.brand_name = mallInfo.Data.MallName;
            }
            if (string.IsNullOrEmpty(customWeiXinMemberCard.title))
            {
                customWeiXinMemberCard.title = "电子会员卡";
            }
            if (customWeiXinMemberCard.date_info == null)
            {
                customWeiXinMemberCard.date_info = new Entity.WeiXin.Date_Info()
                {
                    type = "DATE_TYPE_PERMANENT"
                };
            }
            ///自定义链接1
            if (!string.IsNullOrWhiteSpace(customWeiXinMemberCard.custom_url_name))
            {
                if (customWeiXinMemberCard.custom_cell1 != null)
                {
                    customWeiXinMemberCard.custom_cell2 = new Entity.WeiXin.Custom_Cell
                    {
                        name = customWeiXinMemberCard.custom_cell1.name,
                        url = customWeiXinMemberCard.custom_cell1.url,
                        tips = customWeiXinMemberCard.custom_cell1.tips,
                        app_brand_user_name = customWeiXinMemberCard.custom_cell1.app_brand_user_name,
                    };
                }
                customWeiXinMemberCard.custom_cell1 = new Entity.WeiXin.Custom_Cell
                {
                    name = customWeiXinMemberCard.custom_url_name,
                    url = customWeiXinMemberCard.custom_url,
                    tips = customWeiXinMemberCard.custom_url_sub_title,
                    app_brand_user_name = customWeiXinMemberCard.custom_app_brand_user_name,
                };
            }
            ///自定义链接3
            if (!string.IsNullOrWhiteSpace(customWeiXinMemberCard.promotion_url_name))
            {
                customWeiXinMemberCard.custom_cell3 = new Entity.WeiXin.Custom_Cell
                {
                    name = customWeiXinMemberCard.promotion_url_name,
                    url = customWeiXinMemberCard.promotion_url,
                    tips = customWeiXinMemberCard.promotion_url_sub_title,
                    //appId = customWeiXinMemberCard.custom_cell1.appId,
                };
            }

            customWeiXinMemberCard.code_type = WeiXinEnumMemberCard_Code_Type.CODE_TYPE_QRCODE.ToString();

            //加载会员卡类型
            var memberCardTypes = new Dictionary<long, Entity.MallcooOpenPlatform.CardType.GetMallCardTypeModel>();

            var memberCardTypeResult = await Mc.ClientUser.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest() { MallID = mallID.Value });
            if (memberCardTypeResult.Code == 1)
            {
                //MallCardType.SetMallCardType(mallID.Value, memberCardTypeResult.Data.Select(o => new Entity.MallcooOpenPlatform.CardType.GetMallCardTypeModel()
                //{
                //    MallCardTypeID = o.ID,
                //    MallCardName = o.Title
                //}).ToList());
                //memberCardTypes = WeiXin.MallCardType.GetMallCardTypes(mallID.Value);
                memberCardTypes = memberCardTypeResult.Data.Select(o => new Entity.MallcooOpenPlatform.CardType.GetMallCardTypeModel()
                {
                    MallCardTypeID = o.ID,
                    MallCardName = o.Title
                }).ToDictionary(o => o.MallCardTypeID, p => p);
            }

            if (customWeiXinMemberCard.background_pic_urls == null)
            {
                customWeiXinMemberCard.background_pic_urls = memberCardTypes.Values.Select(o => new Entity.WeiXin.Background_Pic_Url()
                {
                    CardTypeID = o.MallCardTypeID,
                    CardTypeName = o.MallCardName
                }).ToList();
            }
            else
            {
                var _temp_background_pic_urls = new List<Entity.WeiXin.Background_Pic_Url>();
                foreach (var item in memberCardTypes.Values)
                {
                    var oldItem = customWeiXinMemberCard.background_pic_urls.FirstOrDefault(o => o.CardTypeID == item.MallCardTypeID);
                    if (oldItem != null)
                    {
                        _temp_background_pic_urls.Add(new Entity.WeiXin.Background_Pic_Url
                        {
                            CardTypeID = item.MallCardTypeID,
                            CardTypeName = item.MallCardName,
                            Photo = oldItem.Photo
                        });
                    }
                    else
                    {
                        _temp_background_pic_urls.Add(new Entity.WeiXin.Background_Pic_Url()
                        {
                            CardTypeID = item.MallCardTypeID,
                            CardTypeName = item.MallCardName
                        });
                    }
                }
                customWeiXinMemberCard.background_pic_urls = _temp_background_pic_urls;
            }

            return View(customWeiXinMemberCard);
        }
        [HttpPost]
        [CheckPermission(PermissionList.WeiXinMemberCardConfigEdit)]
        public async Task<ActionResult> UpdateMemberCard(long? mallID, Mc.Custom.Entity.WeiXin.WeiXinMemberCardConfigUpdateRequest requestModel)
        {
            if (mallID.HasValue && mallID > 0 && requestModel.MallID == mallID.Value)
            {
                if (!CheckMallPermission(mallID))
                    Util.CommonBLL.GotoError();
                var oldCardConfig = await WeiXinBusiness.GetMemberCardConfigAsync(mallID.Value);
                if (!string.IsNullOrEmpty(oldCardConfig.card_id))
                {
                    var customWeiXinMemberCardConfig = requestModel.GetMemberCardConfig(oldCardConfig);

                    ////更新卡信息
                    //customWeiXinMemberCard = await WeiXinBusiness.GetMemberCardConfigAsync(mallID.Value);

                    //customWeiXinMemberCard.card_id = oldCardConfig.card_id;

                    //旧数据默认值处理
                    var mallInfo = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
                    {
                        MallID = mallID.Value
                    });
                    if (string.IsNullOrEmpty(customWeiXinMemberCardConfig.brand_name))
                    {
                        customWeiXinMemberCardConfig.brand_name = mallInfo.Data.MallName;
                    }
                    if (string.IsNullOrEmpty(customWeiXinMemberCardConfig.title))
                    {
                        customWeiXinMemberCardConfig.title = "电子会员卡";
                    }
                    if (customWeiXinMemberCardConfig.date_info == null)
                    {
                        customWeiXinMemberCardConfig.date_info = new Entity.WeiXin.Date_Info()
                        {
                            type = "DATE_TYPE_PERMANENT"
                        };
                    }
                    //生成固定Url
                    string host = "https://m-t.mallcoo.cn/";
                    //正式环境
                    if (Request.Url.Host == "custom.mp.mallcoo.cn")
                    {
                        host = "https://m.mallcoo.cn/";
                    }
                    ///微信激活回调地址
                    if (string.IsNullOrWhiteSpace(customWeiXinMemberCardConfig.wx_activate_after_submit_url))
                    {
                        customWeiXinMemberCardConfig.wx_activate_after_submit_url = $"{host}a/custom/{mallID.Value}/weixin/activate";
                    }
                    ///积分链接
                    if (string.IsNullOrWhiteSpace(customWeiXinMemberCardConfig.bonus_url))
                    {
                        customWeiXinMemberCardConfig.bonus_url = $"{host}a/user/{mallID.Value}/Point/List";
                    }
                    ///等级链接
                    if (string.IsNullOrWhiteSpace(customWeiXinMemberCardConfig.custom_field_level_url))
                    {
                        customWeiXinMemberCardConfig.custom_field_level_url = $"{host}a/user/{mallID.Value}/center";
                    }
                    ///券包链接
                    if (string.IsNullOrWhiteSpace(customWeiXinMemberCardConfig.custom_field_coupon_url))
                    {
                        customWeiXinMemberCardConfig.custom_field_coupon_url = $"{host}a/coupon/{mallID.Value}";
                    }

                    ///保存到数据库
                    var customWeiXinMemberCard = new Entity.WeiXin.WeiXinMemberCardConfigUpdateRequest();
                    customWeiXinMemberCard.SetMemberCardConfig(customWeiXinMemberCardConfig);

                    var flag = await WeiXinBusiness.SaveMemberCardConfigAsync(customWeiXinMemberCardConfig);
                    if (!flag)
                    {
                        return View(customWeiXinMemberCard);
                    }
                    var memberCardData = WeiXin.WeiXinCommon.BuildUpdateMemberCardData(customWeiXinMemberCard);
                    try
                    {
                        var wxAccessToken = await WeiXinCommon.GetAccessTokenAsync(mallID.Value);
#if DEBUG
                        return JsonResult(new Senparc.Weixin.Entities.WxJsonResult() { errcode = Senparc.Weixin.ReturnCode.系统错误system_error, errmsg = "调试:终止请求" });
#endif
                        var result = await WeiXin.WeiXinCommon.UpdateMemberCard(wxAccessToken, memberCardData, customWeiXinMemberCard.card_id);
                        return JsonResult(result);
                    }
                    catch (Senparc.Weixin.Exceptions.WeixinException ex)
                    {
                        return JsonResult(new Senparc.Weixin.Entities.WxJsonResult() { errcode = Senparc.Weixin.ReturnCode.系统错误system_error, errmsg = ex.Message });
                    }
                }
                else
                {
                    return JsonResult(new Senparc.Weixin.Entities.WxJsonResult() { errcode = Senparc.Weixin.ReturnCode.系统错误system_error, errmsg = "无card_id" });
                }
            }
            return JsonResult(new Senparc.Weixin.Entities.WxJsonResult() { errcode = Senparc.Weixin.ReturnCode.系统错误system_error, errmsg = "缺失MallID" });
        }

        [CheckPermission(PermissionList.WeiXinMemberCardConfigEdit)]
        public async Task<ActionResult> SetMemberCardActiveInfo(long? mallID)
        {
            var config = await WeiXinBusiness.GetWeiXinMemberCardActivateConfig(mallID.Value) ?? new Entity.WeiXin.WeiXinMemberCardActivateConfig()
            {
                MallID = mallID.Value,
                required_form = new Entity.WeiXin.WeiXinMemberCardActivateConfig_Form()
                {
                    common_field_dic = new Dictionary<string, string>()
                    {
                        { WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_MOBILE.GetName(),"Mobile"}
                    }
                }
            };
            var mallcardConfig = await WeiXinBusiness.GetMemberCardConfigAsync(mallID.Value);
            var hasMemberCard = !(mallcardConfig == null || string.IsNullOrWhiteSpace(mallcardConfig.card_id) || string.IsNullOrWhiteSpace(mallcardConfig.ActivateUrl));
            ViewBag.HasMemberCard = hasMemberCard;
            ViewBag.CommonFieldIdDic = WeiXinCommon.GetCommonFieldId_ToMallcoo_Dic();
            return View(config);
        }
        [HttpPost]
        [CheckPermission(PermissionList.WeiXinMemberCardConfigEdit)]
        public async Task<ActionResult> SetMemberCardActiveInfo(long? mallID, WeiXinEnumMemberCard_CommonField_NameType[] required_form_common_field_id)
        {
            if (mallID.HasValue && mallID.Value > 0)
            {
                if (!CheckMallPermission(mallID))
                {
                    Util.CommonBLL.GotoError();
                }
                var required_form_common_field_dic = new Dictionary<string, string>();
                var common_field_dic = WeiXinCommon.GetCommonFieldId_ToMallcoo_Dic();
                foreach (var item in required_form_common_field_id)
                {
                    if (common_field_dic.ContainsKey(item))
                    {
                        required_form_common_field_dic.Add(item.GetName(), common_field_dic[item]);
                    }
                }
                Entity.WeiXin.WeiXinMemberCardActivateConfig config = new Entity.WeiXin.WeiXinMemberCardActivateConfig()
                {
                    MallID = mallID.Value,
                    required_form = new Entity.WeiXin.WeiXinMemberCardActivateConfig_Form() { is_can_modify = false, common_field_dic = required_form_common_field_dic },
                    CreatorID = Identity.CMSUser.ID,
                    Creator = Identity.CMSUser.Name,
                };

                //return JsonResult(config);

                await WeiXinBusiness.SaveMemberCardActivateConfig(config);

                var cardConfig = await WeiXinBusiness.GetMemberCardConfigAsync(mallID.Value);

                var wxAccessToken = await WeiXinCommon.GetAccessTokenAsync(mallID.Value);
                return JsonResult(await WeiXin.WeiXinCommon.SetMemberCardActivateInfo(wxAccessToken, cardConfig.card_id, config));
            }
            else
            {
                return JsonResult(new Senparc.Weixin.Entities.WxJsonResult() { errcode = Senparc.Weixin.ReturnCode.不合法的参数, errmsg = "MallID不正确" });
            }
        }

        [CheckPermission(PermissionList.WeiXinMemberCardConfigEdit)]
        public async Task<ActionResult> GetActivateUrl(long? mallID, string card_id, string outer_str = "01")
        {
            if (mallID.HasValue && mallID.Value > 0)
            {
                if (!CheckMallPermission(mallID))
                {
                    Util.CommonBLL.GotoError();
                }
                var wxAccessToken = await WeiXinCommon.GetAccessTokenAsync(mallID.Value);
                return JsonResult(await WeiXin.WeiXinCommon.GetActivateURL(wxAccessToken, card_id, outer_str));
            }
            else
            {
                return JsonResult(new Senparc.Weixin.Entities.WxJsonResult() { errcode = Senparc.Weixin.ReturnCode.不合法的参数, errmsg = "MallID不正确" });
            }
        }

        [CheckPermission(PermissionList.WeiXinMemberCardPayGiveCard)]
        public async Task<ActionResult> PayGiveMember(long mallID)
        {
            if (!CheckMallPermission(mallID))
            {
                Util.CommonBLL.GotoError();
            }

            var exConfig = await MallExtentionConfigBusiness.GetMallExtentionConfig(mallID, WeiXinMemberCardPayGiveMember);
            if (exConfig == null)
            {
                Util.CommonBLL.GotoError();
            }
            else
            {
                bool exConfigValue = false;
                bool.TryParse(exConfig.ConfigValue, out exConfigValue);
                if (!exConfigValue)
                {
                    Util.CommonBLL.GotoError();
                }
            }

            var mallcardConfig = await WeiXinBusiness.GetMemberCardConfigAsync(mallID);
            var hasMemberCard = !(mallcardConfig == null || string.IsNullOrWhiteSpace(mallcardConfig.card_id) || string.IsNullOrWhiteSpace(mallcardConfig.ActivateUrl));
            ViewBag.HasMemberCard = hasMemberCard;
            if (hasMemberCard)
            {
                var model = await WeiXinBusiness.GetPayGiveMemberConfig(mallID);
                if (model == null)
                {
                    model = new Entity.WeiXin.WeiXinPayGiveMember() { MallID = mallID, mchid_list = new List<string>() };
                }
                return View(model);
            }
            return View();
        }
        [HttpPost]
        [CheckPermission(PermissionList.WeiXinMemberCardPayGiveCard)]
        public async Task<ActionResult> PayGiveMember(Custom.Entity.WeiXin.WeiXinPayGiveMember request)
        {
            if (!CheckMallPermission(request.MallID))
            {
                Util.CommonBLL.GotoError();
            }
            if (request.mchid_list == null)
            {
                return Json(new { code = -2, msg = "必须填写商户ID" });
            }
            //去除前后空格-运营在复制粘贴时容易出现有空格的情况
            request.mchid_list = request.mchid_list.Where(o => !string.IsNullOrWhiteSpace(o)).Select(o => o.Trim()).ToList();
            request = await WeiXinBusiness.SavePayGiveMember(request);

            //删除旧规则
            if (!string.IsNullOrWhiteSpace(request.rule_id))
            {
                var removeResult = await WeiXinCommon.RemovePayGiveCard(request);
                if (removeResult.errcode != 0)
                {
                    return Json(new { code = -2, msg = removeResult.errmsg, data = removeResult });
                }
            }
            await Task.Delay(3000);
            if (request.Enable == true)
            {
                //调用微信接口调整规则
                var mallcardConfig = await WeiXinBusiness.GetMemberCardConfigAsync(request.MallID);
                if (string.IsNullOrWhiteSpace(mallcardConfig.card_id) || string.IsNullOrWhiteSpace(mallcardConfig.ActivateUrl))
                {
                    //没有会员卡
                    return Json(new { code = -2, msg = "未开通微信会员卡" });
                }
                request.card_id = mallcardConfig.card_id;
                var payGiveCardResult = await WeiXinCommon.AddPayGiveCard(request);
                if (payGiveCardResult.errcode == 0)
                {
                    if (payGiveCardResult.succ_mchid_list.Count > 0)
                    {
                        if (payGiveCardResult.fail_mchid_list.Count > 0)
                        {
                            //部分成功
                            request.rule_id = payGiveCardResult.rule_id;
                            request.succ_list = payGiveCardResult.succ_mchid_list;
                            request.fail_list = new List<string>();
                            foreach (var item in payGiveCardResult.fail_mchid_list)
                            {
                                request.fail_list.Add(item.mchid);
                            }
                            await WeiXinBusiness.SavePayGiveMember(request);
                            return Json(new { code = 0, msg = payGiveCardResult.errmsg, payGiveCardResult.fail_mchid_list });
                        }
                        else
                        {
                            //成功
                            request.rule_id = payGiveCardResult.rule_id;
                            request.succ_list = payGiveCardResult.succ_mchid_list;
                            request.fail_list = new List<string>();
                            await WeiXinBusiness.SavePayGiveMember(request);
                            return Json(new { code = 1 });
                        }
                    }
                    else
                    {
                        //全部失败
                        request.succ_list = new List<string>();
                        request.fail_list = new List<string>();
                        foreach (var item in payGiveCardResult.fail_mchid_list)
                        {
                            request.fail_list.Add(item.mchid);
                        }
                        request.Enable = false;
                        await WeiXinBusiness.SavePayGiveMember(request);
                        return Json(new { code = 0, msg = payGiveCardResult.errmsg, payGiveCardResult.fail_mchid_list });
                    }
                }
                else
                {
                    //调用失败
                    request.succ_list = new List<string>();
                    request.fail_list = new List<string>();
                    request.Enable = false;
                    await WeiXinBusiness.SavePayGiveMember(request);
                    return Json(new { code = -1, msg = payGiveCardResult.errmsg });
                }

            }
            else
            {
                request.rule_id = null;
                request.succ_list = new List<string>();
                request.fail_list = new List<string>();
                await WeiXinBusiness.SavePayGiveMember(request);
                return Json(new { code = 1 });
            }
        }

        [CheckPermission(PermissionList.WeiXinMemberCardConfigEdit)]
        public async Task<ActionResult> SetDeveloper(long? mallID, string name)
        {
            if (!CheckMallPermission(mallID))
                Util.CommonBLL.GotoError();
            return JsonResult(await Senparc.Weixin.MP.AdvancedAPIs.CardApi.AuthoritySetAsync(await WeiXin.WeiXinCommon.GetAccessTokenAsync(mallID.Value), null, new[] { name }), JsonRequestBehavior.AllowGet);
        }

        [CheckPermission(PermissionList.WeiXinMemberCardConfigEdit)]
        public async Task<ActionResult> GetQR(long? mallID, string card_id)
        {
            if (!CheckMallPermission(mallID))
                Util.CommonBLL.GotoError();
            return JsonResult(await Senparc.Weixin.MP.AdvancedAPIs.CardApi.CreateQRAsync(await WeiXin.WeiXinCommon.GetAccessTokenAsync(mallID.Value), card_id), JsonRequestBehavior.AllowGet);
        }
        /// <summary>
        /// 微信图片防盗链处理
        /// </summary>
        /// <param name="src"></param>
        /// <returns></returns>
        public async Task GetImg(string src)
        {
            System.Net.WebRequest webRequest = System.Net.WebRequest.Create(src);
            //Response.ContentType = "image/*";
            var response = await webRequest.GetResponseAsync();
            await response.GetResponseStream().CopyToAsync(Response.OutputStream);
        }


        /// <summary>
        /// 上传图片
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> UploadImg(long? mallID)
        {
            if (!CheckMallPermission(mallID))
                Util.CommonBLL.GotoError();
            if (mallID.HasValue && mallID.Value > 0 && Request.Files.Count == 1)
            {
                var file = Request.Files[0];
                if (file != null && file.ContentLength < 1024 * 1024)
                {
                    string exName = Path.GetExtension(file.FileName).ToLower();
                    if (new[] { ".jpg", ".png" }.Contains(exName))
                    {
                        string path = Server.MapPath("\\temp");
                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }
                        path += "\\" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + new Random().Next(1000, 9999) + exName;
                        file.SaveAs(path);
                        var result = await Senparc.Weixin.MP.AdvancedAPIs.PoiApi.UploadImageAsync(await WeiXin.WeiXinCommon.GetAccessTokenAsync(mallID.Value), path);
                        if (result != null)
                        {
                            try
                            {
                                System.IO.File.Delete(path);
                            }
                            catch (IOException ex)
                            {
                                return JsonResult($"{{\"msg\":\"{ex.Message}\"}}");
                            }
                            return JsonResult(result);
                        }
                        //return JsonResult(result);
                    }
                }
            }
            return JsonResult("{\"msg\":\"应为小于1MB的jpg/png图片\"}");
        }

        /// <summary>
        /// 获取微信扩展配置信息的开放平台信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private async Task<WeixinCardBagOpenAPIConfig> GetWeiXinCardBagOpenAPIConfig(long mallID)
        {
            var result = new WeixinCardBagOpenAPIConfig();
            #region 开放平台授权参数
            var oauthConfig = await MallExtentionConfigBusiness.GetMallExtentionConfig(mallID, WeiXin.WeiXinCommon.OpenAPIConfigKey);
            if (oauthConfig != null)
            {
                var oauthConfigs = oauthConfig.ConfigValue.Split('#');
                if (oauthConfigs.Length == 3)
                {
                    result.AppID = oauthConfigs[0];
                    result.PublicKey = oauthConfigs[1];
                    result.PrivateKey = oauthConfigs[2];
                }
            }
            #endregion
            return result;
        }
        [HttpGet]
        [CheckPermission(PermissionList.WeiXinMemberCardDevelop)]
        public async Task<ActionResult> DevelopTool()
        {
            if (Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return View();
            }
            else
            {
                Util.CommonBLL.GotoError();
                return null;
            }
        }
        //[HttpPost]
        //[CheckPermission(PermissionList.WeiXinMemberCardDevelop)]
        //public async Task<ActionResult> DevelopTool(long mallId, string url, string jsonData)
        //{
        //    string accessToken = await WeiXinCommon.GetAccessTokenAsync(mallId);
        //    var urlFormat = $"{Senparc.Weixin.Config.ApiMpHost}{url}?access_token={accessToken}";
        //    var result = await WeiXinCommon.WeiXinPostJsonAsync<dynamic>(urlFormat, jsonData);
        //    return Json(result);
        //}
        [HttpPost]
        [CheckPermission(PermissionList.WeiXinMemberCardDevelop)]
        public async Task<ActionResult> DevelopToolClearPayGiveCardConfig(long ID, long MallID)
        {
            await WeiXinBusiness.RemovePayGiveMember(ID, MallID);
            return Json(new { code = 1 });
        }
        [HttpPost]
        [CheckPermission(PermissionList.WeiXinMemberCardDevelop)]
        public async Task<ActionResult> DevelopToolResetCardID(long ID, long MallID, string cardId)
        {
            if (Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                await WeiXinBusiness.ChangeMemberCardCardIDAsync(ID, MallID, cardId);
                return Json(new { code = 1 });
            }
            else
            {
                return Json(new { code = 0, msg = "无权限操作" });
            }
        }

        #endregion

        #region 数据报表
        public async Task<ActionResult> TestRepo(long mallId)
        {
            return null;
        }
        #endregion
    }
}