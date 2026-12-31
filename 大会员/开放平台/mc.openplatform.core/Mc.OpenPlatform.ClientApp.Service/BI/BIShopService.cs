using Mc.DataAccess.Model;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Dev.Model;
using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Entity.Basic;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.Service.BI
{
    /// <summary>
    /// BI数据-事件 访问量非常高
    /// </summary>
    public class BIShopService
    {
        /// <summary>
        /// 店铺数据导入
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopData"></param>
        /// <returns></returns>
        public async Task<APIResponse<ImportDataModel>> DataImport(long mallID,string appID,string shopData)
        {
            var result = new APIResponse<ImportDataModel>();
            var Data = new ImportDataModel();

            var response = await Mc.DataAccess.Client.ApiClient.GetInstance.ImportShopAsync(new WhaleRequest
            {
                MallId = mallID,
                Body = HttpUtility.UrlDecode(shopData, System.Text.Encoding.UTF8),
                AppId = appID,
            });

            if (response.Code != (int)ClientCode.Success)
            {
                result.Code = response.Code;
                result.Message = response.Message;
                result.Data = new ImportDataModel()
                {
                    TraceID= response.TraceID,
                };

                return result;
            }

            Data.TraceID = response.TraceID;
            result = ResponseBuilder.Create<ImportDataModel>(ClientCode.Success, Data);

            return result;
        }
    }

}
