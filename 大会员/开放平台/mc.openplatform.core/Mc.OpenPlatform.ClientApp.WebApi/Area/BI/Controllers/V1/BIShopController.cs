using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Param;
using Mc.OpenPlatform.ClientApp.Service.BI;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;


namespace Mc.OpenPlatform.ClientApp.WebApi.Area.BI.Controllers.V1
{
    /// <summary>
    /// BI数据-商家
    /// </summary>
    [Route("BI/Shop/v1")]
    public class BIShopController: BaseController
    {
        #region 初始化

        /// <summary>
        /// BI数据服务
        /// </summary>
        private static BIShopService biShopService = new BIShopService();

        #endregion

        /// <summary>
        /// 商家数据导入 单日3000
        /// </summary>
        [HttpPost]
        [Route("Data/Import")]
        public async Task<APIResponse<ImportDataModel>> DataImport([FromBody]ShopDataImportParam param)
        {
            var result = new APIResponse<ImportDataModel>();

            if (param == null || string.IsNullOrEmpty(param.ShopData))
            {
                result.Code =(int)ClientCode.ParamsError;
                result.Message = "参数异常，请正确传入参数ShopData";
                return result;   
            }
            if (Encoding.Default.GetByteCount(param.ShopData) >100*1000)
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常，EventData超出最大100k字节限制";
                return result;
            }

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<ImportDataModel>(ClientCode.BasicInfoIsNull);

            result = await biShopService.DataImport(basicInfo.MallID, basicInfo.AppID, param.ShopData);

            return result;
        }


    }


}
