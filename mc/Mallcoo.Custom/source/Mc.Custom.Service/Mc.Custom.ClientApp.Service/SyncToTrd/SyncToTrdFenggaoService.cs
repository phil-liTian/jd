using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.Extensions;
using Mc.Custom.Util;
using Newtonsoft.Json;
using RabbitMQ.Client.Framing.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.SyncToTrd
{
    /// <summary>
    /// 蜂高科技
    /// </summary>
    public class SyncToTrdFenggaoService : SyncToTrdBaseService<SyncToTrdFenggaoService.TrdApp>, ISyncToTrdOpenOrBindingMallCard, ISyncToTrdConsumeBonusService, ISyncToTrdReturnConsumeBonusService
    {
        const string MallExConfigKey_TrdApp = "FengGao_App";
        const int TrdAnyRetryNum = 3;
        public async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBindingMallCardAsync(MQOpenOrBindingMallCardModel model)
        {
            //获取app配置
            var trdApp = await GetTrdApp(model.MallID, MallExConfigKey_TrdApp);
            if (trdApp == null)
            {
                return new MQOpenOrBindingMallCardResponse() { Code = 0, Message = "应用未配置" };
            }
            //第三方CRM查询会员
            var trdUser = await GetMemberDetailAsync(model.MallID, trdApp, model.Mobile);
            if (trdUser != null)
            {
                return new MQOpenOrBindingMallCardResponse() { Code = 1, Message = "会员已存在" };
            }
            //第三方CRM开卡
            var trdOpenCard = await RegisterMemberAsync(model.MallID, trdApp, model.UserName, model.Mobile);
            if (trdOpenCard == null)
            {
                return new MQOpenOrBindingMallCardResponse() { Code = 0, Message = "第三方开卡失败" };
            }
            return new MQOpenOrBindingMallCardResponse() { };
        }
        public async Task<MQNoResultResponse> ConsumeBonusAsync(MQConsumeBonus model)
        {
            //获取app配置
            var trdApp = await GetTrdApp(model.MallID, MallExConfigKey_TrdApp);
            if (trdApp == null)
            {
                return new MQNoResultResponse() { Code = 0, Message = "应用未配置" };
            }
            var trdCardNoRes = await TryGetMemberNoAutoRegisterAsync(model.MallID, trdApp, model.UserName, model.Mobile);
            if (!trdCardNoRes.flag)
            {
                return new MQNoResultResponse() { Code = 0, Message = "自动第三方开卡失败" };
            }
            //第三方CRM增加积分
            var request = new PointRewardRequest()
            {
                memberNo = trdCardNoRes.memberNo,
                amount = (int)model.Bonus,
                industryCode = trdApp.FengGaoIndustryCode,
                ticketNo = model.TradeSerialNo,
                description = "消费积分",
            };
            //无TradeSerialNo使用TradeID
            if (string.IsNullOrWhiteSpace(request.ticketNo))
            {
                request.ticketNo = model.TradeID;
            }
            var trdRes = await PointRewardAsync(model.MallID, trdApp, request);
            return new MQNoResultResponse() { Code = trdRes is null ? 0 : 1 };
        }
        public async Task<MQNoResultResponse> ReturnConsumeBonusAsync(MQReturnConsumeBonusModel model)
        {
            //获取app配置
            var trdApp = await GetTrdApp(model.MallID, MallExConfigKey_TrdApp);
            if (trdApp == null)
            {
                return new MQNoResultResponse() { Code = 0, Message = "应用未配置" };
            }
            var trdCardNoRes = await TryGetMemberNoAutoRegisterAsync(model.MallID, trdApp, model.UserName, model.Mobile);
            if (!trdCardNoRes.flag)
            {
                return new MQNoResultResponse() { Code = 0, Message = "自动第三方开卡失败" };
            }
            //第三方CRM扣减积分
            var request = new PointRedemptionRequest()
            {
                memberNo = trdCardNoRes.memberNo,
                amount = (int)Math.Abs(model.ComsumeBonus),
                industryCode = trdApp.FengGaoIndustryCode,
                ticketNo = model.ReturnSerialNo,
                description = "退货退积分"
            };
            //无TradeSerialNo使用TradeID
            if (string.IsNullOrWhiteSpace(request.ticketNo))
            {
                request.ticketNo = model.TradeID;
            }
            var trdRes = await PointRedemptionAsync(model.MallID, trdApp, request);
            return new MQNoResultResponse() { Code = trdRes is null ? 0 : 1 };
        }

        private async Task<GetMemberDetailResponseModel> GetMemberDetailAsync(long mallId, TrdApp trdApp, string mobile)
        {
            //第三方CRM查询会员
            var trdUserRes = await TrdAPIAsync<BaseResponse<GetMemberDetailResponseModel>>(mallId, "xfenggaoGetMemberDetail", () =>
            {
                var datas = new Dictionary<string, string>()
                {
                    { "memberNo",""},
                    { "mobile",mobile},
                    { "mallCode",trdApp.FengGaoMallCode},
                };
                var args = BuildParams("/api/Profile21/GetMemberDetail", "GET", trdApp.AliyunStage, trdApp.AliyunAppKey, trdApp.AliyunAppSecret, trdApp.FengGaoAppKey, trdApp.FengGaoAppSercert, querys: datas);
                return args;
            }, retryNum: TrdAnyRetryNum, checkRetryFunc: null);
            if (trdUserRes.Item1.IsSuccess && trdUserRes.Item2?.code == 0)
            {
                return trdUserRes.Item2.body;
            }
            return null;
        }
        private async Task<RegisterMemberResponseModel> RegisterMemberAsync(long mallId, TrdApp trdApp, string name, string mobile)
        {
            //第三方CRM开卡
            var trdOpenCardRes = await TrdAPIAsync<BaseResponse<RegisterMemberResponseModel>>(mallId, "xfenggaoRegisterMember", () =>
            {
                var request = new RegisterMemberRequest()
                {
                    name = name,
                    mobile = mobile,
                    industryCode = trdApp.FengGaoIndustryCode,
                };
                //按文档说明，UserName为空时可以使用手机号
                if (string.IsNullOrWhiteSpace(request.name))
                {
                    request.name = mobile;
                }
                var datas = new Dictionary<string, string>()
                {
                    { "",JsonConvert.SerializeObject(request)},
                };
                var args = BuildParams("/api/Profile21/RegisterMember", "POST", trdApp.AliyunStage, trdApp.AliyunAppKey, trdApp.AliyunAppSecret, trdApp.FengGaoAppKey, trdApp.FengGaoAppSercert, bodys: datas);
                return args;
            }, retryNum: TrdAnyRetryNum, checkRetryFunc: null);
            if (trdOpenCardRes.Item1.IsSuccess && trdOpenCardRes.Item2?.code == 0)
            {
                return trdOpenCardRes.Item2.body;
            }
            return null;
        }

        private async Task<(bool flag, string memberNo)> TryGetMemberNoAutoRegisterAsync(long mallId, TrdApp trdApp, string name, string mobile)
        {
            //第三方CRM查询会员
            var trdUser = await GetMemberDetailAsync(mallId, trdApp, mobile);
            if (trdUser != null)
            {
                return (true, trdUser.memberNo);
            }
            //第三方CRM开卡
            var trdOpenCard = await RegisterMemberAsync(mallId, trdApp, name, mobile);
            if (trdOpenCard != null)
            {
                return (true, trdOpenCard.memberNo);
            }
            return (false, null);
        }

        private async Task<PointRewardResponseModel> PointRewardAsync(long mallId, TrdApp trdApp, PointRewardRequest request)
        {
            //第三方CRM开卡
            var trdOpenCardRes = await TrdAPIAsync<BaseResponse<PointRewardResponseModel>>(mallId, "xfenggaoPointReward", () =>
            {
                var datas = new Dictionary<string, string>()
                {
                    { "",JsonConvert.SerializeObject(request)},
                };
                var args = BuildParams("/api/Point21/Reward", "POST", trdApp.AliyunStage, trdApp.AliyunAppKey, trdApp.AliyunAppSecret, trdApp.FengGaoAppKey, trdApp.FengGaoAppSercert, bodys: datas);
                return args;
            }, retryNum: TrdAnyRetryNum, checkRetryFunc: null);
            if (trdOpenCardRes.Item1.IsSuccess && trdOpenCardRes.Item2?.code == 0)
            {
                return trdOpenCardRes.Item2.body;
            }
            return null;
        }

        private async Task<PointRedemptionResponseModel> PointRedemptionAsync(long mallId, TrdApp trdApp, PointRedemptionRequest request)
        {
            //第三方CRM开卡
            var trdOpenCardRes = await TrdAPIAsync<BaseResponse<PointRedemptionResponseModel>>(mallId, "xfenggaoPointRedemption", () =>
            {
                var datas = new Dictionary<string, string>()
                {
                    { "",JsonConvert.SerializeObject(request)},
                };
                var args = BuildParams("/api/Point21/Redemption", "POST", trdApp.AliyunStage, trdApp.AliyunAppKey, trdApp.AliyunAppSecret, trdApp.FengGaoAppKey, trdApp.FengGaoAppSercert, bodys: datas);
                return args;
            }, retryNum: TrdAnyRetryNum, checkRetryFunc: null);
            if (trdOpenCardRes.Item1.IsSuccess && trdOpenCardRes.Item2?.code == 0)
            {
                return trdOpenCardRes.Item2.body;
            }
            return null;
        }

        private List<string> BuildParams(string path, string method, string stage, string appKey, string appSecret, string fengGaoAppKey, string fengGaoAppSercert, Dictionary<String, String> querys = null, Dictionary<String, String> bodys = null, List<String> signHeaderPrefixList = null)
        {
            Dictionary<string, string> headers = new Dictionary<string, string>();

            var timestamp = DateTime.Now.ToUnixTimestampMillisecond().ToString();

            ////峰高验签头
            //headers.Add("appkey", fengGaoAppKey);
            //headers.Add("timestamp", timestamp);
            //蜂高签名
            var fengGaoSign = CryptoUtil.MD5_32(fengGaoAppKey + timestamp + fengGaoAppSercert);
            //headers.Add("sign", fengGaoSign);

            var anyParams = AliyunAPIGatewayHelper.BuildTrdAnyParams(path, method, stage, appKey, appSecret, headers, querys, bodys, signHeaderPrefixList);
            anyParams.Add(fengGaoAppKey);
            anyParams.Add(timestamp);
            anyParams.Add(fengGaoSign);
            if (querys != null)
            {
                foreach (var item in querys)
                {
                    anyParams.Add(item.Value);
                }
            }
            if (bodys != null)
            {
                foreach (var item in bodys)
                {
                    anyParams.Add(item.Value);
                }
            }
            return anyParams;
            //TrdAPIAsync<object>()
        }




        #region 实体
        public class TrdApp
        {
            public string AliyunStage { get; set; }
            public string AliyunAppKey { get; set; }
            public string AliyunAppSecret { get; set; }
            public string FengGaoAppKey { get; set; }
            public string FengGaoAppSercert { get; set; }
            public string FengGaoMallCode
            {
                get
                {
                    return FengGaoIndustryCode;
                }
            }
            public string FengGaoIndustryCode { get; set; }
        }

        public class RegisterMemberRequest
        {
            public string name { get; set; }
            public string mobile { get; set; }
            public string industryCode { get; set; }
        }

        /// <summary>
        /// 增加积分
        /// </summary>
        public class PointRewardRequest
        {
            /// <summary>
            /// 蜂高CRM会员编号 必填
            /// </summary>
            public string memberNo { get; set; }
            /// <summary>
            /// 积分数额 必填
            /// </summary>
            public int amount { get; set; }
            /// <summary>
            /// 详情，说明积分增加的原因
            /// </summary>
            public string description { get; set; }
            /// <summary>
            /// 产业编号，由蜂高提供 必填
            /// </summary>
            public string industryCode { get; set; }
            /// <summary>
            /// 产生积分记录对象编号 必填
            /// </summary>
            public string ticketNo { get; set; }
            ///// <summary>
            ///// 销售人名称或编号
            ///// </summary>
            //public string salePerson { get; set; }
            ///// <summary>
            ///// 具体来源
            ///// </summary>
            //public string registrator { get; set; }
        }
        public class PointRewardResponseModel
        {

        }

        /// <summary>
        /// 积分扣减
        /// </summary>
        public class PointRedemptionRequest
        {
            /// <summary>
            /// 蜂高CRM会员编号 必填
            /// </summary>
            public string memberNo { get; set; }
            /// <summary>
            /// 扣减的积分数额 传正值，不可小于等于0 必填
            /// </summary>
            public int amount { get; set; }
            /// <summary>
            /// 详情，说明积分增加的原因 必填
            /// </summary>
            public string description { get; set; }
            /// <summary>
            /// 产业编号，由蜂高提供 必填
            /// </summary>
            public string industryCode { get; set; }
            /// <summary>
            /// 产生积分记录对象编号 必填
            /// </summary>
            public string ticketNo { get; set; }
        }
        /// <summary>
        /// 积分扣减
        /// </summary>
        public class PointRedemptionResponseModel
        {
            public int pointChange { get; set; }
            /// <summary>
            /// 扣减后用户的积分余额
            /// </summary>
            public int balance { get; set; }
            /// <summary>
            /// 积分变动标识
            /// </summary>
            public string codeNo { get; set; }
        }

        public class BaseResponse<T>
        {
            public int code { get; set; }
            public string message { get; set; }
            public T body { get; set; }
        }
        public class GetMemberDetailResponseModel
        {
            public string memberNo { get; set; }
            public string name { get; set; }
            public string firstName { get; set; }
            public string mobile { get; set; }
            public string logo { get; set; }
            public string status { get; set; }
            public long? levelID { get; set; }
            public string levelName { get; set; }
            public object mall { get; set; }
            public decimal pointAmount { get; set; }
            public bool? isLockPoint { get; set; }
        }
        public class RegisterMemberResponseModel
        {
            public bool isNewMember { get; set; }
            public string memberNo { get; set; }
        }
        #endregion
    }
}
