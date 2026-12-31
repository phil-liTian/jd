using Raven.Rpc.HttpProtocol;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.WebSite.Core.APIClient
{
    /// <summary>
    /// CMS接口调用客户端
    /// </summary>
    //public class CMSAPIClient : APIClient<Result>
    //{
    //    #region GetInstance

    //    private static Lazy<CMSAPIClient> _instance = new Lazy<CMSAPIClient>(() => new CMSAPIClient(WebConfig.SiteDomain_CMSService));
    //    /// <summary>
    //    /// 获取实例
    //    /// </summary>
    //    public static CMSAPIClient GetInstance
    //    {
    //        get
    //        {
    //            return _instance.Value;
    //        }
    //    }

    //    private CMSAPIClient(string baseUrl)
    //        : base(baseUrl)
    //    { }

    //    #endregion

    //    /// <summary>
    //    /// 默认参数
    //    /// </summary>
    //    protected override IDictionary<string, string> DefaultParameters
    //    {
    //        get { return HttpContextData.DefaultParameters; }
    //    }

    //    private static void _instance_DefaultUrlParametersHandler(ref IDictionary<string, string> urlParameters)
    //    {
    //        urlParameters["_token"] = Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.GetToken();
    //    }

    //    /// <summary>
    //    /// 异常信息处理
    //    /// </summary>
    //    /// <typeparam name="T"></typeparam>
    //    /// <param name="result"></param>
    //    /// <param name="message"></param>
    //    protected override void ErrorResult<T>(ref T result, string message)
    //    {
    //        (result as Result).Message = message;
    //        (result as Result).Code = CodeEnum.Error;
    //    }
    //}

    public class CMSAPIClient
    {
        #region GetInstance
        
        private static CMSAPIClient _instance = null;

        /// <summary>
        /// 获取实例
        /// </summary>
        public static CMSAPIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行CMSAPIClient.Init初始化方法");
                }
                return _instance;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public static Raven.Rpc.IContractModel.RequestModel RequestModel
        {
            get { return new Raven.Rpc.IContractModel.RequestModel(); }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private CMSAPIClient(RpcHttpClient client)
        {
            _client = client;
            _client.DefaultUrlParametersHandler += _instance_DefaultUrlParametersHandler;
            _client.ErrorResponseHandler += _instance_ErrorResponseHandler;
        }

        #endregion

        public static RpcHttpClient _client;



        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new CMSAPIClient(client);
        }

        private static void _instance_DefaultUrlParametersHandler(ref IDictionary<string, string> urlParameters)
        {
            urlParameters["_token"] = Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.GetToken();
        }


        private static object _instance_ErrorResponseHandler(Exception ex, RpcContext rpcContext)
        {
            return new Mc.MPUserIdentity.ContractModel.ResponseModel() { Code = Mc.MPUserIdentity.Code.CodeEnum.Error, Message = ex != null ? ex.Message : "" };
        }


        #region 具体调用封装
        /// <summary>
        /// 获取省市区
        /// </summary>
        /// <returns></returns>
        public static Result<RegionDomain> GetRegion()
        {
            var data = new Dictionary<string, string>();
            data.Add("depth", "1");
            data.Add("parentID", "-1");
            var result = _client.Get<Result<RegionDomain>>(CMSAPIUrlConfig.Region_Get, data);

            return result;
        }
        #endregion
    }

}
