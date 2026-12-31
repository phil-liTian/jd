using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.HttpProtocol.Tracing;
using Mc.Mall.Service.ContractModel;
using System.Configuration;

namespace Mc.Tuan.AllClientService
{
    public class MallService
    {
        static MallService()
        {
            var mallServiceRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Service_Mall"]);
            //mallServiceRpc.RegistTracing("TuanAPI", "团购API", ConfigurationManager.AppSettings["Enviroment"]);
            Mall.Client.APIClient.Init(mallServiceRpc);
        }

        /// <summary>
        /// 获取商场的手机号码,暂时在订单详情
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public string getMallTelphone(long mallId)
        {
            string telphone = "";
            var mallInfo = Mall.Client.APIClient.GetInstance.GetMallInfo(new GetMallInfoRequest()
            {
                MallID = mallId
            });
            if (mallInfo.Code == 1 && mallInfo.Data != null)
            {
                telphone = mallInfo.Data.Telphone;
            }
            return telphone;
        }

        /// <summary>
        /// 获取ProjectId，展示在订单详情
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public long getProjectId(long mallId)
        {
            long projectId = 0;
            var projectIdResponse = Mall.Client.APIClient.GetInstance.GetProjectConfigID(new GetProjectConfigIDRequest()
            {
                MallID = mallId
            });
            if (projectIdResponse.Code == 1)
            {
                projectId = projectIdResponse.Data;
            }
            return projectId;
        }

        /// <summary>
        /// 查询团购列表，tuan.service提供出来的接口
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<List<long>> getTuanData(long mallId, long shopId)
        {
            List<long> tuanList = new List<long>();
            var tuanListResponse = await Mall.Client.APIClient.GetInstance.GetShopGrouponIDList(new Mall.Service.ContractModel.Shop.GetShopGrouponIDListRequest()
            {
                MallID = mallId,
                ShopID = shopId
            });
            if (tuanListResponse.Code == 1 && tuanListResponse.Data != null)
            {
                tuanList = tuanListResponse.Data;
            }
            return tuanList;
        }

        public MallInfoModel getMallEn(long mallId)
        {
            var mallRequest = new GetMallInfoRequest();
            mallRequest.MallID = mallId;
            try
            {
                var mallResult = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(mallRequest);
                if (mallResult.Code == 1 && mallResult.Data != null)
                {
                    return mallResult.Data;
                }
                else
                {
                    return null;
                }
            }catch
            {
                return null;
            }
        }
    }
}
