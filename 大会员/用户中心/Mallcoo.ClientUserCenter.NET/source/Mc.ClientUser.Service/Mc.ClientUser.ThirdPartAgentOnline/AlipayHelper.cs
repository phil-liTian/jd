using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Web.Util;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    /// <summary>
    /// 支付宝开卡/改卡 BizContent 为空的原因
    /// </summary>
    public enum AliPayOpenCardEmptyReason
    {
        None = 0,
        NoLocalCard = 1,
        NoRelation = 2,
        NoTemplate = 3
    }

    public static class AlipayHelper
    {
        //支付宝开卡模板实体
        public class AliPayOpenCardModel
        {
            /// <summary>
            /// 会员模板
            /// </summary>
            public string BizContent { get; set; }
            /// <summary>
            /// BizContent 为空的原因
            /// </summary>
            public AliPayOpenCardEmptyReason EmptyReason { get; set; }
            /// <summary>
            /// 是否再次执行修改操作
            /// </summary>
            public bool IsExecuteUpd { get; set; }
            /// <summary>
            /// 第三方平台OpenID
            /// </summary>
            public string OpenID { get; set; }
            public string TemplateID { get; set; }
        }
        private static string SiteDomain_User = System.Configuration.ConfigurationManager.AppSettings["SiteDomain_User"];
        private static string SiteDomain_Home = System.Configuration.ConfigurationManager.AppSettings["SiteDomain_Home"];
        //private static string DynamicImagePath = System.Configuration.ConfigurationManager.AppSettings["DynamicImagePath"];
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

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }
        private static MallCardSNSRepo mallCardSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSRepo>();
            }
        }
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private static AliPayCRMConfigRepo aliPayCRMConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AliPayCRMConfigRepo>();
            }
        }

        public static async Task<string> MemberCardConfigDto(long MallID, long MemberCardConfigID, bool isCreate = false, string aliMallID = "")
        {
            var mcc = await memberCardConfigRepo.GetAsync(t => t.MallID == MallID && t.ID == MemberCardConfigID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            var mall = await mallRepo.GetAsync(t => t.ID == MallID);
            var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == MallID);
            var bizContent = "";
            if (mcc != null && mall != null && mallconfig != null)
            {
                var cardTitle = mcc.Title;
                //var imgurl = ImageUtility.FormatImgUrl(mcc.Photo);
                var imgurl = ImageUtility.GetPhotoByUrl(mcc.Photo, 710, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase, imageQuality: 100);
                //上传卡样图片
                var imageBgDTO = Mc.OPService.Client.APIClient.GetInstance.ImageUpload(new OPService.ContractModel.Ali.AliImageUploadRequest()
                {
                    ImageName = "",
                    ImageType = "",
                    MallID = MallID,
                    ImageUrl = imgurl
                });
                var iamgeLogoDTO = Mc.OPService.Client.APIClient.GetInstance.ImageUpload(new OPService.ContractModel.Ali.AliImageUploadRequest()
                {
                    ImageName = "",
                    ImageType = "",
                    MallID = MallID,
                    //ImageUrl = ImageUtility.FormatImgUrl(mall.Logo)
                    ImageUrl = ImageUtility.GetPhotoByUrl(mall.Logo, 500, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase, imageQuality: 100)
                });

                //卡号展示类型
                string qrtype = "qrcode";
                string open_card_url = SiteDomain_User + MallID.ToString() + "/ALi/MemberUser";
                //string open_card_url = SiteDomain_User + MallID.ToString() + "/ALi/MemberUser?redirectUrl=" + HttpUtility.UrlEncode("alipays://platformapi/startapp?appId=20000021&a=lb&b=m&hasData=true&has_member_data=true");


                //栏位信息
                List<dynamic> templatestyleinfo = new List<dynamic>();
                List<dynamic> cardActionList = new List<dynamic>();
                var alipayCRMConfig = await aliPayCRMConfigRepo.GetAsync(t => t.MallID == MallID);
                if (alipayCRMConfig != null)
                {
                    if (alipayCRMConfig.CardNoShowWays == 1)
                    {
                        qrtype = "qrcode";
                    }
                    else if (alipayCRMConfig.CardNoShowWays == 2)
                    {
                        qrtype = "barcode";
                    }
                    if (alipayCRMConfig.IsShowInfoBar)
                    {
                        if (alipayCRMConfig.InfoShowContent != null && alipayCRMConfig.InfoShowContent.Count > 0)
                        {
                            if (alipayCRMConfig.InfoShowContent.Contains(2))
                            {
                                templatestyleinfo.Add(new
                                {
                                    code = "POINT",
                                    title = "积分",
                                    operate_type = "staticinfo",
                                });
                            }
                            if (alipayCRMConfig.InfoShowContent.Contains(1))
                            {
                                templatestyleinfo.Add(new
                                {
                                    code = "LEVEL",
                                    title = "等级",
                                    operate_type = "staticinfo",
                                });
                            }
                        }
                    }
                    if (alipayCRMConfig.SysFunctionResList != null && alipayCRMConfig.SysFunctionResList.Count > 0)
                    {
                        var SysfunctionResIDList = alipayCRMConfig.SysFunctionResList.Select(t => t.SysfunctionResID).ToList();
                        var resUrl = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrlList(new Mall.Service.ContractModel.GetSysfunctionUrlListRequest() { SysfunctionResIDList = SysfunctionResIDList, MallID = MallID });

                        if (resUrl.Code == 1)
                        {
                            for (var i = 0; i < alipayCRMConfig.SysFunctionResList.Count; i++)
                            {
                                var sysfunction = alipayCRMConfig.SysFunctionResList[i];
                                templatestyleinfo.Add(new
                                {
                                    code = sysfunction.Name,
                                    title = sysfunction.Name,
                                    operate_type = "openWeb",
                                    more_info = new
                                    {
                                        title = sysfunction.Name,
                                        url = resUrl.Data[i].Url.StartsWith("//") ? ("http:" + resUrl.Data[i].Url) : resUrl.Data[i].Url
                                    },
                                });
                            }
                        }
                    }

                    if (alipayCRMConfig.SysFunctionResActionList != null && alipayCRMConfig.SysFunctionResActionList.Count > 0)
                    {
                        var SysfunctionResIDList = alipayCRMConfig.SysFunctionResActionList.Select(t => t.SysfunctionResID).ToList();
                        var resUrl = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrlList(new Mall.Service.ContractModel.GetSysfunctionUrlListRequest() { SysfunctionResIDList = SysfunctionResIDList, MallID = MallID });

                        if (resUrl.Code == 1)
                        {
                            for (var i = 0; i < alipayCRMConfig.SysFunctionResActionList.Count; i++)
                            {
                                var sysfunction = alipayCRMConfig.SysFunctionResActionList[i];
                                cardActionList.Add(new
                                {
                                    code = sysfunction.Name,
                                    text = sysfunction.Name,
                                    url = resUrl.Data[i].Url.StartsWith("//") ? ("http:" + resUrl.Data[i].Url) : resUrl.Data[i].Url
                                });
                            }
                        }
                    }

                    //if (!alipayCRMConfig.IsDefaultRedirect)
                    //{
                    //    open_card_url = SiteDomain_User + MallID.ToString() + "/ALi/MemberUser?redirectUrl=" + HttpUtility.UrlEncode(alipayCRMConfig.RedirectUrl);
                    //}

                    //if (alipayCRMConfig.KouBeiOpenCardRedirect==ClientUser.Enum.AliPayOpenCardRedirectType.DiyUrl)
                    //{
                    //    open_card_url = SiteDomain_User + MallID.ToString() + "/ALi/MemberUser?redirectUrl=" + HttpUtility.UrlEncode(alipayCRMConfig.RedirectUrl);
                    //}

                    if (alipayCRMConfig.IsDiyCardTitile)
                    {
                        cardTitle = alipayCRMConfig.DiyCardTitle;
                    }
                }

                if (imageBgDTO.Code == OPService.Code.CodeEnum.Success && iamgeLogoDTO.Code == OPService.Code.CodeEnum.Success)
                {
                    if (isCreate)
                    {
                        #region 新增
                        var memccsns = await memberCardConfigSNSRepo.GetAliPayGradeTemplate(MallID, MemberCardConfigID);
                        if (memccsns == null)
                        {
                            if (templatestyleinfo.Count > 0)
                            {
                                dynamic ss = new
                                {
                                    card_type = "OUT_MEMBER_CARD",
                                    biz_no_suffix_len = 30,
                                    write_off_type = qrtype,
                                    template_style_info = new
                                    {
                                        card_show_name = cardTitle,
                                        logo_id = iamgeLogoDTO.Data.ImageID,
                                        color = "rgb(55,112,179)",
                                        background_id = imageBgDTO.Data.ImageID,
                                        bg_color = "rgb(55,112,179)",
                                    },
                                    column_info_list = templatestyleinfo.ToArray(),
                                    //这参数有什么卵用，看不懂
                                    field_rule_list = (new List<dynamic>() {
                        new {
                            field_name = "Balance",
                            rule_name = "ASSIGN_FROM_REQUEST",
                            rule_value = "Balance"
                        }
                    }).ToArray(),
                                    card_action_list = cardActionList.Count > 0 ? cardActionList.ToArray() : new List<dynamic>().ToArray(),
                                    open_card_conf = new
                                    {
                                        open_card_source_type = "ISV",
                                        open_card_url = open_card_url// SiteDomain_User + MallID.ToString() + "/ALi/MemberUser"
                                    },
                                    shop_ids = !string.IsNullOrWhiteSpace(aliMallID) ? new List<dynamic>() { aliMallID }.ToArray() : new List<dynamic>().ToArray()
                                };

                                bizContent = JsonConvert.SerializeObject(ss);

                            }
                            else
                            {
                                dynamic ss = new
                                {
                                    card_type = "OUT_MEMBER_CARD",
                                    biz_no_suffix_len = 30,
                                    write_off_type = qrtype,
                                    template_style_info = new
                                    {
                                        card_show_name = cardTitle,
                                        logo_id = iamgeLogoDTO.Data.ImageID,
                                        color = "rgb(55,112,179)",
                                        background_id = imageBgDTO.Data.ImageID,
                                        bg_color = "rgb(55,112,179)",
                                    },
                                    //column_info_list = templatestyleinfo.ToArray(),
                                    //这参数有什么卵用，看不懂
                                    field_rule_list = (new List<dynamic>() {
                        new {
                            field_name = "Balance",
                            rule_name = "ASSIGN_FROM_REQUEST",
                            rule_value = "Balance"
                        }
                    }).ToArray(),
                                    card_action_list = cardActionList.Count > 0 ? cardActionList.ToArray() : new List<dynamic>().ToArray(),
                                    open_card_conf = new
                                    {
                                        open_card_source_type = "ISV",
                                        open_card_url = open_card_url// SiteDomain_User + MallID.ToString() + "/ALi/MemberUser"
                                    },
                                    shop_ids = !string.IsNullOrWhiteSpace(aliMallID) ? new List<dynamic>() { aliMallID }.ToArray() : new List<dynamic>().ToArray()
                                };

                                bizContent = JsonConvert.SerializeObject(ss);
                            }
                        }
                        #endregion
                    }
                    else
                    {
                        #region 修改
                        var mccsns = await memberCardConfigSNSRepo.GetAliPayGradeTemplate(MallID, MemberCardConfigID);
                        if (mccsns != null)
                        {
                            if (templatestyleinfo.Count > 0)
                            {
                                dynamic ss = new
                                {
                                    template_id = mccsns.RefID,
                                    biz_no_suffix_len = 30,
                                    write_off_type = qrtype,
                                    template_style_info = new
                                    {
                                        card_show_name = cardTitle,
                                        logo_id = iamgeLogoDTO.Data.ImageID,
                                        color = "rgb(55,112,179)",
                                        background_id = imageBgDTO.Data.ImageID,
                                        bg_color = "rgb(55,112,179)",
                                    },
                                    column_info_list = templatestyleinfo.ToArray(),
                                    //这参数有什么卵用，看不懂
                                    field_rule_list = (new List<dynamic>() {
                        new {
                            field_name = "Balance",
                            rule_name = "ASSIGN_FROM_REQUEST",
                            rule_value = "Balance"
                        }
                    }).ToArray(),
                                    card_action_list = cardActionList.Count > 0 ? cardActionList.ToArray() : new List<dynamic>().ToArray(),
                                    open_card_conf = new
                                    {
                                        open_card_source_type = "ISV",
                                        //source_app_id = "2017070407644615",
                                        open_card_url = open_card_url// SiteDomain_User + MallID.ToString() + "/ALi/MemberUser"
                                    },
                                    shop_ids = !string.IsNullOrWhiteSpace(aliMallID) ? new List<dynamic>() { aliMallID }.ToArray() : new List<dynamic>().ToArray()
                                    //shop_ids = (new List<dynamic>() {
                                    //mallconfig.AliMallID  }).ToArray()
                                };

                                bizContent = JsonConvert.SerializeObject(ss);
                            }
                            else
                            {
                                dynamic ss = new
                                {
                                    template_id = mccsns.RefID,
                                    write_off_type = qrtype,
                                    template_style_info = new
                                    {
                                        card_show_name = cardTitle,
                                        logo_id = iamgeLogoDTO.Data.ImageID,
                                        color = "rgb(55,112,179)",
                                        background_id = imageBgDTO.Data.ImageID,
                                        bg_color = "rgb(55,112,179)",
                                    },
                                    // column_info_list = templatestyleinfo.ToArray(),
                                    //这参数有什么卵用，看不懂
                                    field_rule_list = (new List<dynamic>() {
                        new {
                            field_name = "Balance",
                            rule_name = "ASSIGN_FROM_REQUEST",
                            rule_value = "Balance"
                        }
                    }).ToArray(),
                                    card_action_list = cardActionList.Count > 0 ? cardActionList.ToArray() : new List<dynamic>().ToArray(),
                                    open_card_conf = new
                                    {
                                        open_card_source_type = "ISV",
                                        open_card_url = open_card_url// SiteDomain_User + MallID.ToString() + "/ALi/MemberUser"
                                    },
                                    shop_ids = !string.IsNullOrWhiteSpace(aliMallID) ? new List<dynamic>() { aliMallID }.ToArray() : new List<dynamic>().ToArray()
                                };

                                bizContent = JsonConvert.SerializeObject(ss);
                            }
                        }
                        #endregion
                    }

                }
            }
            return bizContent;
        }
        /// <summary>
        /// 会员模板
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="UserID"></param>
        /// <param name="state">1:新增，2:修改，3:删除</param>
        /// <param name="bonus">变更积分值(单次加减积分值)</param>
        /// <param name="notDelOpenID">第三方平台用户ID-(删除会员卡操作时需要，不可以删除这个OpenID关联的卡)</param>
        /// <returns></returns>
        public static async Task<AliPayOpenCardModel> MallCardDTO(long MallID, long UserID, int state, double bonus = 0, string notDelOpenID = "")
        {
            AliPayOpenCardModel aliPayOCModel = new AliPayOpenCardModel();
            //var bizContent = "";
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == MallID && t.UID == UserID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);

            if (state == 1)
            {
                if (mallcard == null)
                {
                    aliPayOCModel.EmptyReason = AliPayOpenCardEmptyReason.NoLocalCard;
                    return aliPayOCModel;
                }

                //new 获取商场默认卡等级
                var mcc = await memberCardConfigRepo.GetAsync(t => t.MallID == MallID && t.IsDefault && t.Status == Mall.Enum.Status.Normal);
                //old 获取的是当前会员卡的卡样信息
                //var mcc = await memberCardConfigRepo.GetAsync(t => t.MallID == MallID && t.ID == mallcard.CardTypeID && t.Status == Mall.Enum.Status.Normal);
                if (mcc == null)
                {
                    aliPayOCModel.EmptyReason = AliPayOpenCardEmptyReason.NoTemplate;
                    return aliPayOCModel;
                }

                var config = await RepositoryContainer.Resolve<AliPayCRMConfigRepo>().GetAsync(t => t.MallID == MallID);
                var mccsns = await SelectOpenTemplateAsync(config?.CardVersion ?? 30,
                    () => memberCardConfigSNSRepo.GetAliPayGradeTemplate(MallID, mcc.ID),
                    () => memberCardConfigSNSRepo.GetAliPayProjectTemplateAsync(MallID));
                if (mccsns == null)
                {
                    aliPayOCModel.EmptyReason = AliPayOpenCardEmptyReason.NoTemplate;
                    return aliPayOCModel;
                }

                var cardTitle = mccsns.CardVersion == 31
                    ? await memberCardConfigRepo.GetNormalTitleAsync(MallID, mallcard.CardTypeID)
                    : mallcard.CardTitle;
                if (mccsns.CardVersion == 31 && string.IsNullOrWhiteSpace(cardTitle))
                {
                    aliPayOCModel.EmptyReason = AliPayOpenCardEmptyReason.NoTemplate;
                    return aliPayOCModel;
                }

                var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == MallID && t.UserID == mallcard.UID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == Mall.Enum.SNSType.AliPay, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (usersnsinfo == null)
                {
                    aliPayOCModel.EmptyReason = AliPayOpenCardEmptyReason.NoRelation;
                    return aliPayOCModel;
                }

                dynamic ss = new
                {
                    out_serial_no = Guid.NewGuid().ToString(),
                    card_template_id = mccsns.RefID,
                    card_user_info = new
                    {
                        user_uni_id = usersnsinfo.OauthID,
                        user_uni_id_type = "UID"
                    },
                    card_ext_info = new
                    {
                        open_date = mallcard.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        valid_date = "2120-01-01 23:59:59",
                        //biz_card_no = mallcard.UID,
                        external_card_no = mallcard.CardNo,
                        point = mallcard.Bonus,
                        level = cardTitle,

                    },
                };
                aliPayOCModel.OpenID = usersnsinfo.OauthID;
                aliPayOCModel.TemplateID = mccsns.RefID;
                aliPayOCModel.BizContent = JsonConvert.SerializeObject(ss);
                if (mallcard.CardTypeID.HasValue && mallcard.CardTypeID.Value != mcc.ID)
                {
                    aliPayOCModel.IsExecuteUpd = true;
                }
            }
            else if (state == 2)
            {
                if (mallcard == null)
                {
                    aliPayOCModel.EmptyReason = AliPayOpenCardEmptyReason.NoLocalCard;
                    return aliPayOCModel;
                }

                var mallcardsns = await mallCardSNSRepo.GetAsync(t => t.MallID == MallID && t.Status == Mall.Enum.Status.Normal && t.UserID == UserID && t.SNSType == Mall.Enum.SNSType.AliPay, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (mallcardsns == null)
                {
                    aliPayOCModel.EmptyReason = AliPayOpenCardEmptyReason.NoRelation;
                    return aliPayOCModel;
                }

                var membercard = !string.IsNullOrWhiteSpace(mallcardsns.AliPayAppliedTemplateID)
                    ? await memberCardConfigSNSRepo.GetAliPayTemplateByRefAsync(MallID, mallcardsns.AliPayAppliedTemplateID)
                    : await memberCardConfigSNSRepo.GetAliPayGradeTemplate(MallID, mallcard.CardTypeID ?? 0);
                if (membercard == null)
                {
                    aliPayOCModel.EmptyReason = AliPayOpenCardEmptyReason.NoTemplate;
                    return aliPayOCModel;
                }

                var cardTitle = membercard.CardVersion == 31
                    ? await memberCardConfigRepo.GetNormalTitleAsync(MallID, mallcard.CardTypeID)
                    : mallcard.CardTitle;
                if (membercard.CardVersion == 31 && string.IsNullOrWhiteSpace(cardTitle))
                {
                    aliPayOCModel.EmptyReason = AliPayOpenCardEmptyReason.NoTemplate;
                    return aliPayOCModel;
                }

                dynamic ss = new
                {
                    target_card_no = mallcardsns.RefID,
                    target_card_no_type = "BIZ_CARD",
                    occur_time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    card_info = new
                    {
                        external_card_no = mallcard.CardNo,
                        open_date = mallcard.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        valid_date = "2120-01-01 23:59:59",
                        point = mallcard.Bonus,
                        level = cardTitle,
                        template_id = membercard.RefID
                    },
                    merchant_card_msg_info = new
                    {
                        changed_point = bonus == 0 ? "0" : bonus.ToString()
                    }
                };
                aliPayOCModel.BizContent = JsonConvert.SerializeObject(ss);
            }
            else if (state == 3)
            {
                Entity.MallCardSNS mallcardsns = null;
                if (!string.IsNullOrWhiteSpace(notDelOpenID))
                {
                    mallcardsns = await mallCardSNSRepo.GetAsync(t => t.MallID == MallID && t.Status == Mall.Enum.Status.Normal && t.UserID == UserID && t.OpenID != notDelOpenID && t.SNSType == Mall.Enum.SNSType.AliPay, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
                else
                {
                    mallcardsns = await mallCardSNSRepo.GetAsync(t => t.MallID == MallID && t.Status == Mall.Enum.Status.Normal && t.UserID == UserID && t.SNSType == Mall.Enum.SNSType.AliPay, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }

                if (mallcardsns == null)
                {
                    aliPayOCModel.EmptyReason = AliPayOpenCardEmptyReason.NoRelation;
                    return aliPayOCModel;
                }

                dynamic ss = new
                {
                    //2021-8-20 支付宝删卡需要32位唯一标识，之前是mallcard.ID现改成GUID
                    //out_serial_no = mallcard.ID,
                    out_serial_no = Guid.NewGuid().ToString("N"),
                    target_card_no = mallcardsns.RefID,
                    target_card_no_type = "BIZ_CARD",
                    reason_code = "USER_UNBUND",
                };
                aliPayOCModel.BizContent = JsonConvert.SerializeObject(ss);
            }

            return aliPayOCModel;
        }

        public static string BuildExactCardUpdate(string refId, string templateId, string cardNo,
            double point, string level, DateTime openDate, double bonus = 0, string tradeNo = null)
        {
            var payload = JObject.FromObject(new
            {
                target_card_no = refId,
                target_card_no_type = "BIZ_CARD",
                occur_time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                card_info = new
                {
                    external_card_no = cardNo,
                    open_date = openDate.ToString("yyyy-MM-dd HH:mm:ss"),
                    valid_date = "2120-01-01 23:59:59",
                    // 支付宝积分余额不能为负，仅处理推送值，不修改本地积分。
                    point = Math.Max(0, point),
                    level,
                    template_id = templateId
                },
                merchant_card_msg_info = new { changed_point = bonus == 0 ? "0" : bonus.ToString(System.Globalization.CultureInfo.InvariantCulture) }
            });
            if (!string.IsNullOrWhiteSpace(tradeNo))
                payload["ext_info"] = JsonConvert.SerializeObject(new { trade_no = tradeNo });
            return payload.ToString(Formatting.None);
        }

        public static Task<MemberCardConfigSNS> SelectOpenTemplateAsync(int cardVersion,
            Func<Task<MemberCardConfigSNS>> loadGrade, Func<Task<MemberCardConfigSNS>> loadProject)
            => cardVersion == 31 ? loadProject() : loadGrade();

        public static async Task<string> OpenCardinDTO(long MallID, long UserID)
        {
            var bizContent = "";
            var mcc = await memberCardConfigRepo.GetAsync(t => t.MallID == MallID && t.IsDefault == true && t.Status == Mall.Enum.Status.Normal);
            if (mcc != null)
            {
                var config = await RepositoryContainer.Resolve<AliPayCRMConfigRepo>().GetAsync(t => t.MallID == MallID);
                var mccsns = await SelectOpenTemplateAsync(config?.CardVersion ?? 30,
                    () => memberCardConfigSNSRepo.GetAliPayGradeTemplate(MallID, mcc.ID),
                    () => memberCardConfigSNSRepo.GetAliPayProjectTemplateAsync(MallID));
                if (mccsns != null)
                {
                    var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == MallID && t.UserID == UserID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == Mall.Enum.SNSType.AliPay, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    if (usersnsinfo != null)
                    {
                        dynamic ss = new
                        {
                            out_serial_no = Guid.NewGuid().ToString(),
                            card_template_id = mccsns.RefID,
                            card_user_info = new
                            {
                                user_uni_id = usersnsinfo.OauthID,
                                user_uni_id_type = "UID"
                            },
                            card_ext_info = new
                            {
                                open_date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                valid_date = "2120-01-01 23:59:59",
                                //biz_card_no = UserID,
                                external_card_no = "开卡中",
                                point = 0,
                            },
                        };
                        bizContent = JsonConvert.SerializeObject(ss);
                    }
                }
            }

            return bizContent;
        }

        public static async Task<string> CardQueryDTO(long MallID, long UserID)
        {
            var bizContent = "";
            var mallcardsns = await mallCardSNSRepo.GetAsync(t => t.MallID == MallID && t.UserID == UserID && t.Status == Mall.Enum.Status.Normal && t.SNSType == Mall.Enum.SNSType.AliPay);
            if (mallcardsns != null)
            {
                dynamic ss = new
                {
                    target_card_no = mallcardsns.RefID,
                    target_card_no_type = "BIZ_CARD",
                };
                bizContent = JsonConvert.SerializeObject(ss);
            }
            return bizContent;
        }

        /// <summary>
        /// 口碑外部权益模板
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="refID">口碑卡模板ID</param>
        /// <param name="obj"></param>
        /// <param name="type">（1:新增，2:删除）</param>
        /// <returns></returns>
        public static async Task<string> AliPayMemberBenefitDTO(long mallID, string refID, AliPayMemberBenefitModel obj, int type)
        {
            if (mallID <= 0 || string.IsNullOrEmpty(refID) || obj == null)
            {
                return "";
            }

            var bizContent = "";
            var url = "";
            var resUrl = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrl(new Mall.Service.ContractModel.GetSysfunctionUrlRequest { MallID = mallID, SysfunctionResID = obj.SysfunctionResID });

            if (resUrl.Code == 1)
            {
                url = resUrl.Data.Url.StartsWith("//") ? ("http:" + resUrl.Data.Url) : resUrl.Data.Url;
            }

            switch (type)
            {
                case 1:
                    dynamic ss = new
                    {
                        mcard_template_benefit = new
                        {
                            template_id = refID,
                            title = obj.Name,
                            benefit_desc = new string[] { obj.PrivilegeDesc },
                            start_date = obj.PrivilegeStartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            end_date = obj.PrivilegeEndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            ext_info = "{\"openUrl\":\"" + url + "\"}"
                            //new
                            //{
                            //    openUrl = url
                            //}
                        }
                    };
                    bizContent = JsonConvert.SerializeObject(ss);
                    break;
                case 2:
                    break;
            }

            return bizContent;
        }
    }
}
