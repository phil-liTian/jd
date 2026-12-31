using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.Service.Client.Fakes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.UnitTest.Common.ApiClient
{
    /// <summary>
    /// 券接口
    /// </summary>
    public class CouponApiTestBiz
    {
        /// <summary>
        /// 初始化券客户端
        /// </summary>
        public static void InitCouponClient()
        {
            ShimAPIClient.InitRpcHttpClient = (rpcClient) =>
            {
                //无任何返回
            };

        }

        /// <summary>
        /// 获取实例
        /// </summary>
        public static void GetCouponInstance()
        {
            ShimAPIClient.GetInstanceGet = () =>
            {
                return new ShimAPIClient();
            };

        }

        /// <summary>
        /// 获取券规则列表
        /// </summary>
        public static void GetCVRByMallIDAndShopIDList()
        {
            GetCouponInstance();//获取实例

            ShimAPIClient.AllInstances.GetCVRByMallIDAndShopIDListCouponCardVoucherRuleSearchParam = async (apiClient, reqCard) =>
            await Task.Run(() =>
            {
                var response = new Response<List<CouponCardVoucherRuleModel>>();
                response.Code = CardVoucher.Enum.Code.Success;
                response.Message = "成功";

                return response;
            });
        }


    }
}
