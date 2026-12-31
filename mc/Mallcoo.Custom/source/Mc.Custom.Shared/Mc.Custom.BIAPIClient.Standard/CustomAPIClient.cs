using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BIAPIClient
{
    internal class CustomAPIClient
    {
        private static CustomAPIClient _Init;
        private RpcHttpClient _client;
        #region 实体类
        public class BIRequestConfigRequest : RequestModel
        {
            public long MallID { get; set; }
            public List<string> APIKeys { get; set; }
        }
        public class ResponseModel<TData> : Raven.Rpc.IContractModel.ResponseModel<int>
        {
            /// <summary>
            /// 业务执行状态
            /// </summary>
            public override int Code { get { return m; } }
            public int m { get; set; }
            /// <summary>
            /// 消息
            /// </summary>
            public override string Message { get { return e; } }
            public string e { get; set; }
            /// <summary>
            /// 响应数据
            /// </summary>
            public TData Data { get { return d; } }
            public TData d { get; set; }
        }
        public class BIRequestConfigResponse : CustomAPIClient.ResponseModel<List<ContractModel.BIRequestConfigModel>>
        {
        }
        
        

        public class BIRequestConfigOtherData
        {
            public Dictionary<string,string> RequestHeader { get; set; }
        }
        #endregion
        #region 单例化
        public static CustomAPIClient GetInstance
        {
            get
            {
                //if (_Init == null)
                //{
                //    throw new Exception($"请先执行{typeof(CustomAPIClient).FullName}.Init方法初始化客户端");
                //}
                return _Init;
            }
        }
        public CustomAPIClient(RpcHttpClient rpcHttpClient)
        {
            _client = rpcHttpClient;
        }
        public static void Init(RpcHttpClient rpcHttpClient)
        {
            _Init = new CustomAPIClient(rpcHttpClient);
        }
        #endregion
        /// <summary>
        /// 获取BI请求接口配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        internal async Task<BIRequestConfigResponse> BIRequestConfig(BIRequestConfigRequest request)
        {
            return await _client.PostAsync<BIRequestConfigRequest, BIRequestConfigResponse>("BI/GetBIRequestConfig", request);
        }
    }
}
