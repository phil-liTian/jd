using Mc.ClientUser.Service.ContractModel;
using System.Security.Cryptography;
using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.MallCardHelper;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkyApm.Transport;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.DYC;
using Mc.Custom.Util;
using Mc.Custom.API.Service;
using Mc.Custom.ClientApp.API.HostCore.Util;
using System.Collections.Concurrent;

namespace Mc.Custom.ClientApp.API.Controllers
{
    public class PointController : BaseApiController
    {
        /// <summary>
        /// 扫码积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<PointResponseModel>> GetBonus(PointRequest request)
        {
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = UID, ISRealBonus = true };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code == 1)
            {
                if (string.IsNullOrWhiteSpace(mallCardRes.Data.CardNo))
                {
                    return new Service.ContractModel.ResponseModel<PointResponseModel> { Code = 0, Message = "会员卡号为空" };
                }
            }
            else if (mallCardRes.Code == 403)
            {
                return new Service.ContractModel.ResponseModel<PointResponseModel> { Code = 403, Message = "您未开通会员卡" };
            }
            //if (request.CustomType == "cdy")
            //{
            //    // 成都大悦城
            //    return await PointService.CdDycPosBonus(request, mallCardRes.Data);

            //}
            //else if (request.CustomType == "yy")
            //{
            //    return await PointService.YYPosBonus(request, mallCardRes.Data);
            //}
            //else if (request.CustomType == "sd")
            //{
            //    return await PointService.NumberUpConsumeBonus(request, mallCardRes.Data);
            //}
            //else if(request.CustomType == "dyc")
            //{
            //    return await PointService.DycCustmPosBonus(request, mallCardRes.Data);
            //}
            
            string fn = request.FN;
            var extention = new DycConsumeBonusExtention { 
                IsEncrypt = true,
                EncryptSecret = "dyc02012"
            };
            if (extention.IsEncrypt)
            {
                fn = System.Web.HttpUtility.UrlDecode(request.FN).Replace("%", "");
                fn = EncryptHelper.DES64Decrypt(fn,extention.EncryptSecret, PaddingMode.PKCS7);
                if (!fn.IsNullOrWhiteSpace()&& fn.Split('|').Length > 2)
                {
                    fn = fn.Split('|')[1];
                }
                else
                {
                    return new Service.ContractModel.ResponseModel<PointResponseModel> { Code = 0, Message = "解密失败" };
                }
            }
            // 错误编码  0成功，3002进入风控待审核 ，其它都是失败
            var ret0 = await Mc.Crm.Client.APIClient.GetInstance.Consume(new Crm.Client.ContractModel.ConsumeBonusRequest
            {
                orderNo = fn,
                cardNo = mallCardRes.Data.CardNo
            });

            if (ret0.Code == 1)
            {
                return new Service.ContractModel.ResponseModel<PointResponseModel> { Data = new PointResponseModel { Bonus = ret0.Data.Score, CurrentBonus = mallCardRes.Data.Bonus + ret0.Data.Score } };
            }

            return new Service.ContractModel.ResponseModel<PointResponseModel> { Code = 0, Message = ret0.Message };
        }


        /// <summary>
        /// 大悦城扫码积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> QRCode(PointRequest request)
        {
            //检查商场
            var mallRes = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
            {
                MallID = request.MallID
            });
            if (mallRes.Code != 1 && mallRes.Data != null)
            {
                return new Service.ContractModel.ResponseModel<string> { Code = 0, Message = "商场不存在或已冻结" };
            }

            // 直接跳转至定制积分页面
            var customQrCodes = await MallExtentionConfigService.GetMallExtentionConfigList(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest { MallID = request.MallID });
            if (customQrCodes.Code == 1)
            {
                var customQrCode = customQrCodes.Data.FirstOrDefault(x => x.ConfigKey == "CUSTOM_QRCODE");
                if (customQrCode != null && customQrCode.ConfigValue.Trim() == "1")
                {
                    var custom_domain = request.MallID + "/point/index?FN=" + request.FN;
                    var customQrCodeCt = customQrCodes.Data.FirstOrDefault(x => x.ConfigKey == "CUSTOM_QRCODE_CT");
                    if (customQrCodeCt != null)
                    {
                        custom_domain += "&ct=" + customQrCodeCt.ConfigValue.Trim();
                    }

                    //生成URL
                    return new Service.ContractModel.ResponseModel<string> { Data = custom_domain };
                }
            }

            return new Service.ContractModel.ResponseModel<string> { Code = 0, Message = "不支持该格式二维码积分" };

        }
    }
}
