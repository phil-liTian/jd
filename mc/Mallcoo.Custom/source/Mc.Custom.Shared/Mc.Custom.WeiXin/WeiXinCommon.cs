using Mc.Custom.WeiXin.ContractModels;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Senparc.CO2NET.Extensions;
using Senparc.CO2NET.HttpUtility;
using Senparc.Weixin.Entities;
using Senparc.Weixin.HttpUtility;
using Senparc.Weixin.MP;
using Senparc.Weixin.MP.AdvancedAPIs.Card;
using Senparc.Weixin.MP.AdvancedAPIs.Poi;
using Senparc.Weixin.MP.CommonAPIs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Custom.WeiXin
{
    public static class WeiXinCommon
    {
        public static readonly string OpenAPIConfigKey = "WeixinCardBagOpenAPIConfig";
        public static readonly string RedisCacheTimeConfig = "WeiXinUserMemberCardUpdateTimeSpan";
        public static readonly string UserMemberCardUpdateTypeConfigKey = "WeixinCardBagUserUpdateType";

        static HttpClient httpClient = new HttpClient();
        static WeiXinCommon()
        {
            httpClient.Timeout = new TimeSpan(0, 0, 2);
        }

        #region H5端
        /// <summary>
        /// 创建会员卡
        /// </summary>
        /// <param name="cardInfo"></param>
        /// <param name="accessToken"></param>
        /// <returns></returns>
        public async static Task<CardCreateResultJson> CreateMemberCard(string accessToken, Card_MemberCardData_My cardData)
        {
            var urlFormat = string.Format(Senparc.Weixin.Config.ApiMpHost + "/card/create?access_token={0}", accessToken.AsUrlData());
            var cardInfo = new CardCreateInfo_My();
            cardInfo.card = new Card_MemberCard_My() { member_card = cardData };

            string jsonData = JsonConvert.SerializeObject(cardInfo, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });

            return await WeiXinPostJsonAsync<CardCreateResultJson>(urlFormat, jsonData);
            //return await Senparc.Weixin.MP.AdvancedAPIs.CardApi.CreateCardAsync(accessToken, cardInfo);
        }
        /// <summary>
        /// 更新会员卡
        /// </summary>
        /// <param name="cardInfo"></param>
        /// <param name="accessToken"></param>
        /// <returns></returns>
        public async static Task<WxJsonResult> UpdateMemberCard(string accessToken, Card_MemberCardUpdateData_My cardData, string card_id)
        {
            var urlFormat = string.Format(Senparc.Weixin.Config.ApiMpHost + "/card/update?access_token={0}", accessToken.AsUrlData());
            var cardInfo = new Card_MemberCardUpdate_My()
            {
                card_id = card_id,
                member_card = cardData
            };
            string jsonData = JsonConvert.SerializeObject(cardInfo, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });

            return await WeiXinPostJsonAsync<CardCreateResultJson>(urlFormat, jsonData);
            //return await Senparc.Weixin.MP.AdvancedAPIs.CardApi.CardUpdateAsync(accessToken, CardType.MEMBER_CARD, cardInfo, card_id);
        }

        /// <summary>
        /// 设置开卡字段
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="card_id"></param>
        /// <returns></returns>
        public async static Task<WxJsonResult> SetMemberCardActivateInfo(string accessToken, string card_id, Entity.WeiXin.WeiXinMemberCardActivateConfig weiXinMemberCardActivateConfig = null)
        {
            var activateUserFormSetData = new ActivateUserFormSetData()
            {
                card_id = card_id,
                required_form = new BaseForm()
                {
                    //固定开卡字段为手机号
                    common_field_id_list = new[] { "USER_FORM_INFO_FLAG_MOBILE" }
                }
            };
            if (weiXinMemberCardActivateConfig != null)
            {
                if (weiXinMemberCardActivateConfig.required_form != null && weiXinMemberCardActivateConfig.required_form.common_field_dic != null)
                {
                    activateUserFormSetData.required_form.common_field_id_list = activateUserFormSetData.required_form.common_field_id_list.Union(weiXinMemberCardActivateConfig.required_form.common_field_dic.Keys).Distinct().ToArray();
                }
                if (weiXinMemberCardActivateConfig.optional_form != null && weiXinMemberCardActivateConfig.optional_form.common_field_dic != null)
                {
                    activateUserFormSetData.optional_form = new BaseForm();
                    activateUserFormSetData.optional_form.common_field_id_list = weiXinMemberCardActivateConfig.optional_form.common_field_dic.Keys.ToArray();
                }
            }
            //if (activateUserFormSetData.required_form.common_field_id_list == null || activateUserFormSetData.required_form.common_field_id_list.Length == 0)
            //{
            //    //固定开卡字段为手机号
            //    activateUserFormSetData.required_form.common_field_id_list = new[] { "USER_FORM_INFO_FLAG_MOBILE" };
            //}
            //调用微信接口
            return await Senparc.Weixin.MP.AdvancedAPIs.CardApi.ActivateUserFormSetAsync(accessToken, activateUserFormSetData);
        }

        /// <summary>
        /// 获取开卡字段的枚举名称集合
        /// </summary>
        /// <returns></returns>
        public static string[] GetCommonFieldIdList()
        {
            return System.Enum.GetNames(typeof(WeiXinEnumMemberCard_CommonField_NameType));
        }

        /// <summary>
        /// 获取微信格式化开卡字段与猫酷的映射关系
        /// </summary>
        /// <returns></returns>
        public static Dictionary<WeiXinEnumMemberCard_CommonField_NameType, string> GetCommonFieldId_ToMallcoo_Dic()
        {
            var dic = new Dictionary<WeiXinEnumMemberCard_CommonField_NameType, string>();
            dic.Add(WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_MOBILE, "Mobile");
            dic.Add(WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_SEX, "Gender");
            dic.Add(WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_NAME, "UserName");
            dic.Add(WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_BIRTHDAY, "Birthday");
            dic.Add(WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_IDCARD, "IDNum");
            dic.Add(WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_EMAIL, "Email");
            return dic;
        }

        /// <summary>
        /// 获取开卡组件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="card_id"></param>
        /// <param name="outer_str"></param>
        /// <returns></returns>
        public async static Task<WeiXinGetMemberCardActivateUrlResult> GetActivateURL(string accessToken, string card_id, string outer_str)
        {
            return await GetActivateURL(accessToken, new { card_id, outer_str });
        }
        /// <summary>
        /// 【异步方法】获取开卡组件接口
        /// </summary>
        /// <param name="accessTokenOrAppId">AccessToken或AppId（推荐使用AppId，需要先注册）</param>
        /// <param name="data"></param>
        /// <param name="timeOut"></param>
        /// <returns></returns>
        private static async Task<WeiXinGetMemberCardActivateUrlResult> GetActivateURL(string accessToken, object data, int timeOut = Senparc.Weixin.Config.TIME_OUT)
        {
            var urlFormat = string.Format(Senparc.Weixin.Config.ApiMpHost + "/card/membercard/activate/geturl?access_token={0}", accessToken.AsUrlData());

            return await Senparc.Weixin.CommonAPIs.CommonJsonSend.SendAsync<WeiXinGetMemberCardActivateUrlResult>(null, urlFormat, data, timeOut: timeOut);
        }

        /// <summary>
        /// 获取用户填写的开卡信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="activate_ticket"></param>
        /// <returns></returns>
        public async static Task<WeiXinGetMemberCardActivateInfoResult> GetMemberCardActivateInfo(string accessToken, string activate_ticket)
        {
            var urlFormat = string.Format(Senparc.Weixin.Config.ApiMpHost + "/card/membercard/activatetempinfo/get?access_token={0}", accessToken.AsUrlData());
            return await Senparc.Weixin.CommonAPIs.CommonJsonSend.SendAsync<WeiXinGetMemberCardActivateInfoResult>(null, urlFormat, new { activate_ticket });
        }

        /// <summary>
        /// 解密Code
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="encrypt_code"></param>
        /// <returns></returns>
        public async static Task<string> DecryptCode(string accessToken, string encrypt_code)
        {
            var decryptResult = await Senparc.Weixin.MP.AdvancedAPIs.CardApi.CardDecryptAsync(accessToken, encrypt_code);
            if (decryptResult.errcode == Senparc.Weixin.ReturnCode.请求成功)
            {
                return decryptResult.code;
            }
            return "";
        }

        /// <summary>
        /// 激活会员卡
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="membershipNumber">猫酷平台对应会员卡号</param>
        /// <param name="code"></param>
        /// <param name="cardId"></param>
        /// <param name="activateBeginTime"></param>
        /// <param name="activateEndTime"></param>
        /// <param name="initBonus">初始积分</param>
        /// <param name="initBalance">初始余额</param>
        /// <param name="initCustomFieldValue1"></param>
        /// <param name="initCustomFieldValue2"></param>
        /// <param name="initCustomFieldValue3"></param>
        /// <param name="initBonusRecord">积分描述</param>
        /// <param name="backgroundPicUrl">自定义会员卡背景</param>
        /// <returns></returns>
        public async static Task<WxJsonResult> ActivateMemberCard(string accessToken, string membershipNumber, string code, string cardId, uint? activateBeginTime = null, uint? activateEndTime = null, int initBonus = 0, int? initBalance = null, string initCustomFieldValue1 = null, string initCustomFieldValue2 = null, string initCustomFieldValue3 = null, string initBonusRecord = null, string backgroundPicUrl = null)
        {
            var urlFormat = string.Format(Senparc.Weixin.Config.ApiMpHost + "/card/membercard/activate?access_token={0}", accessToken.AsUrlData());
            var activateRequest = new WeiXinMemberCardActivateRequest()
            {
                membership_number = membershipNumber,
                code = code,
                card_id = cardId,
                background_pic_url = backgroundPicUrl,
                activate_begin_time = activateBeginTime,
                activate_end_time = activateEndTime,
                init_bonus = initBonus,
                init_bonus_record = initBonusRecord,
                init_balance = initBalance,
                init_custom_field_value1 = initCustomFieldValue1,
                init_custom_field_value2 = initCustomFieldValue2,
                init_custom_field_value3 = initCustomFieldValue3
            };
            string jsonData = JsonConvert.SerializeObject(activateRequest, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
            return await WeiXinPostJsonAsync<WxJsonResult>(urlFormat, jsonData);
        }
        /// <summary>
        /// 使用激活接口更新会员卡号
        /// </summary>
        /// <param name="accessToken"></param>
        /// <param name="membershipNumber">猫酷平台对应会员卡号</param>
        /// <param name="code"></param>
        /// <param name="cardId"></param>
        /// <param name="initCustomFieldValue1"></param>
        /// <returns></returns>
        public async static Task<WxJsonResult> ActivateMemberCard(string accessToken, string membershipNumber, string code, string cardId, string initCustomFieldValue1 = "", bool useLevel = false)
        {
            ///不使用等级则清除等级显示
            if (!useLevel)
            {
                initCustomFieldValue1 = "";
            }
            return await Senparc.Weixin.MP.AdvancedAPIs.CardApi.MemberCardActivateAsync(accessToken, membershipNumber, code, cardId, initCustomFieldValue1: initCustomFieldValue1);
        }


        /// <summary>
        /// 获取微信会员卡标准开卡字段值
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="code"></param>
        /// <param name="card_id"></param>
        /// <param name="userInfo"></param>
        /// <returns></returns>
        public async static Task<string> GetWeiXinMemberCardActivateCommonFieldAsync(WeiXinEnumMemberCard_CommonField_NameType commonField, string accessToken, string code, string card_id)
        {
            var userInfo = await GetWeiXinMemberCardActivateInfoAsync(accessToken, code, card_id);
            if (userInfo.has_active == true && userInfo.user_info != null)
            {
                if (userInfo.user_info.common_field_list != null)
                {
                    var field = userInfo.user_info.common_field_list.FirstOrDefault(o => o.name == commonField.ToString());
                    if (field != null)
                    {
                        return field.value;
                    }
                }
            }
            return "";
        }
        /// <summary>
        /// 获取微信会员卡开卡信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="code"></param>
        /// <param name="card_id"></param>
        /// <param name="userInfo"></param>
        /// <returns></returns>
        public async static Task<WeiXinMemberCardUserInfoGetResponse> GetWeiXinMemberCardActivateInfoAsync(string accessToken, string code, string card_id)
        {
            var urlFormat = string.Format(Senparc.Weixin.Config.ApiMpHost + "/card/membercard/userinfo/get?access_token={0}", accessToken.AsUrlData());
            var activateRequest = new WeiXinMemberCardUserInfoGetRequest()
            {
                card_id = card_id,
                code = code
            };
            string jsonData = JsonConvert.SerializeObject(activateRequest, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
            return await WeiXinPostJsonAsync<WeiXinMemberCardUserInfoGetResponse>(urlFormat, jsonData);
        }

        /// <summary>
        /// 更新微信会员卡信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="code"></param>
        /// <param name="card_id"></param>
        /// <param name="userInfo"></param>
        /// <returns></returns>
        public async static Task<WxJsonResult> UpdateUserMemberCard(string accessToken, string code, string card_id, Mc.Custom.Entity.MallcooOpenPlatform.User.UserInfo userInfo, string background_pic_url = null, bool updateBonus = false, bool useLevel = false)
        {
            string customFieldValue1 = userInfo.MallCardName;
            int _length = GetHanNumFromString(customFieldValue1) * 2;
            _length += customFieldValue1.Length;
            if (!useLevel || _length > 12)
            {
                customFieldValue1 = "查看";
            }
            if (updateBonus)
            {
                return await Senparc.Weixin.MP.AdvancedAPIs.CardApi.UpdateUserAsync(accessToken, code, card_id, 0, 0, backgroundPicUrl: background_pic_url, bonus: (int)userInfo.Score, recordBonus: "积分同步", customFieldValue1: customFieldValue1);
            }
            return await Senparc.Weixin.MP.AdvancedAPIs.CardApi.UpdateUserAsync(accessToken, code, card_id, 0, 0, backgroundPicUrl: background_pic_url, customFieldValue1: customFieldValue1);
        }

        /// <summary>
        /// 获取用户微信会员卡信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="code"></param>
        /// <param name="card_id"></param>
        /// <returns></returns>
        public async static Task<UserinfoGetResult> GetUserMemberCard(string accessToken, string code, string card_id)
        {
            return await Senparc.Weixin.MP.AdvancedAPIs.CardApi.UserinfoGetAsync(accessToken, card_id, code);
        }

        /// <summary>
        /// 获取用户微信卡券列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="openid"></param>
        /// <returns></returns>
        public async static Task<GetCardListResultJson> GetUserCardList(string accessToken, string openid)
        {
            return await Senparc.Weixin.MP.AdvancedAPIs.CardApi.GetCardListAsync(accessToken, openid);
        }

        public async static Task<PayGiveMemberResponse> AddPayGiveCard(Entity.WeiXin.WeiXinPayGiveMember model, string accessToken = null)
        {
            WeiXinPayGiveMemberRequest request = new WeiXinPayGiveMemberRequest()
            {
                rule_info = new rule_info
                {
                    base_info = new base_info
                    {
                        begin_time = (long)(model.begin_time - new DateTime(1970, 1, 1)).TotalSeconds,
                        end_time = (long)(model.end_time - new DateTime(1970, 1, 1)).TotalSeconds,
                        mchid_list = model.mchid_list
                    },
                    member_rule = new member_rule
                    {
                        card_id = model.card_id,
                        least_cost = (long)(model.least_cost * 100),
                        max_cost = (long)(model.max_cost * 100),
                        jump_url = model.jump_url
                    }
                }
            };

            if (string.IsNullOrWhiteSpace(accessToken))
            {
                accessToken = await GetAccessTokenAsync(model.MallID);
            }
            var urlFormat = string.Format(Senparc.Weixin.Config.ApiMpHost + "/card/paygiftcard/add?access_token={0}", accessToken.AsUrlData());
            string jsonData = JsonConvert.SerializeObject(request, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore });

            return await WeiXinPostJsonAsync<PayGiveMemberResponse>(urlFormat, jsonData);
        }

        public async static Task<WxJsonResult> RemovePayGiveCard(Entity.WeiXin.WeiXinPayGiveMember model, string accessToken = null)
        {
            var request = new { model.rule_id };

            if (string.IsNullOrWhiteSpace(accessToken))
            {
                accessToken = await GetAccessTokenAsync(model.MallID);
            }
            var urlFormat = string.Format(Senparc.Weixin.Config.ApiMpHost + "/card/paygiftcard/delete?access_token={0}", accessToken.AsUrlData());
            string jsonData = JsonConvert.SerializeObject(request);

            return await WeiXinPostJsonAsync<WxJsonResult>(urlFormat, jsonData);
        }

        /// <summary>
        /// 上传图片
        /// </summary>
        /// <param name="accessToken"></param>
        /// <param name="file">包含图片的流</param>
        /// <param name="timeOut"></param>
        /// <returns></returns>
        public async static Task<UploadImageResultJson> UploadImage(string accessToken, string file, int timeOut = Senparc.Weixin.Config.TIME_OUT)
        {

            return await Senparc.Weixin.MP.AdvancedAPIs.PoiApi.UploadImageAsync(accessToken, file);
        }

        //public static Card_MemberCardData_My BuildDefaultMemberCardData(Entity.WeiXin.WeiXinMemberCardConfig customWeiXinMemberCard)
        //{
        //    return new Card_MemberCardData_My()
        //    {
        //        background_pic_url = customWeiXinMemberCard.background_pic_url,
        //        prerogative = customWeiXinMemberCard.prerogative,
        //        auto_activate = false,
        //        wx_activate = true,
        //        wx_activate_after_submit = true,
        //        wx_activate_after_submit_url = customWeiXinMemberCard.wx_activate_after_submit_url,
        //        supply_bonus = true,
        //        bonus_url = customWeiXinMemberCard.bonus_url,
        //        supply_balance = false,
        //        //activate_url = customWeiXinMemberCard.activate_url,
        //        custom_cell1 = new Senparc.Weixin.MP.AdvancedAPIs.Card.CustomCell()
        //        {
        //            name = customWeiXinMemberCard.custom_cell1.name,
        //            tips = customWeiXinMemberCard.custom_cell1.tips,
        //            url = customWeiXinMemberCard.custom_cell1.url
        //        },
        //        base_info = new Senparc.Weixin.MP.AdvancedAPIs.Card.Card_BaseInfoBase()
        //        {
        //            logo_url = customWeiXinMemberCard.logo_url,
        //            code_type = Senparc.Weixin.MP.Card_CodeType.CODE_TYPE_QRCODE,
        //            color = customWeiXinMemberCard.color,
        //            notice = customWeiXinMemberCard.notice,
        //            description = customWeiXinMemberCard.description,
        //            sku = new Senparc.Weixin.MP.AdvancedAPIs.Card.Card_BaseInfo_Sku()
        //            {
        //                quantity = 100000000,
        //                total_quantity = 100000000,
        //            },
        //            date_info = new Senparc.Weixin.MP.AdvancedAPIs.Card.Card_BaseInfo_DateInfo()
        //            {
        //                //永久有效
        //                type = "DATE_TYPE_PERMANENT"
        //            },
        //            use_custom_code = false,
        //            bind_openid = false,
        //            custom_url_name = customWeiXinMemberCard.custom_url_name,
        //            custom_url = customWeiXinMemberCard.custom_url,
        //            custom_url_sub_title = customWeiXinMemberCard.custom_url_sub_title,
        //            promotion_url_name = customWeiXinMemberCard.promotion_url_name,
        //            promotion_url = customWeiXinMemberCard.promotion_url,
        //            promotion_url_sub_title = customWeiXinMemberCard.promotion_url_sub_title,
        //            get_limit = 1,
        //            can_share = false,
        //            can_give_friend = false,
        //            need_push_on_view = true
        //        }
        //    };
        //}
        public static Card_MemberCardData_My BuildCreateMemberCardData(Entity.WeiXin.WeiXinMemberCardConfigCreateRequest customWeiXinMemberCard)
        {
            var result = new Card_MemberCardData_My()
            {
                background_pic_url = customWeiXinMemberCard.background_pic_url,
                prerogative = customWeiXinMemberCard.prerogative,
                auto_activate = false,
                wx_activate = true,
                wx_activate_after_submit = true,
                wx_activate_after_submit_url = customWeiXinMemberCard.wx_activate_after_submit_url,
                supply_balance = false,
                //activate_url = customWeiXinMemberCard.activate_url,
                //activate_app_brand_pass = customWeiXinMemberCard.activate_app_brand_pass,
                //activate_app_brand_user_name = customWeiXinMemberCard.activate_app_brand_user_name,

                base_info = new Card_BaseInfoBase_My()
                {
                    logo_url = customWeiXinMemberCard.logo_url,
                    code_type = (Senparc.Weixin.MP.Card_CodeType)System.Enum.Parse(typeof(Senparc.Weixin.MP.Card_CodeType), customWeiXinMemberCard.code_type),
                    brand_name = customWeiXinMemberCard.brand_name,
                    title = customWeiXinMemberCard.title,
                    color = customWeiXinMemberCard.color,
                    notice = customWeiXinMemberCard.notice,
                    description = customWeiXinMemberCard.description,
                    sku = new Senparc.Weixin.MP.AdvancedAPIs.Card.Card_BaseInfo_Sku()
                    {
                        quantity = 100000000,
                        total_quantity = 100000000,
                    },
                    date_info = new Senparc.Weixin.MP.AdvancedAPIs.Card.Card_BaseInfo_DateInfo()
                    {
                        type = "DATE_TYPE_PERMANENT"
                        //type = customWeiXinMemberCard.date_info.type,
                        //fixed_term = customWeiXinMemberCard.date_info.fixed_term,
                        //fixed_begin_term = customWeiXinMemberCard.date_info.fixed_begin_term
                    },
                    use_custom_code = false,
                    bind_openid = false,
                    get_limit = 1,
                    can_share = false,
                    can_give_friend = false,
                    need_push_on_view = true,
                    use_all_locations = customWeiXinMemberCard.use_all_locations
                }
            };

            ///临时修复 卡号展示模式为none时，实则为枚举0
            if (result.base_info.code_type == Card_CodeType.CODE_TYPE_NONE)
            {
                result.base_info.code_type = 0;
            }

            ///中部按钮
            if (!string.IsNullOrWhiteSpace(customWeiXinMemberCard.center_url))
            {
                result.base_info.center_title = customWeiXinMemberCard.center_title;
                result.base_info.center_url = customWeiXinMemberCard.center_url;
                result.base_info.center_sub_title = customWeiXinMemberCard.center_sub_title;
            }

            //result.base_info.date_info = new Card_BaseInfo_DateInfo()
            //{
            //    type = "DATE_TYPE_PERMANENT"
            //};
            ////有效期
            //if (!string.IsNullOrWhiteSpace(customWeiXinMemberCard.date_info.begin_timestamp))
            //{
            //    result.base_info.date_info.begin_timestamp = ToTimestampMs(DateTime.Parse(customWeiXinMemberCard.date_info.begin_timestamp));
            //    result.base_info.date_info.end_timestamp = ToTimestampMs(DateTime.Parse(customWeiXinMemberCard.date_info.end_timestamp));
            //}


            var custom_fields = new List<CustomField_My>();
            ///是否支持积分
            if (customWeiXinMemberCard.supply_bonus)
            {
                result.bonus_url = customWeiXinMemberCard.bonus_url;
                result.supply_bonus = customWeiXinMemberCard.supply_bonus;
                result.bonus_url = customWeiXinMemberCard.bonus_url;
            }
            ///是否显示等级
            if (customWeiXinMemberCard.custom_field_level)
            {
                custom_fields.Add(new CustomField_My()
                {
                    name_type = MemberCard_CustomField_NameType.FIELD_NAME_TYPE_LEVEL.ToString(),
                    url = customWeiXinMemberCard.custom_field_level_url
                });
            }
            ///是否显示优惠券
            if (customWeiXinMemberCard.custom_field_coupon)
            {
                custom_fields.Add(new CustomField_My()
                {
                    name_type = MemberCard_CustomField_NameType.FIELD_NAME_TYPE_COUPON.ToString(),
                    url = customWeiXinMemberCard.custom_field_coupon_url
                });
            }
            if (customWeiXinMemberCard.custom_field1_enable)
            {
                custom_fields.Add(new CustomField_My()
                {
                    name = customWeiXinMemberCard.custom_field1_name,
                    url = customWeiXinMemberCard.custom_field1_url
                });
            }
            if (customWeiXinMemberCard.custom_field2_enable)
            {
                custom_fields.Add(new CustomField_My()
                {
                    name = customWeiXinMemberCard.custom_field2_name,
                    url = customWeiXinMemberCard.custom_field2_url
                });
            }
            if (customWeiXinMemberCard.custom_field3_enable)
            {
                custom_fields.Add(new CustomField_My()
                {
                    name = customWeiXinMemberCard.custom_field3_name,
                    url = customWeiXinMemberCard.custom_field3_url
                });
            }
            if (custom_fields.Count > 0)
            {
                result.custom_field1 = custom_fields[0];
                if (custom_fields.Count > 1)
                {
                    result.custom_field2 = custom_fields[1];
                    if (custom_fields.Count > 2 && !customWeiXinMemberCard.supply_bonus)
                    {
                        result.custom_field3 = custom_fields[2];
                    }
                }
            }
            ///自定义链接1
            if (customWeiXinMemberCard.custom_cell1 != null && !string.IsNullOrWhiteSpace(customWeiXinMemberCard.custom_cell1.name))
            {
                result.base_info.custom_url_name = customWeiXinMemberCard.custom_cell1.name;
                result.base_info.custom_url = customWeiXinMemberCard.custom_cell1.url;
                result.base_info.custom_url_sub_title = customWeiXinMemberCard.custom_cell1.tips;
            }
            ///自定义链接2
            if (customWeiXinMemberCard.custom_cell2 != null && !string.IsNullOrWhiteSpace(customWeiXinMemberCard.custom_cell2.name))
            {
                result.custom_cell1 = new Senparc.Weixin.MP.AdvancedAPIs.Card.CustomCell()
                {
                    name = customWeiXinMemberCard.custom_cell2.name,
                    tips = customWeiXinMemberCard.custom_cell2.tips,
                    url = customWeiXinMemberCard.custom_cell2.url
                };
            }
            ///自定义链接3
            if (customWeiXinMemberCard.custom_cell3 != null && !string.IsNullOrWhiteSpace(customWeiXinMemberCard.custom_cell3.name))
            {
                result.base_info.promotion_url_name = customWeiXinMemberCard.custom_cell3.name;
                result.base_info.promotion_url = customWeiXinMemberCard.custom_cell3.url;
                result.base_info.promotion_url_sub_title = customWeiXinMemberCard.custom_cell3.tips;
            }

            if (customWeiXinMemberCard.pay_info != null && customWeiXinMemberCard.pay_info.swipe_card != null)
            {
                result.base_info.pay_info = new Pay_Info()
                {
                    swipe_card = new Card_BaseInfo_Swipe_Card()
                    {
                        is_swipe_card = customWeiXinMemberCard.pay_info.swipe_card.is_swipe_card

                    }
                };
            }

            return result;
        }

        public static Card_MemberCardUpdateData_My BuildUpdateMemberCardData(Entity.WeiXin.WeiXinMemberCardConfigUpdateRequest customWeiXinMemberCard)
        {
            var memberCardData = new Card_MemberCardUpdateData_My()
            {
                background_pic_url = customWeiXinMemberCard.background_pic_url,
                prerogative = customWeiXinMemberCard.prerogative,
                auto_activate = false,
                wx_activate = true,
                wx_activate_after_submit = true,
                wx_activate_after_submit_url = customWeiXinMemberCard.wx_activate_after_submit_url,
                //activate_url = customWeiXinMemberCard.activate_url,
                base_info = new Update_Card_BaseInfoBase_My()
                {
                    title = customWeiXinMemberCard.title,
                    code_type = (Senparc.Weixin.MP.Card_CodeType)System.Enum.Parse(typeof(Senparc.Weixin.MP.Card_CodeType), customWeiXinMemberCard.code_type),
                    logo_url = customWeiXinMemberCard.logo_url,
                    color = customWeiXinMemberCard.color,
                    notice = customWeiXinMemberCard.notice,
                    description = customWeiXinMemberCard.description,
                    //date_info = new Senparc.Weixin.MP.AdvancedAPIs.Card.Card_UpdateDateInfo()
                    //{
                    //    //永久有效
                    //    type = "DATE_TYPE_PERMANENT"
                    //},
                    get_limit = 1,
                    can_share = false,
                    can_give_friend = false,
                    use_all_locations = customWeiXinMemberCard.use_all_locations
                }
            };
            ///临时修复 卡号展示模式为none时，实则为枚举0
            if (memberCardData.base_info.code_type == Card_CodeType.CODE_TYPE_NONE)
            {
                memberCardData.base_info.code_type = 0;
            }
            ///中部按钮
            if (customWeiXinMemberCard.is_center_enabled == true && ((!string.IsNullOrWhiteSpace(customWeiXinMemberCard.center_url)) || (!string.IsNullOrWhiteSpace(customWeiXinMemberCard.center_app_brand_pass))))
            {
                memberCardData.base_info.center_title = customWeiXinMemberCard.center_title;
                memberCardData.base_info.center_url = customWeiXinMemberCard.center_url;
                memberCardData.base_info.center_sub_title = customWeiXinMemberCard.center_sub_title;
                if (string.IsNullOrWhiteSpace(customWeiXinMemberCard.center_app_brand_user_name))
                {
                    memberCardData.base_info.center_app_brand_user_name = "";
                    memberCardData.base_info.center_app_brand_pass = "";
                }
                else
                {
                    memberCardData.base_info.center_app_brand_user_name = customWeiXinMemberCard.center_app_brand_user_name + "@app";
                    if (string.IsNullOrWhiteSpace(customWeiXinMemberCard.center_app_brand_pass))
                    {
                        memberCardData.base_info.center_app_brand_pass = GetMallcooMiniProgramUrl(customWeiXinMemberCard.center_url);
                    }
                    else
                    {
                        memberCardData.base_info.center_app_brand_pass = customWeiXinMemberCard.center_app_brand_pass;
                    }
                }
            }
            else
            {
                memberCardData.base_info.center_title = "";
                memberCardData.base_info.center_url = "";
                memberCardData.base_info.center_sub_title = "";
                memberCardData.base_info.center_app_brand_user_name = "";
                memberCardData.base_info.center_app_brand_pass = "";
            }

            var custom_fields = new List<CustomField_My>();
            ///是否支持积分
            if (customWeiXinMemberCard.supply_bonus)
            {
                memberCardData.supply_bonus = customWeiXinMemberCard.supply_bonus;
                memberCardData.bonus_url = customWeiXinMemberCard.bonus_url;
                if (string.IsNullOrEmpty(customWeiXinMemberCard.bonus_app_brand_user_name))
                {
                    memberCardData.bonus_app_brand_user_name = "";
                    memberCardData.bonus_app_brand_pass = "";
                }
                else
                {
                    memberCardData.bonus_app_brand_user_name = customWeiXinMemberCard.bonus_app_brand_user_name + "@app";
                    memberCardData.bonus_app_brand_pass = GetMallcooMiniProgramUrl(customWeiXinMemberCard.bonus_url);
                }
            }
            ///是否显示等级
            if (customWeiXinMemberCard.custom_field_level)
            {
                var _field = new CustomField_My()
                {
                    name_type = MemberCard_CustomField_NameType.FIELD_NAME_TYPE_LEVEL.ToString(),
                    url = customWeiXinMemberCard.custom_field_level_url,
                    name = "",
                    app_brand_user_name = customWeiXinMemberCard.custom_field_level_appId + "@app",
                    app_brand_pass = GetMallcooMiniProgramUrl(customWeiXinMemberCard.custom_field_level_url),
                };
                if (string.IsNullOrEmpty(customWeiXinMemberCard.custom_field_level_appId))
                {
                    _field.app_brand_user_name = "";
                    _field.app_brand_pass = "";
                }
                else
                {
                    _field.app_brand_user_name = customWeiXinMemberCard.custom_field_level_appId + "@app";
                    _field.app_brand_pass = GetMallcooMiniProgramUrl(customWeiXinMemberCard.custom_field_level_url);
                }
                custom_fields.Add(_field);
            }
            ///是否显示优惠券
            if (customWeiXinMemberCard.custom_field_coupon)
            {
                var _field = new CustomField_My()
                {
                    name_type = MemberCard_CustomField_NameType.FIELD_NAME_TYPE_COUPON.ToString(),
                    url = customWeiXinMemberCard.custom_field_coupon_url,
                    name = "",
                };
                if (string.IsNullOrEmpty(customWeiXinMemberCard.custom_field_coupon_appId))
                {
                    _field.app_brand_user_name = "";
                    _field.app_brand_pass = "";
                }
                else
                {
                    _field.app_brand_user_name = customWeiXinMemberCard.custom_field_coupon_appId + "@app";
                    _field.app_brand_pass = GetMallcooMiniProgramUrl(customWeiXinMemberCard.custom_field_coupon_url);
                }
                custom_fields.Add(_field);
            }
            if (customWeiXinMemberCard.custom_field1_enable)
            {
                var _field = new CustomField_My()
                {
                    name_type = "",
                    name = customWeiXinMemberCard.custom_field1_name,
                    url = customWeiXinMemberCard.custom_field1_url,
                };
                if (string.IsNullOrEmpty(customWeiXinMemberCard.custom_field1_appId))
                {
                    _field.app_brand_user_name = "";
                    _field.app_brand_pass = "";
                }
                else
                {
                    _field.app_brand_user_name = customWeiXinMemberCard.custom_field1_appId + "@app";
                    if (string.IsNullOrWhiteSpace(customWeiXinMemberCard.custom_field1_appPath))
                    {
                        _field.app_brand_pass = GetMallcooMiniProgramUrl(customWeiXinMemberCard.custom_field1_url);
                    }
                    else
                    {
                        _field.app_brand_pass = customWeiXinMemberCard.custom_field1_appPath;
                    }
                }
                custom_fields.Add(_field);
            }
            if (customWeiXinMemberCard.custom_field2_enable)
            {
                var _field = new CustomField_My()
                {
                    name_type = "",
                    name = customWeiXinMemberCard.custom_field2_name,
                    url = customWeiXinMemberCard.custom_field2_url,
                };
                if (string.IsNullOrEmpty(customWeiXinMemberCard.custom_field2_appId))
                {
                    _field.app_brand_user_name = "";
                    _field.app_brand_pass = "";
                }
                else
                {
                    _field.app_brand_user_name = customWeiXinMemberCard.custom_field2_appId + "@app";
                    if (string.IsNullOrWhiteSpace(customWeiXinMemberCard.custom_field2_appPath))
                    {
                        _field.app_brand_pass = GetMallcooMiniProgramUrl(customWeiXinMemberCard.custom_field2_url);
                    }
                    else
                    {
                        _field.app_brand_pass = customWeiXinMemberCard.custom_field2_appPath;
                    }
                }
                custom_fields.Add(_field);
            }
            if (customWeiXinMemberCard.custom_field3_enable)
            {
                var _field = new CustomField_My()
                {
                    name_type = "",
                    name = customWeiXinMemberCard.custom_field3_name,
                    url = customWeiXinMemberCard.custom_field3_url,
                };
                if (string.IsNullOrEmpty(customWeiXinMemberCard.custom_field3_appId))
                {
                    _field.app_brand_user_name = "";
                    _field.app_brand_pass = "";
                }
                else
                {
                    _field.app_brand_user_name = customWeiXinMemberCard.custom_field3_appId + "@app";
                    if (string.IsNullOrWhiteSpace(customWeiXinMemberCard.custom_field3_appPath))
                    {
                        _field.app_brand_pass = GetMallcooMiniProgramUrl(customWeiXinMemberCard.custom_field3_url);
                    }
                    else
                    {
                        _field.app_brand_pass = customWeiXinMemberCard.custom_field3_appPath;
                    }
                }
                custom_fields.Add(_field);
            }
            if (custom_fields.Count > 0)
            {
                memberCardData.custom_field1 = custom_fields[0];
                if (custom_fields.Count > 1)
                {
                    memberCardData.custom_field2 = custom_fields[1];
                    if (custom_fields.Count > 2 && !customWeiXinMemberCard.supply_bonus)
                    {
                        memberCardData.custom_field3 = custom_fields[2];
                    }
                    else
                    {
                        memberCardData.custom_field3 = new CustomField_My()
                        {
                            name = "",
                            name_type = "",
                            url = "",
                            app_brand_user_name = "",
                            app_brand_pass = "",
                        };
                    }
                }
                else
                {
                    memberCardData.custom_field2 = new CustomField_My()
                    {
                        name = "",
                        name_type = "",
                        url = "",
                        app_brand_user_name = "",
                        app_brand_pass = "",
                    };
                    memberCardData.custom_field3 = new CustomField_My()
                    {
                        name = "",
                        name_type = "",
                        url = "",
                        app_brand_user_name = "",
                        app_brand_pass = "",
                    };
                }
            }
            else
            {
                memberCardData.custom_field1 = new CustomField_My()
                {
                    name = "",
                    name_type = "",
                    url = "",
                    app_brand_user_name = "",
                    app_brand_pass = "",
                };
                memberCardData.custom_field2 = new CustomField_My()
                {
                    name = "",
                    name_type = "",
                    url = "",
                    app_brand_user_name = "",
                    app_brand_pass = "",
                };
                memberCardData.custom_field3 = new CustomField_My()
                {
                    name = "",
                    name_type = "",
                    url = "",
                    app_brand_user_name = "",
                    app_brand_pass = "",
                };
            }
            ///自定义链接1 custom_url
            if (customWeiXinMemberCard.custom_cell1 != null && !string.IsNullOrWhiteSpace(customWeiXinMemberCard.custom_cell1.name))
            {
                memberCardData.base_info.custom_url_name = customWeiXinMemberCard.custom_cell1.name;
                memberCardData.base_info.custom_url = customWeiXinMemberCard.custom_cell1.url;
                memberCardData.base_info.custom_url_sub_title = customWeiXinMemberCard.custom_cell1.tips;
                if (string.IsNullOrEmpty(customWeiXinMemberCard.custom_cell1.app_brand_user_name))
                {
                    memberCardData.base_info.custom_app_brand_user_name = "";
                    memberCardData.base_info.custom_app_brand_pass = "";
                }
                else
                {
                    memberCardData.base_info.custom_app_brand_user_name = customWeiXinMemberCard.custom_cell1.app_brand_user_name + "@app";
                    if (string.IsNullOrWhiteSpace(customWeiXinMemberCard.custom_cell1.app_brand_pass))
                    {
                        memberCardData.base_info.custom_app_brand_pass = $"pages/index/index?q={HttpUtility.UrlEncode(customWeiXinMemberCard.custom_cell1.url)}";
                    }
                    else
                    {
                        memberCardData.base_info.custom_app_brand_pass = customWeiXinMemberCard.custom_cell1.app_brand_pass;
                    }
                }
            }
            else
            {
                memberCardData.base_info.custom_url_name = "";
                memberCardData.base_info.custom_url = "";
                memberCardData.base_info.custom_url_sub_title = "";
                memberCardData.base_info.custom_app_brand_user_name = "";
                memberCardData.base_info.custom_app_brand_pass = "";
            }
            ///自定义链接2 custom_cell1
            if (customWeiXinMemberCard.custom_cell2 != null && !string.IsNullOrWhiteSpace(customWeiXinMemberCard.custom_cell2.name))
            {
                if (string.IsNullOrEmpty(customWeiXinMemberCard.custom_cell2.app_brand_user_name))
                {
                    memberCardData.custom_cell1 = new Card_MemberCard_Cell_My()
                    {
                        name = customWeiXinMemberCard.custom_cell2.name,
                        tips = customWeiXinMemberCard.custom_cell2.tips,
                        url = customWeiXinMemberCard.custom_cell2.url,
                        app_brand_user_name = "",
                        app_brand_pass = ""
                    };
                }
                else
                {
                    memberCardData.custom_cell1 = new Card_MemberCard_Cell_My()
                    {
                        name = customWeiXinMemberCard.custom_cell2.name,
                        tips = customWeiXinMemberCard.custom_cell2.tips,
                        url = customWeiXinMemberCard.custom_cell2.url,
                        app_brand_user_name = customWeiXinMemberCard.custom_cell2.app_brand_user_name + "@app",
                    };
                    if (string.IsNullOrWhiteSpace(customWeiXinMemberCard.custom_cell2.app_brand_pass))
                    {
                        memberCardData.custom_cell1.app_brand_pass = $"pages/index/index?q={HttpUtility.UrlEncode(customWeiXinMemberCard.custom_cell2.url)}";
                    }
                    else
                    {
                        memberCardData.custom_cell1.app_brand_pass = customWeiXinMemberCard.custom_cell2.app_brand_pass;
                    }
                }
            }
            else
            {
                memberCardData.custom_cell1 = new Card_MemberCard_Cell_My()
                {
                    name = "",
                    tips = "",
                    url = "",
                    app_brand_user_name = "",
                    app_brand_pass = ""
                };
            }
            ///自定义链接3 promotion_url
            if (customWeiXinMemberCard.custom_cell3 != null && !string.IsNullOrWhiteSpace(customWeiXinMemberCard.custom_cell3.name))
            {
                memberCardData.base_info.promotion_url_name = customWeiXinMemberCard.custom_cell3.name;
                memberCardData.base_info.promotion_url = customWeiXinMemberCard.custom_cell3.url;
                memberCardData.base_info.promotion_url_sub_title = customWeiXinMemberCard.custom_cell3.tips;
                if (string.IsNullOrEmpty(customWeiXinMemberCard.custom_cell3.app_brand_user_name))
                {
                    memberCardData.base_info.promotion_app_brand_user_name = "";
                    memberCardData.base_info.promotion_app_brand_pass = "";
                }
                else
                {
                    memberCardData.base_info.promotion_app_brand_user_name = customWeiXinMemberCard.custom_cell3.app_brand_user_name + "@app";
                    if (string.IsNullOrWhiteSpace(customWeiXinMemberCard.custom_cell3.app_brand_pass))
                    {
                        memberCardData.base_info.promotion_app_brand_pass = $"pages/index/index?q={HttpUtility.UrlEncode(customWeiXinMemberCard.custom_cell3.url)}";
                    }
                    else
                    {
                        memberCardData.base_info.promotion_app_brand_pass = customWeiXinMemberCard.custom_cell3.app_brand_pass;
                    }
                }
            }
            else
            {
                memberCardData.base_info.promotion_url_name = "";
                memberCardData.base_info.promotion_url = "";
                memberCardData.base_info.promotion_url_sub_title = "";
                memberCardData.base_info.promotion_app_brand_user_name = "";
                memberCardData.base_info.promotion_app_brand_pass = "";
            }

            if (customWeiXinMemberCard.pay_info != null && customWeiXinMemberCard.pay_info.swipe_card != null)
            {
                memberCardData.base_info.pay_info = new Pay_Info()
                {
                    swipe_card = new Card_BaseInfo_Swipe_Card()
                    {
                        is_swipe_card = customWeiXinMemberCard.pay_info.swipe_card.is_swipe_card
                    }
                };
            }

            return memberCardData;
        }

        #endregion

        static string GetMallcooMiniProgramUrl(string url)
        {
            return $"pages/index/index?q={HttpUtility.UrlEncode(url)}";
        }


        /// <summary>
        /// 获取商场会员卡类型
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="openApiAppID">开放平台配置</param>
        /// <param name="openApiPublicKey">开放平台配置</param>
        /// <param name="openApiPrivateKey">开放平台配置</param>
        /// <returns></returns>
        public async static Task<Dictionary<long, Mc.Custom.Entity.MallcooOpenPlatform.CardType.GetMallCardTypeModel>> GetMallCardTypes(long mallID, string openApiAppID, string openApiPublicKey, string openApiPrivateKey)
        {
            var mallCardTypes = new Dictionary<long, Mc.Custom.Entity.MallcooOpenPlatform.CardType.GetMallCardTypeModel>();
            var getMallCardTypeListResult = await McOpenApi.GetInstance.GetMallCardTypeList(openApiAppID, openApiPublicKey, openApiPrivateKey);
            if (getMallCardTypeListResult.Code == 1)
            {
                foreach (var item in getMallCardTypeListResult.Data)
                {
                    mallCardTypes[item.MallCardTypeID] = item;
                }
            }
            return mallCardTypes;
        }

        //public async static Task<string> GetMallCardTypeName()

        /// <summary>
        /// 获取猫酷用户信息，开放平台接口
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public async static Task<Entity.MallcooOpenPlatform.ContractModel.GetUserByMobileResult> GetMallUserInfoAsync(long mallID, string mobile, string appid, string publicKey, string privateKey)
        {
            return await McOpenApi.GetInstance.GetUserByMobile(mobile, appid, publicKey, privateKey);
        }

        public static async Task<string> GetAddCardCardExtAsync(long mallID, string card_id)
        {
            var cardSignResult = await Mc.OPService.Client.APIClient.GetInstance.GetCardSignAsync(new OPService.ContractModel.CardSignPostRequest()
            {
                MallID = mallID,
                card_id = card_id
            });
            return JsonConvert.SerializeObject(new { cardSignResult.Data.timestamp, nonce_srt = cardSignResult.Data.noncestr });
        }

        #region 获取AccessToken
        /// <summary>
        /// 通过OPService获取AccessToken
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static string GetAccessToken(long mallID)
        {
            return Mc.OPService.Client.APIClient.GetInstance.GetAccessToken(new OPService.ContractModel.AccessTokenRequest()
            {
                MallID = mallID
            }).Data;
        }

        /// <summary>
        /// 通过OPService获取AccessToken
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async static Task<string> GetAccessTokenAsync(long mallID)
        {
            var tokenResult = await Mc.OPService.Client.APIClient.GetInstance.GetAccessTokenAsync(new OPService.ContractModel.AccessTokenRequest()
            {
                MallID = mallID
            });
            return tokenResult.Data;
        }
        #endregion

        /// <summary>
        /// 【异步方法】使用包含accessToken的接口url和jsonString调用微信接口
        /// </summary>
        /// <typeparam name="T">返回类型</typeparam>
        /// <param name="url">包含accessToken的微信接口url</param>
        /// <param name="jsonString">json数据(String)</param>
        /// <returns></returns>
        public static async Task<T> WeiXinPostJsonAsync<T>(string url, string jsonString) where T : WxJsonResult, new()
        {
            string returnText = default(string);
            using (MemoryStream ms = new MemoryStream())
            {
                var bytes = Encoding.UTF8.GetBytes(jsonString);
                await ms.WriteAsync(bytes, 0, bytes.Length);
                ms.Seek(0, SeekOrigin.Begin);
                //var res = RequestUtility.HttpPostAsync(null, url, null, ms, timeOut: 2000);
                var content = new StringContent(jsonString, Encoding.UTF8, "application/json");
                CancellationTokenSource cts = new CancellationTokenSource();
                cts.CancelAfter(2000);
                try
                {
                    var res = await httpClient.PostAsync(url, content, cts.Token);
                    if (res != null && res.IsSuccessStatusCode)
                    {
                        returnText = await res.Content.ReadAsStringAsync();
                        var result = Senparc.Weixin.HttpUtility.Post.GetResult<T>(returnText);
                        return result;
                    }
                }
                catch (OperationCanceledException)
                { 
                    return new T { errcode = Senparc.Weixin.ReturnCode.系统繁忙此时请开发者稍候再试, errmsg = "请求超时" };
                }
                return new T { errcode = Senparc.Weixin.ReturnCode.系统繁忙此时请开发者稍候再试, errmsg = "请求失败" };
            }

        }

        public static long ToTimestampMs(DateTime time)
        {
            return (time.ToUniversalTime().Ticks - 621355968000000000) / 10000 / 1000;
        }

        public static int GetHanNumFromString(string str)
        {
            int count = 0;
            Regex regex = new Regex(@"^[\u4E00-\u9FA5]{0,}$");

            for (int i = 0; i < str.Length; i++)
            {
                if (regex.IsMatch(str[i].ToString()))
                {
                    count++;
                }
            }

            return count;
        }

        public static async Task<ContractModels.MessageTemplate.MessageTemplateSendResponse> SendTemplateMessage(ContractModels.MessageTemplate.MessageTemplateSendRequest request, string accessToken)
        {
            var urlFormat = string.Format(Senparc.Weixin.Config.ApiMpHost + "/cgi-bin/message/template/send?access_token={0}", accessToken.AsUrlData());

            string jsonData = JsonConvert.SerializeObject(request, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
            try
            {
                return await WeiXinPostJsonAsync<ContractModels.MessageTemplate.MessageTemplateSendResponse>(urlFormat, jsonData);
            }
            catch (Exception ex)
            {
                //int codeStart = ex.Message.IndexOf("错误代码：");
                //int codeEnd = ex.Message.IndexOf("，");
                return new ContractModels.MessageTemplate.MessageTemplateSendResponse()
                {
                    errcode = Senparc.Weixin.ReturnCode.系统繁忙此时请开发者稍候再试,
                    errmsg = ex.Message
                };
            }
        }
    }
}