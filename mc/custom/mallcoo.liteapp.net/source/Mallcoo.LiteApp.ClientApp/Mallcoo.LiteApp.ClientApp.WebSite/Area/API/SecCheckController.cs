using Mallcoo.LiteApp.ClientApp.WebSite.Models;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Area.API
{
    /// <summary>
    ///内容安全验证
    /// </summary>
    [Route("api/SecCheck")]
    public class SecCheckController : ApiControllerBase
    {
        /// <summary>
        /// 图片验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ImgSecCheck")]
        public async Task<SecCheckModelResponse> ImgSecCheck(SecCheckImgRequest request)
        {
            var result = new SecCheckModelResponse()
            {
                Code = 1
            };

            try
            {
                var param = new ImgSecCheckRequest()
                {
                     MallId = request.MallID,
                     AppId = request.AppId,
                     ImageUrl = request.ImageUrl
                };
                var response = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.ImgSecCheckAsync(param);
                result.Message = response.Message;
                if (response.Code != Mallcoo.LiteApp.Code.ApiReponseCode.Success)
                {
                    result.Code = (int)response.Code;
                    return result;
                }
                return result;
            }
            catch(Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
                return result;
            }
        }

        /// <summary>
        /// 图片验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("MsgSecCheck")]
        public async Task<SecCheckModelResponse> MsgSecCheck(SecCheckMsgRequest request)
        {
            var result = new SecCheckModelResponse()
            {
                Code = 1
            };

            try
            {
                var param = new MsgSecCheckRequest()
                {
                    MallId = request.MallID,
                    AppId = request.AppId,
                    MsgContent = request.MsgContent
                };
                var response = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.MsgSecCheckAsync(param);
                result.Message = response.Message;
                if (response.Code != Mallcoo.LiteApp.Code.ApiReponseCode.Success)
                {
                    result.Code = (int)response.Code;
                    return result;
                }
                return result;
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
                return result;
            }
        }

    }
}