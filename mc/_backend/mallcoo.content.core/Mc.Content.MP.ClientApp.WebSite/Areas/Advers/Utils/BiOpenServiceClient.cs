using Raven.Rpc.HttpProtocol;

namespace Mc.Content.MP.ClientApp.WebSite.Areas.Advers.Utils
{
    /// <summary>
    /// biopenapi
    /// </summary>
    public class BiOpenServiceClient
    {
        #region 初始化
        private static BiOpenServiceClient _instance = null;
        private RpcHttpClient _client;
        /// <summary>
        /// 获取实例
        /// </summary>
        public static BiOpenServiceClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行BiOpenService.Init初始化方法");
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
        private BiOpenServiceClient(RpcHttpClient client)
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
            _instance = new BiOpenServiceClient(client);
        }

        #endregion

        #region 获取商场标签数据
        private string GetMallTagsUrl = "Query/GetMallTags/v3";
        public ResponseItem<List<GetMallTagsResponse>> GetMallTagList(GetMallTagsRequest request)
        {
            var res = _client.Post<GetMallTagsRequest, ResponseItem<List<GetMallTagsResponse>>>(GetMallTagsUrl, request);
            return res;
        }
        #endregion
    }


    #region 入参与返回

    #region 获取商场标签
    public class GetMallTagsRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }
        /// <summary>
        /// 是否同时查下CDP集团项目标签
        /// </summary>
        public bool isShowGroup { get; set; } = false;
    }

    public class GetMallTagsResponse
    {
        /// <summary>
        /// CDP项目ID
        /// </summary>
        public string projectID { get; set; }
        /// <summary>
        /// CDP项目名称
        /// </summary>
        public string projectName { get; set; }
        /// <summary>
        /// 0=单项目，1=集团项目
        /// </summary>
        public int projectType { get; set; }
        /// <summary>
        /// 标签集合
        /// </summary>
        public List<TagItem> tags { get; set; }

    }

    public class TagItem
    {
        /// <summary>
        /// 标签分类，isTag=false时有值  
        /// </summary>
        public string label { get; set; }
        /// <summary>
        /// 是否为标签  等于true时，取
        /// </summary>
        public bool isTag { get; set; }
        /// <summary>
        /// 标签
        /// </summary>
        public List<ChildItem> children { get; set; }
    }

    public class ChildItem
    {
        /// <summary>
        /// 标签组，isTag=true时有值
        /// </summary>
        public string group { get; set; }
        /// <summary>
        /// 标签分类，isTag=false时有值	
        /// </summary>
        public string label { get; set; }
        /// <summary>
        /// 是否为标签
        /// </summary>
        public bool isTag { get; set; }
        /// <summary>
        /// 是否为集团标签
        /// </summary>
        public bool isGroupLabel { get; set; }

    }
    #endregion

    #endregion
}
