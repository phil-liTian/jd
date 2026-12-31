using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.NY;
using System;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class NYController : BaseApiController
    {
        private NYService wsService => new NYService();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<NYSalesOfFlowNOResponse> NYSalesOfFlowNOMethod(Service.ContractModel.XTD.XTDQRCodePointRequest request)
        {
            string shopID64, useTime64, useTime, seralNum, shopCode;
            long shopID = 0;
            //新版解析
            string[] datas = request.z.Split('|');
            shopID64 = datas[2];
            useTime64 = datas[5];
            seralNum = datas[6];
            shopCode = datas[7];
            if (shopID64 == "0")
            {
                shopID = 0;
            }
            else
            {
                shopID = DesUtil.Str64ToLong10(shopID64);
            }
            useTime = DesUtil.Str64ToLong10(useTime64).ToString();
            if (!string.IsNullOrEmpty(useTime) && useTime.Length >= 8)
            {
                try
                {
                    string year = useTime.Substring(0, 4), month = useTime.Substring(4, 2), day = useTime.Substring(6, 2);
                    DateTime time = new DateTime(int.Parse(year), int.Parse(month), int.Parse(day));
                    useTime = time.ToString("yyyy-MM-dd");
                }
                catch (Exception)
                {

                }
            }
            request.UID = base.UID;
            NYSalesOfFlowNORequest flowNORequest = new NYSalesOfFlowNORequest()
            {
                FlowNO = seralNum,
                ShopsID = shopID.ToString(),
                SalesTime = useTime,
                UID = request.UID,
                MallID = request.MallID
            };
            var res = await wsService.WSConvertMemSignupMethod(flowNORequest);
            return res;
        }

    }
}
