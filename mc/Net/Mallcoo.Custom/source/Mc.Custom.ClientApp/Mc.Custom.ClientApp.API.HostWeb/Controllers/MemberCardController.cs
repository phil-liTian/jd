using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.MemberCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class MemberCardController : BaseApiController
    {
        /// <summary>
        /// 验证开卡二维码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> QROpenByCardCheck(QROpenByCardCheckRequest request)
        {
            var card = await MemberCardService.GetCardNoQROpenByCard(request.MallID, request.q);
            if (card == null || string.IsNullOrEmpty(card.CardNo))
            {
                return new ResponseModel() { Code = 0, Message = "无效的二维码" };
            }
            else
            {
                if (card.IsUse == true)
                {
                    return new ResponseModel() { Code = 2, Message = "此会员卡已被使用" };
                }
                return new ResponseModel() { Code = 1 };
            }
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> CheckMallCard(CheckMallCardRequest request)
        {
            request.UID = UID;
            return await MemberCardService.CheckMallCard(request);
        }


#if DEBUG
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<Mc.ClientUser.Service.ContractModel.MallCardCModel>> GetMallCard(CheckMallCardRequest request)
        {
            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            return new Service.ContractModel.ResponseModel<Mc.ClientUser.Service.ContractModel.MallCardCModel>() { Code = res.Code, Data = res.Data, Message = res.Message };
        }
#endif

        /// <summary>
        /// 验证开卡二维码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> QROpenSendGiftRecordByQRCheck(QROpenByCardCheckRequest request)
        {
            var record = await MemberCardService.GetSendGiftRecordByQR(request.MallID, request.q);
            if (record == null || record.ConfigID == 0)
            {
                return new ResponseModel() { Code = 0, Message = "无效的二维码" };
            }
            else
            {
                if (record.IsUse == true)
                {
                    return new ResponseModel() { Code = 2, Message = "此二维码已被使用" };
                }
                return new ResponseModel() { Code = 1 };
            }
        }

        /// <summary>
        /// 验证开卡二维码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> QROpenSendGiftConfigByQRCheck(QROpenByCardCheckRequest request)
        {
            var config = await MemberCardService.GetSendGiftConfigByQR(request.MallID, request.q);
            if (config == null || config.ID == 0)
            {
                return new ResponseModel() { Code = 0, Message = "无效的二维码" };
            }
            return new ResponseModel() { Code = 1 };
        }

        /// <summary>
        /// 验证开卡二维码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> QROpenSendGiftCheck(QROpenSendGiftCheckRequest request)
        {
            switch (request.t)
            {
                case 1:
                    var config = await MemberCardService.GetSendGiftConfigByQR(request.mid, request.q);
                    if (config == null || config.ID == 0)
                    {
                        return new ResponseModel() { Code = 0, Message = "无效的二维码" };
                    }
                    return new ResponseModel() { Code = 1 };
                case 0:
                    var record = await MemberCardService.GetSendGiftRecordByQR(request.mid, request.q);
                    if (record == null || record.ConfigID == 0)
                    {
                        return new ResponseModel() { Code = 0, Message = "无效的二维码" };
                    }
                    else
                    {
                        if (record.IsUse == true)
                        {
                            return new ResponseModel() { Code = 2, Message = "此二维码已被使用" };
                        }
                        return new ResponseModel() { Code = 1 };
                    }
            }
            return new ResponseModel() { Code = 0 };
        }
    }
}
