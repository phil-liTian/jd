using Mc.Mall.Code;
using Mc.OPService.ContractModel;
using OuterApi.Common;
using OuterApi.Models.TianJinJoyCity;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OuterApi.Services
{
    public class TianJinJoyCityService
    {
        /// <summary>
        /// 天津大悦城--积分变动消息推送
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static ScoreChangeMegPushResponse ScoreChangeMegPush(ScoreChangeMegPushRequest request)
        {
            ScoreChangeMegPushResponse response = new ScoreChangeMegPushResponse();
            try
            {
                if (request == null || request.openid == null || string.IsNullOrEmpty(request.mall_id))
                {
                    response.code = 1;
                    response.result_code = 1;//参数异常
                    return response;
                }
                long mid = 10232;
                if (DicMallID.ContainsKey(request.mall_id))
                {
                    mid = DicMallID[request.mall_id];
                }
                else
                {
                    response.code = 2;
                    response.result_code = 2;//项目编号异常
                    return response;
                }
                if (request.openid.Any())
                {
                    string keyword4 = request.date.StringToDateTime("yyyy-MM-dd HH:mm:ss").Value.ToString("yyyy年MM月dd日 HH:mm:ss");
                    //参数名称在微信后台查看
                    Dictionary<string, Dictionary<string, string>> dic = new Dictionary<string, Dictionary<string, string>>()
                    {
                        { "first",new Dictionary<string, string>()
                            {
                                { "value", "尊敬的大悦城会员，您的帐户积分变动如下：" },
                                { "color", "#000000" }
                            }
                        },
                        { "keyword1",new Dictionary<string, string>()
                            {
                                { "value", request.cardNo },
                                { "color", "#000000" }
                            }
                        },
                        { "keyword2",new Dictionary<string, string>()
                            {
                                { "value",request.score},
                                { "color", "#000000" }
                            }
                        },
                        { "keyword3",new Dictionary<string, string>()
                            {
                                { "value", request.balanceScore },
                                {"color", "#000000" }
                            }
                        },
                        { "keyword4",new Dictionary<string, string>()
                            {
                                { "value", ChangeBiz(request.biz) },
                                { "color", "#000000" }
                            }
                        },
                        { "remark",new Dictionary<string, string>()
                            {
                                { "value", "积分可兑换精美礼品、购物抵扣现金、参与精致沙龙。周四会员日餐饮5折+10倍积分，其他品牌2倍积分，积分商城12点上新。点击了解更多，会员热线：028-65168866" },
                                { "color", "#000000" }
                            }
                        }
                    };
                    foreach (var op in request.openid)
                    {
                        //MallCardGetRequest mallCardGetRequest = new MallCardGetRequest()
                        //{
                        //    MallID = request.mall_id.ToLong(),
                        //    CardNO = request.cardNo,
                        //    ISRealBonus = false
                        //};
                        //var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardGetRequest);
                        SendTemplateMessageRequest sendTemplate = new SendTemplateMessageRequest()
                        {
                            MallID = mid,
                            templateID = DicTemplateID[mid],
                            OpenID = op.id,
                            dataFormat = 1,
                            PlatForm = Mc.OPService.Enum.PlatForm.WeiXin,
                            data = dic.ToJson(),
                            url = DicMegUrl[mid]
                        };
                        var res = Mc.OPService.Client.APIClient.GetInstance.SendTemplateMessage(sendTemplate);
                        if (res.Code == Mc.OPService.Code.CodeEnum.Success)
                        {
                            response.code = 0;
                            response.result_code = 0;
                        }
                        else
                        {
                            response.code = res.Code.GetValue();
                            response.code = res.Code.GetValue();
                        }
                    }
                    return response;
                }
                else
                {
                    response.code = 3;
                    response.result_code = 3;//无openid
                    return response;
                }
            }
            catch (Exception)
            {
                response.code = 500;
                response.result_code = 500;//异常
                return response;
            }
        }

        public static string ChangeBiz(string biz)
        {
            switch (biz)
            {
                case "1":
                    return "消费";
                case "2":
                    return "补录";
                case "3":
                    return "调整";
                case "4":
                    return "抵现";
                case "5":
                    return "礼品兑换";
                case "6":
                    return "礼品退还";
                case "7":
                    return "参与活动";
                case "8":
                    return "退货";
                case "9":
                    return "退抵现";
                case "10":
                    return "过期";
                case "11":
                    return "注册赠送";
                case "12":
                    return "签到赠送";
                case "13":
                    return "活动赠送";
                default:
                    return "";
            }
        }

        public static Dictionary<string, long> DicMallID = new Dictionary<string, long>()
        {
            { "000009",10026},//成都大悦城
            { "10232",10232}//测试环境
        };

        public static Dictionary<long, string> DicTemplateID = new Dictionary<long, string>()
        {
            { 10026,"yRXZvOmnK7TMXVA1yVLS0I6VKiDk2QvrRX0b7fc_BdA"},//成都大悦城
            { 10232,"nyC05nvKffrH47-vzwTHiP59gfr3TcavyH4KOu_89k0"}//测试环境
        };

        public static Dictionary<long, string> DicMegUrl = new Dictionary<long, string>()
        {
            { 10026,"https://m.mallcoo.cn/a/gift/10026"},
            { 10232,"https://m-t.mallcoo.cn/a/gift/10232"}
        };

    }




}