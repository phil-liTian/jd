using Mallcoo.LiteApp.API.Service;
using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.API.HostCore.Area.Controllers
{
    [Route("Ocr")]
    public class OcrController : ApiControllerBase
    {
        private OcrService ocrService;
        
        public OcrController()
        {
            ocrService = new OcrService();
        }

        [HttpPost]
        [Route("BusinessLicense")]

        public async Task<APIResponse<BusinessLicenseOcrModel>> BusinessLicenseOcr(BusinessLicenseOcrRequest request)
        {
            var response = new APIResponse<BusinessLicenseOcrModel>();
            try
            {
                var businessLicenseData = await ocrService.BusinessLicenseOcr(request.MallId, request.AppId, request.ImgUrl);
                response.Data = businessLicenseData;
                return response;
            }
            catch (McException ex)
            {
                response.Code = ex.Code;
                response.Message = ex.Message;
                return response;
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Error;
                response.Message = ex.Message;
                return response;
            }
        }

        [HttpPost]
        [Route("BankCard")]

        public async Task<APIResponse<BankCardOcrModel>> BankCardOcr(BankCardOcrRequest request)
        {
            var response = new APIResponse<BankCardOcrModel>();
            try
            {
                var bankCardData = await ocrService.BankCardOcr(request.MallId, request.AppId, request.ImgUrl);
                response.Data = bankCardData;
                return response;
            }
            catch (McException ex)
            {
                response.Code = ex.Code;
                response.Message = ex.Message;
                return response;
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Error;
                response.Message = ex.Message;
                return response;
            }
        }

        [HttpPost]
        [Route("IdCard")]

        public async Task<APIResponse<IdCardOcrModel>> IdCardOcr(IdCardOcrRequest request)
        {
            var response = new APIResponse<IdCardOcrModel>();
            try
            {
                var idCardData = await ocrService.IdCardOcr(request.MallId, request.AppId, request.ImgUrl);
                response.Data = idCardData;
                return response;
            }
            catch (McException ex)
            {
                response.Code = ex.Code;
                response.Message = ex.Message;
                return response;
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Error;
                response.Message = ex.Message;
                return response;
            }
        }

    }
}
