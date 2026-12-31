using Mc.OPService.ContractModel;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.WebSite
{
    public class OPServiceClient
    {
        
        private static OPServiceClient _instance = null;

        private RpcHttpClient _client;

        private OPServiceClient(RpcHttpClient client)
        {
            _client = client;
        }
        //
        // 摘要:
        //     获取实例
        public static OPServiceClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行Mc.OPService.Client.APIClient.Init初始化方法");
                }

                return _instance;
            }
        }
        public static void Init(RpcHttpClient client)
        {
            _instance = new OPServiceClient(client);
        }
        public ResponseModel QrCodeJumpDelete(string appId, long mallId, string prefix)
        {
            var request = new WeixinQrCodeJumpDeleteRequest(appId,mallId,prefix);
            return _client.Post<WeixinQrCodeJumpDeleteRequest, ResponseModel>("/wx/qr/qrCodeJumpDelete", request);
        }
    }
}
