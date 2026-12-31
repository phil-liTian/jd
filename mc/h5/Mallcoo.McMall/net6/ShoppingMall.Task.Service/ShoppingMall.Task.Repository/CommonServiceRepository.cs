using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class CommonServiceRepository
    {
        public static CommonServiceRepository GetInstance = null;
        static CommonServiceRepository()
        {
            GetInstance = new CommonServiceRepository();

            #region 公共服务
            var commonRpcClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(System.Configuration.ConfigurationManager.AppSettings["Service_Common"]);
            Mc.Common.Service.Client.CommonServiceClient.Init(commonRpcClient);
            #endregion
        }

        #region Shop 相关

        /// <summary>
        /// 获取商户详情
        /// </summary>
        /// <param name="id">shopID</param>
        /// <returns></returns>
        public string GetShopCode(long id)
        {
            #region 兼容虚拟商户
            if (id == RepositoryConfig.VirtulShopID) { return string.Empty; }
            #endregion

            var request = new Mc.Common.Service.ContractModel.GetShopInfoRequest() { ShopID = id };
            var response = Mc.Common.Service.Client.CommonServiceClient.GetInstance.GetShopInfo(request);
            if (response.Code == 1)
            {
                return response.Data.ShopCode;
            }
            return "";
        }

        #endregion
    }
}
