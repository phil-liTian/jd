using Mc.Custom.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 中旅
    /// </summary>
    public class CTGService
    {
        private const string Trd_CTGMemberGateway = "CTGMemberGateway";
        private const string MallExconfig_CTGMemberGatewayApp = "CTGMemberGateway_App";

        private App _app;

        /// <summary>
        /// 中旅中台APP
        /// </summary>
        public class App
        {
            /// <summary>
            /// AppId
            /// </summary>
            public string AppId { get; set; }
            /// <summary>
            /// AppKey
            /// </summary>
            public string AppKey { get; set; }
            /// <summary>
            /// 线下门店景区编码
            /// </summary>
            public string MerchantParkCode { get; set; }
            /// <summary>
            /// 线下门店服务编码
            /// </summary>
            public string MerchantServiceCode { get; set; }
            /// <summary>
            /// 会员系统-TESB服务编码
            /// </summary>
            public string MemberServiceCode { get; set; }
        }

        public class GreatWallRequest
        {
            /// <summary>
            /// 请求ID，每次请求唯一
            /// </summary>
            public string requestId { get; set; }
            /// <summary>
            /// 中旅接口中心分配的平台ID
            /// </summary>
            public string appId { get; set; }
            /// <summary>
            /// 接口名
            /// </summary>
            public string name { get; set; }
            /// <summary>
            /// 请求参数JSON体，详见各接口请求参数说明
            /// </summary>
            public string bizContent { get; set; }
            /// <summary>
            /// 请求时间戳
            /// </summary>
            public string timestamp { get; set; }
            /// <summary>
            /// 版本号
            /// </summary>
            public string version { get; set; }
            /// <summary>
            /// 签名
            /// </summary>
            public string sign { get; set; }
        }

        public class GreatWallResponse<T>
        {
            /// <summary>
            /// 10000:成功
            /// </summary>
            public string code { get; set; }
            public string msg { get; set; }
            public GreatWallResponseData<T> data { get; set; }
        }
        public class GreatWallResponseData<T>
        {
            /// <summary>
            /// 业务方相应码 200:成功
            /// </summary>
            public int status { get; set; }
            public GreatWallResponseDataData<T> data { get; set; }
        }
        public class GreatWallResponseDataData<T>
        {
            /// <summary>
            /// 业务方相应码 success:成功
            /// </summary>
            public string status { get; set; }
            public T data { get; set; }
        }
        /// <summary>
        /// 2.1.1.	会员注册
        /// </summary>
        public class MemberMobileRegisterRequest
        {
            /// <summary>
            /// 中旅接口中心-会员系统服务编码
            /// </summary>
            public string memberServiceCode { get; set; }
            /// <summary>
            /// 门店所属景区编码
            /// </summary>
            public string merchantParkCode { get; set; }
            /// <summary>
            /// 第三方系统服务编码
            /// </summary>
            public string merchantServiceCode { get; set; }
            /// <summary>
            /// 店铺编码
            /// </summary>
            public string merchantCode { get; set; }
            /// <summary>
            /// 手机号
            /// </summary>
            public string mobile { get; set; }
            /// <summary>
            /// 头像
            /// </summary>
            public string headImg { get; set; }
            /// <summary>
            /// 姓名
            /// </summary>
            public string name { get; set; }
            /// <summary>
            /// 性别
            /// </summary>
            public string sex { get; set; }
            /// <summary>
            /// 身份证号码
            /// </summary>
            public string idCard { get; set; }
            /// <summary>
            /// 生日
            /// </summary>
            public string birthday { get; set; }
            /// <summary>
            /// 人脸URL
            /// </summary>
            public string face { get; set; }
        }

        /// <summary>
        /// 开绑卡消息订阅
        /// </summary>
        /// <param name="requestData"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> MQOpenOrBindingMallCardAsync(ContractModel.MallCard.MQOpenOrBindingMallCardModel requestData)
        {
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = requestData.MallID,
                UID = requestData.UID,
            });
            if (userRes.Code == 1)
            {
                var bizContent = new MemberMobileRegisterRequest()
                {
                    mobile = requestData.Mobile,
                };
                if (userRes.Data.Birthday.HasValue)
                {
                    bizContent.birthday = userRes.Data.Birthday.Value.ToString("yyyy-MM-dd");
                }
                if (userRes.Data.Gender_New.HasValue)
                {
                    switch (userRes.Data.Gender_New.Value)
                    {
                        case Mall.Enum.GenderType.Male:
                            bizContent.sex = "male";
                            break;
                        case Mall.Enum.GenderType.Female:
                            bizContent.sex = "female";
                            break;
                    }
                }
                var regRes = await MemberMobileRegister(requestData.MallID, bizContent);
                return regRes;
            }
            else
            {
                return new ContractModel.ResponseModel() { Code = userRes.Code, Message = userRes.Message };
            }
        }

        /// <summary>
        /// 通过手机号注册用户
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="bizContent"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<string>> MemberMobileRegister(long mallId, MemberMobileRegisterRequest bizContent)
        {
            var response = await MemberGatewayPostAsync<string, MemberMobileRegisterRequest>(mallId, "member.mobile.register", bizContent, bizContentOptions: (app, _bizContent) =>
            {
                _bizContent.memberServiceCode = app.MemberServiceCode;
                _bizContent.merchantParkCode = app.MerchantParkCode;
                _bizContent.merchantServiceCode = app.MerchantServiceCode;
            });
            if (response.Code == 1)
            {
                if (response.Data.status == "success")
                {
                    return new ContractModel.ResponseModel<string>()
                    {
                        Code = 1,
                        Data = response.Data.data,
                    };
                }
                return new ContractModel.ResponseModel<string>()
                {
                    Code = 0,
                    Data = response.Data.data,
                    Message = "第三方业务未成功"
                };
            }
            return new ContractModel.ResponseModel<string>()
            {
                Code = 0,
                Message = response.Message
            };
        }

        /// <summary>
        /// 获取App
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<App> GetAppAsync(long mallId)
        {
            if (_app == null)
            {
                var appConfig = await MallExtentionConfigService.GetMallExtentionConfigValue<App>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = mallId,
                    ConfigKey = MallExconfig_CTGMemberGatewayApp,
                });
                if (appConfig.Item1)
                {
                    _app = appConfig.Item2;
                }
            }
            return _app;
        }


        /// <summary>
        /// 请求网关接口
        /// </summary>
        /// <param name="mallId">Mallcoo商场ID</param>
        /// <param name="name">接口名</param>
        /// <param name="bizContent">请求数据</param>
        /// <param name="version">默认"1.0"</param>
        /// <param name="bizContentOptions"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<GreatWallResponseDataData<TResule>>> MemberGatewayPostAsync<TResule, TContent>(long mallId, string name, TContent bizContent, string version = "1.0", Action<CTGService.App, TContent> bizContentOptions = null)
        {
            var res = new ContractModel.ResponseModel<GreatWallResponseDataData<TResule>>() { Code = 0 };
            //获取app信息
            var app = await GetAppAsync(mallId);
            if (app == null)
            {
                res.Code = -1;
                res.Message = "未配置中旅接口App信息";
                return res;
            }
            if (bizContentOptions != null)
            {
                bizContentOptions(app, bizContent);
            }
            //构造请求
            var request = new GreatWallRequest()
            {
                appId = app.AppId,
                name = name,
                version = version,
                requestId = Guid.NewGuid().ToString(),
                timestamp = DateTime.Now.ToMilliseconds(),
                bizContent = Newtonsoft.Json.JsonConvert.SerializeObject(bizContent),
            };
            //签名 request属性按字典顺序处理,两头添加key,因参数固定，此处直接硬编码
            string signParam = $"{app.AppKey}appId{request.appId}bizContent{request.bizContent}name{request.name}requestId{request.requestId}timestamp{request.timestamp}version{request.version}{app.AppKey}";
            request.sign = signParam.MD5String();

            //从接口获取
            var trdRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = mallId,
                Method = Trd_CTGMemberGateway,
                Args = new List<string> {
                        request.requestId,
                        request.appId,
                        request.bizContent,
                        request.name,
                        request.sign,
                        request.version,
                        request.timestamp,
                    }
            });
            if (trdRes.Code == 1 && trdRes.Data != null && trdRes.Data.IsSuccess)
            {
                var response = Newtonsoft.Json.JsonConvert.DeserializeObject<GreatWallResponse<TResule>>(trdRes.Data.Response);
                if (response.code == "10000" && response.data != null)
                {
                    if (response.data.status == 200 && response.data.data != null)
                    {
                        res.Code = 1;
                        res.Data = response.data.data;
                        return res;
                    }
                }
            }
            res.Message = trdRes.Message;
            return res;
        }

    }
}
