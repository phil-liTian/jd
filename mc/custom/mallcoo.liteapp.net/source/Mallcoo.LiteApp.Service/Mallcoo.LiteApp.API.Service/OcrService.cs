using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mallcoo.LiteApp.Service.Repository;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.API.Service
{
    [DependencyIoc(typeof(OcrService))]
    public class OcrService : BaseService
    {
        private SourceCodeUtil sourceUtil = new SourceCodeUtil(new LiteLogService());
        private WxMiniAppAccessTokenRepository accessTokenRepo = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppAccessTokenRepository>();
        private const string ocrService = "wx79ac3de8be320b71";
        private const string ocrApi = "OcrAllInOne";

        public async Task<BankCardOcrModel> BankCardOcr(long mallId, string appId, string imgUrl)
        {
            var responseData = await OcrServiceMarketRequest(mallId, appId, imgUrl, 2, ApiReponseCode.OcrBankCardFailt, GenerateData);
            var bankCard = new BankCardOcrModel();
            if (responseData != null && responseData.bankcard_res != null)
            {
                bankCard.Number = responseData.bankcard_res.number?.text;
                bankCard.ImageWidth = responseData.bankcard_res.image_width;
                bankCard.ImageHeight = responseData.bankcard_res.image_height;
            }
            return bankCard;
        }

        public async Task<BusinessLicenseOcrModel> BusinessLicenseOcr(long mallId, string appId, string imgUrl)
        {
            var responseData = await OcrServiceMarketRequest(mallId, appId, imgUrl, 7, ApiReponseCode.OcrBusinessLicenseFailt, GenerateData);
            var businessLicense = new BusinessLicenseOcrModel();
            if (responseData != null && responseData.biz_license_res != null)
            {
                businessLicense.RegNum = responseData.biz_license_res.reg_num?.text;
                businessLicense.Serial = responseData.biz_license_res.serial?.text;
                businessLicense.LegalRepresentative = responseData.biz_license_res.legal_representative?.text;
                businessLicense.EnterpriseName = responseData.biz_license_res.enterprise_name?.text;
                businessLicense.TypeOfOrganization = responseData.biz_license_res.type_of_organization?.text;
                businessLicense.Address = responseData.biz_license_res.address?.text;
                businessLicense.TypeOfEnterprise = responseData.biz_license_res.type_of_enterprise?.text;
                businessLicense.BusinessScope = responseData.biz_license_res.business_scope?.text;
                businessLicense.RegisteredCapital = responseData.biz_license_res.registered_capital?.text;
                businessLicense.PaidInCapital = responseData.biz_license_res.paid_in_capital?.text;
                businessLicense.ValidPeriod = responseData.biz_license_res.valid_period?.text;
                businessLicense.RegisteredDate = responseData.biz_license_res.registered_date?.text;
            }
            return businessLicense;
        }

        public async Task<IdCardOcrModel> IdCardOcr(long mallId, string appId, string imgUrl)
        {
            var responseData = await OcrServiceMarketRequest(mallId, appId, imgUrl, 1, ApiReponseCode.OcrIdCardFailt, GenerateData);
            var idCard = new IdCardOcrModel();
            if (responseData != null && responseData.idcard_res != null)
            {
                idCard.Type = responseData.idcard_res.type;
                idCard.TypeDesc = responseData.idcard_res.type == 0 ? "正面" : "反面";
                idCard.Name = responseData.idcard_res.name?.text?.Replace(" ", "");
                idCard.Id = responseData.idcard_res.id?.text;
                idCard.Address = responseData.idcard_res.address?.text;
                idCard.Gender = responseData.idcard_res.gender?.text;
                idCard.Nationality = responseData.idcard_res.nationality?.text;
                idCard.ValidDate = responseData.idcard_res.valid_date?.text;
            }
            return idCard;
        }

        private async Task<OcrResponseData> OcrServiceMarketRequest(long mallId, string appId, string imgUrl, int ocrType, ApiReponseCode failcode, Func<string, int, int, DataContent> generateData)
        {
            CheckParamMallId(mallId);
            CheckParamAppId(appId);
            CheckParamImgUrl(imgUrl);
            var request = new WxaServiceMarketRequest()
            {
                access_token = await GetAndCheckTokenAsync(appId),
                service = ocrService,
                api = ocrApi,
                data = generateData(imgUrl, 3, ocrType),
                client_msg_id = Guid.NewGuid().ToString()
            };
            var response = await sourceUtil.WxaServiceMarket(request, appId: appId);
            CheckResponse(response, failcode);
            if (string.IsNullOrEmpty(response.data)) return null;
            var resultData = Newtonsoft.Json.JsonConvert.DeserializeObject<OcrResponseData>(response.data);
            return resultData;
        }

        public DataContent GenerateData(string imageUrl, int dataType, int ocrType)
        {
            var data = new DataContent()
            {
                img_url = imageUrl,
                data_type = dataType,
                ocr_type = ocrType
            };
            return data;
        }

        private void CheckResponse(WxaOcrResponse response, ApiReponseCode responseCode)
        {
            if (response.errcode != 0)
            {
                throw new McException(responseCode, responseCode.GetDesc() + ":" + response.errmsg + "(" + response.errcode + ")");
            }
        }

        /// <summary>
        /// MallId验证
        /// </summary>
        /// <param name="mallId"></param>
        private void CheckParamMallId(long mallId)
        {
            if (mallId <= 0)
            {
                throw new McException(Code.ApiReponseCode.ParameterError, "参数mallId必须大于0");
            }
        }

        /// <summary>
        /// AppId验证
        /// </summary>
        /// <param name="appId"></param>
        private void CheckParamAppId(string appId)
        {
            if (string.IsNullOrEmpty(appId))
            {
                throw new McException(Code.ApiReponseCode.ParameterError, "参数AppId不能为空");
            }
        }

        /// <summary>
        /// 图片地址验证
        /// </summary>
        /// <param name="imgUrl"></param>
        private void CheckParamImgUrl(string imgUrl)
        {
            if (string.IsNullOrEmpty(imgUrl))
            {
                throw new McException(Code.ApiReponseCode.ParameterError, "参数ImgUrl不能为空");
            }
        }

        /// <summary>
        /// 获取并验证公众号access token
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <returns></returns>
        private async Task<string> GetAndCheckTokenAsync(string appId)
        {
            var miniToken = await accessTokenRepo.GetByAppId(appId);
            //miniToken = ConfigurationManager.AppSettings["AccessToken"];
            if (miniToken == null || string.IsNullOrEmpty(miniToken.AccessToken))
            {
                throw new McException(Code.ApiReponseCode.ParameterError, "生成的accesstoken为空");
            }
            return miniToken.AccessToken;
        }
    }
}
