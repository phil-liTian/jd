using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.LH;
using Mc.MVip.Contract.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class LHController : BaseApiController
    {

        private CommonService commonService => new CommonService();

        [HttpPost]
        [CheckUserToken]
        public async Task<PersonalCenterModel> PersonalCenterInfo(UserGetRequest request)
        {
            request.UID = UID;
            var userinfo = await commonService.GetUserinfo(request);
            var mallCardReq = new GetMallCardRequest() { MallID = request.MallID, UID = request.UID };
            var cardinfo = await commonService.GetMallCard(mallCardReq);

            var result = new PersonalCModel()
            {
                CardNo = cardinfo.Data.CardNo,
                Mobile = cardinfo.Data.Mobile,
                QrCode = cardinfo.Data.QrCode,
                NickName = userinfo.Data.NickName,
                UserPhoto = userinfo.Data.Avatar,
                UID = cardinfo.Data.UID,
                CardTitle = cardinfo.Data.CardTitle,
                CardPhoto = cardinfo.Data.CardPhoto,
                Bonus = cardinfo.Data.Bonus
            };

            var res = new PersonalCenterModel();
            if (userinfo.Code != 1)
            {
                res.Code = 0;
                res.Message = userinfo.Message;
                return res;
            }
            if (cardinfo.Code != 1)
            {
                res.Code = 0;
                res.Message = cardinfo.Message;
                return res;
            }
            res.Data = result;
            return res;

        }


        private LHService lhService => new LHService();

        #region 龙湖卡等级升级信息(定制)
        [HttpPost]
        //[CheckUserToken]
        public async Task<LHCardLevelModelResponse> GetLHMembAccomplishment(LHCardLevelRequest request)
        {
            //request.UID = UID;
            var res = await lhService.GetLHMembAccomplishment(request);
            return res;
        }
        #endregion

        #region 龙湖会员信息车牌号
        [HttpPost]
        [CheckUserToken]
        public async Task<LHMemberByCardNoModelResponse> GetLHMemberByCardNo(LHMemberByCardNoRequest request)
        {
            request.UID = UID;
            var res = await lhService.GetLHMemberByCardNo(request);
            return res;
        }
        #endregion


        #region 龙湖 绑定车牌号
        [HttpPost]
        [CheckUserToken]
        public async Task<LHModifyMemberPlateNumberModelResponse> GetLHModifyMemberPlateNumber(LHMemberByCardNoRequest request)
        {
            request.UID = UID;
            var res = await lhService.GetLHModifyMemberPlateNumber(request);
            return res;
        }
        #endregion

        #region 龙湖 检查用户
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<bool>> CheckMember(CustomCheckMemberRequest request)
        {
            var res = await lhService.CheckMember(request);
            return res;
        }
        #endregion

        #region 龙湖 电银跳转
        [HttpPost]
        [CheckUserToken]
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetChinaEBIUrlData(GetChinaEBIUrlDataRequest request)
        {
            request.UID = UID;
            return await lhService.GetChinaEBIUrlData(request);
        }
        #endregion
    }

}

