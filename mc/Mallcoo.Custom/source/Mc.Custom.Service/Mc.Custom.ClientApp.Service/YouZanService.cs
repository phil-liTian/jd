using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class CommonService
    {
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> SendVCode(CheckCodeRequest request)
        {
            if (request == null)
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };

            var sendSMSCodeReq = new SendSMSCodeRequest() { MallID = request.MallID, Mobile = request.Mobile, SMSType = request.SMSType };
            var sendSMSCodeRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.SendSMSCodeAsync(sendSMSCodeReq);
            if (sendSMSCodeRes.Code != (int)CodeEnum.Success)
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel { Code = (int)CodeEnum.Error, Message = sendSMSCodeRes.Message };

            return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel() { Code = 1 };
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> VerifyVCode(CheckCodeRequest request)
        {
            if (request == null)
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };

            var verSMSCodeReq = new VerSMSCodeRequest() { MallID = request.MallID, Mobile = request.Mobile, SMSType = request.SMSType, VCode = request.Code };
            var verSMSCodeRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.VerSMSCodeAsync(verSMSCodeReq);
            if (verSMSCodeRes.Code != (int)CodeEnum.Success)
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel { Code = (int)CodeEnum.Error, Message = verSMSCodeRes.Message };

            return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel() { Code = 1 };
        }

        public async Task<MallCardGetResponse> GetMallCard(GetMallCardRequest request)
        {
            var res = new MallCardGetResponse();
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            return mallCardRes;
        }
    }
}
