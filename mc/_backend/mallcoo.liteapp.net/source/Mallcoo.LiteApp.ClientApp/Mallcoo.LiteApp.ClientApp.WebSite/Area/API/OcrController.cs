using Mallcoo.LiteApp.ClientApp.WebSite.Models;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Area.API
{
    /// <summary>
    ///Ocr识别
    /// </summary>
    [Route("api/Ocr")]
    public class OcrController : ApiControllerBase
    {
        [HttpGet]
        [Route("BusinessLicense")]
        public async Task<ResponseModel<BusinessLicenseOcrModel>> BusinessLicenseOcr(long mallId, string appId, string imgUrl)
        {
            var request = new BusinessLicenseOcrRequest()
            {
                MallId = mallId,
                AppId = appId,
                ImgUrl = imgUrl
            };
            var result = new ResponseModel<BusinessLicenseOcrModel>();
            var response = await LiteApp.API.Client.LiteAppServiceClient.GetInstance.BusinessLicenseOcrAsync(request);
            result = new Models.ResponseModel<BusinessLicenseOcrModel>()
            {
                Code = (int)response.Code,
                Message = response.Message,
                Data = response.Data
            };
            return result;
        }

        [HttpGet]
        [Route("BankCard")]
        public async Task<ResponseModel<BankCardOcrModel>> BankCardOcr(long mallId, string appId, string imgUrl)
        {
            var request = new BankCardOcrRequest()
            {
                MallId = mallId,
                AppId = appId,
                ImgUrl = imgUrl
            };
            var result = new ResponseModel<BankCardOcrModel>();
            var response = await LiteApp.API.Client.LiteAppServiceClient.GetInstance.BankCardOcrAsync(request);
            result = new Models.ResponseModel<BankCardOcrModel>()
            {
                Code = (int)response.Code,
                Message = response.Message,
                Data = response.Data
            };
            return result;
        }

        [HttpGet]
        [Route("IdCard")]
        public async Task<ResponseModel<IdCardOcrModel>> IdCardOcr(long mallId, string appId, string imgUrl)
        {
            var request = new IdCardOcrRequest()
            {
                MallId = mallId,
                AppId = appId,
                ImgUrl = imgUrl
            };
            var result = new ResponseModel<IdCardOcrModel>();
            var response = await LiteApp.API.Client.LiteAppServiceClient.GetInstance.IdCardOcrAsync(request);
            result = new Models.ResponseModel<IdCardOcrModel>()
            {
                Code = (int)response.Code,
                Message = response.Message,
                Data = response.Data
            };
            return result;
        }
    }
}