using Mc.Mall.MP.WebSite;
using Mc.OPService.ContractModel;
using Mc.OPService.ContractModel.WxCard;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Client
{
    /// <summary>
    /// 内容管理API客户端（自己封装的）
    /// </summary>
    public class APIClient
    {
        #region 初始化
        private static APIClient _instance = null;
        private RpcHttpClient _client;

        /// <summary>
        /// 获取实例
        /// </summary>
        public static APIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行AuthAPIClient.Init初始化方法");
                }
                return _instance;
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="baseUrl"></param>
        /// <param name="mediaType"></param>
        /// <param name="timeout"></param>
        private APIClient(RpcHttpClient client)
        {
            this._client = client;
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="baseUrl"></param>
        /// <param name="mediaType"></param>
        /// <param name="timeout"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new APIClient(client);
        }

        ///// <summary>
        ///// 异常处理
        ///// </summary>
        ///// <typeparam name="TResult"></typeparam>
        ///// <param name="result"></param>
        ///// <param name="httpResponse"></param>
        //protected override void ErrorResponseHandler<TResult>(ref TResult result, System.Net.Http.HttpResponseMessage httpResponse)
        //{
        //    throw new Exception("异常：" + httpResponse.ToString());
        //}


        /// <summary>
        /// 内容分类列表
        /// </summary>
        private static string _APIUrl_GetCategoryList = WebConfig.SiteDomain_ContentAPI + "category/getlist";
        /// <summary>
        /// 内容列表
        /// </summary>
        private static string _APIUrl_GetListByName = WebConfig.SiteDomain_ContentAPI + "article/GetListByName";
        #endregion

        #region api

        /// <summary>
        /// 获取微信jsapi签名等参数值
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetCategoryListModel> GetCategoryList(GetCategoryListRequest request)
        {
            var res = _client.Post<GetCategoryListRequest, ResponseModel<GetCategoryListModel>>(_APIUrl_GetCategoryList, request);
            return res;
        }

        #endregion

    }
}

public class GetCategoryListRequest : RequestModel
{
    public long Mid { get; set; }
    public long? PID { get; set; }
    public long? PI { get; set; }
    public long PS { get; set; }

    public GetCategoryListRequest()
    {

    }
}

public class GetCategoryListModel
{
    public List<ContentCategoryModel> List {get;set;}
    public string Pname { get; set; }
}

public class ContentCategoryModel {
    public long ID { get; set; }
    /// <summary>
    /// 标题
    /// </summary>
    public string t { get; set; }
    /// <summary>
    /// 副标题
    /// </summary>
    public long pid { get; set; }
    /// <summary>
    /// 图片
    /// </summary>
    public long p { get; set; }

    public string st { get; set; }
    public bool ha { get; set; }
    public bool hs { get; set; }
    public bool isdt { get; set; }


}

