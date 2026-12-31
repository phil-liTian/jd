using Mc.Consume.Service.ContractModel;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Consume.Param;
using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.Consume
{
    /// <summary>
    /// 消费
    /// </summary>
    public class ConsumeService
    {
        #region 初始化

        /// <summary>
        /// 应用--异步仓储
        /// </summary>
        private AppRepositoryAsync appRepAsync
        {
            get { return RepositoryContainer.Resolve<AppRepositoryAsync>(); }
        }
        #endregion



        /// <summary>
        /// 消费数据通知  单日3791
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> DataInform(CheckAPIAuthority basicInfo,DataInformParam param)
        {
            var result = new APIResponse();

            var app = await appRepAsync.GetByAppID(basicInfo.AppID);

            var response = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(new ConsumeRequest
            {
                MallID = basicInfo.MallID,
                ShopID = param.McShopID.Value,
                ShopCode = param.McShopID == 0 ? param.CrmShopID : string.Empty,
                TradeNO = param.TransID,
                Amount = param.Amount,
                TradeTime = param.TradeTime,
                DeviceID = param.PosID,
                TradeSerialNo = param.TradeSerialNo,
                Channel = 2,//Pos
                AppChannelID = basicInfo.AppID,
                AppChannelName = app == null ? string.Empty : app.Name,
                PayType = param.PayType.HasValue ? param.PayType.Value : 0
            });

            if (response.Code != (int)ClientCode.Success)
            {
                result.Code = response.Code;
                result.Message = response.Message; 

                return result;
            }

            result.Code = (int)ClientCode.Success;
            result.Message = "成功";

            return result;
        }

    }
}
