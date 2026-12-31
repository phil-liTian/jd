using Mc.ClientUser.Util;
using Mc.Common.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using System.Web;
using APIModel = Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.API.HostCore.Controllers
{
    /// <summary>
    /// 图形验证码
    /// </summary>
    public class ServiceController : BaseApiController
    {

        private readonly IHttpClientFactory _httpClientFactory;
        public ServiceController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        /// <summary>
        /// 生成二维码
        /// </summary>
        /// <param name="code">带生成内容</param>
        /// <param name="w">生成图片的宽度</param>
        /// <param name="h">生成图片的高度</param>
        /// <param name="l">生成图片质量</param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<FileContentResult> CreateQrCode(APIModel.CreateQrCodeRequest request)
        {
            //获取会员卡信息
            MallCardGetRequest reqMC = new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = UID
            };
            MallCardGetResponse resMC = await Service.Client.APIClient.GetInstance.GetMallCardAsync(reqMC);
            if (resMC.Code != CodeEnum.Success.GetValue())
            {
                return null;
            }
            string cardNo = resMC.Data.CardNo;

            //var res = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.CreateQrCode(cardNo, request.w,request.h,request.l);

            string url = $"qrcode/createqrcode?code={HttpUtility.UrlEncode(cardNo)}&w={request.w}&h={request.h}&l={request.l}";
            var res = await _httpClientFactory.CreateClient("CommonService").GetAsync(url);
            var content = await res.Content.ReadAsByteArrayAsync();

            return new FileContentResult(content, MediaTypeHeaderValue.Parse("image/png"));

        }

        /// <summary>
        /// 生成彩色二维码
        /// </summary>
        /// <param name="code">带生成内容</param>
        /// <param name="w">生成图片的宽度</param>
        /// <param name="h">生成图片的高度</param>
        /// <param name="l">生成图片质量</param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<FileContentResult> CreateColorQrCode(APIModel.CreateColorQrCodeRequest request)
        {
            //获取会员卡信息
            MallCardGetRequest reqMC = new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = UID
            };
            MallCardGetResponse resMC = await Service.Client.APIClient.GetInstance.GetMallCardAsync(reqMC);
            if (resMC.Code != CodeEnum.Success.GetValue())
            {
                return null;
            }
            string cardNo = resMC.Data.CardNo;

            string url = $"qrcode/createqrcode?code={HttpUtility.UrlEncode(cardNo)}&w={request.w}&h={request.h}&l={request.l}&foreColor={HttpUtility.UrlEncode(request.foreColor)}&backColor={HttpUtility.UrlEncode(request.backColor)}";
            var res = await _httpClientFactory.CreateClient("CommonService").GetAsync(url);
            var content = await res.Content.ReadAsByteArrayAsync();

            return new FileContentResult(content, MediaTypeHeaderValue.Parse("image/png"));

        }

        #region 生成条形码

        /// <summary>
        /// 生成条形码
        /// </summary>
        /// <param name="str">带生成内容</param>
        /// <param name="w">生成图片的宽度</param>
        /// <param name="h">生成图片的高度</param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<FileContentResult> CreateBarCode(APIModel.CreateBarCodeRequest request)
        {
            //获取会员卡信息
            MallCardGetRequest reqMC = new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = UID
            };
            MallCardGetResponse resMC = await Service.Client.APIClient.GetInstance.GetMallCardAsync(reqMC);
            if (resMC.Code != CodeEnum.Success.GetValue())
            {
                return null;
            }
            string cardNo = resMC.Data.CardNo;

            string url = $"qrcode/CreateBarCode?code={HttpUtility.UrlEncode(cardNo)}&w={request.w}&h={request.h}";
            var res = await _httpClientFactory.CreateClient("CommonService").GetAsync(url);
            var content = await res.Content.ReadAsByteArrayAsync();

            return new FileContentResult(content, MediaTypeHeaderValue.Parse("image/png"));
        }

        #endregion
    }
}
