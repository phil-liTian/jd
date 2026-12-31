using Mallcoo.LiteApp.Business.UserRiskControlClient.Model;
using Mallcoo.LiteApp.Business.UserRiskControlClient.Request;
using Mallcoo.LiteApp.Business.UserRiskControlClient.Response;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Business.UserRiskControlClient
{
    public  class UserRiskControlClient
    {
        #region 初始化

        private static UserRiskControlClient _instance = null;
        private static RpcHttpClient _client;

        static Log _log = new Mallcoo.LiteApp.Business.Log(nameof(UserRiskControlClient));

        #endregion

        #region 获取实例

        /// <summary>
        /// 获取实例
        /// </summary>
        public static UserRiskControlClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("UserRiskControlClient.Init初始化方法");
                }
                return _instance;
            }
        }

        #endregion

        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private UserRiskControlClient(RpcHttpClient client)
        {
            _client = client;
        }

        #endregion

        #region 初始化方法

        /// <summary>
        /// 初始化方法
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new UserRiskControlClient(client);
        }

        #endregion


        /// <summary>
        /// 用户拦截
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public static BaseResponse<InterceptModel> Intercept(InterceptRequest request)
        {
            return _client.Post<InterceptRequest, BaseResponse<InterceptModel>>("user/intercept", request);
        }

        /// <summary>
        /// 封装
        /// </summary>
        /// <param name="request"></param>
        public static void UserRiskControl(InterceptRequest request)
        {
            BaseResponse<InterceptModel> postUserRisk = null;
            try
            {
                request.snsType = 8;
                postUserRisk =UserRiskControlClient.Intercept(request);
            }
            catch (Exception ex)
            {
                _log.Error(ex, "用户拦截接口异常：" + Newtonsoft.Json.JsonConvert.SerializeObject(request));
            }
            if (postUserRisk==null||postUserRisk.Code != 1 || postUserRisk.Data == null)
            {
                return;
            }
            //网关Code不等于1时，放行

            if (postUserRisk.Data.BizCode != 1 || postUserRisk.Data.Data == null)
            {
                // 业务BizCode不等于1时，放行
                return;
            }
            //0 － 表示不做任何拦截
            //10－用户冻结，不做任何处理，维持原来拦截(拦截登录)
            //20－【黑名单】禁止登录或者注册，作引导－【您使用的手机号存在风险－请前往客服台寻找工作人员处理】
            //30－【号段(禁止）】禁止登录或者注册，进行引导(与20一致）－【您使用的手机号存在风险－请前往客服台寻找工作人员处理】
            //31－【号段(需小程序组件登录)】禁止登录或者注册，进行引导－小程序环境－【请使用 快捷登录 完成注册登录】
            //31－【号段(需小程序组件登录)】禁止登录或者注册，进行引导－h5等其它环境－【请从小程序中登录并使用】
            if (postUserRisk.Data.Data.InterceptCode == 20 || postUserRisk.Data.Data.InterceptCode == 30 || postUserRisk.Data.Data.InterceptCode == 31)
            {
                throw new UserRiskControlException(Mallcoo.LiteApp.Code.ApiReponseCode.Error, "您使用的手机号存在风险,请前往客服台寻找工作人员处理", postUserRisk.Data.Data);
            }
        }
    }
}
