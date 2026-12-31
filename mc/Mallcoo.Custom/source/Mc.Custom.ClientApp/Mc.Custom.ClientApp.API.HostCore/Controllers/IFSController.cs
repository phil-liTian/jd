using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.IFS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class IFSController : BaseApiController
    {
        private IFSService ifsService => new IFSService();


        #region IFS 进度条
        [HttpPost]
        [CheckUserToken]
        public async Task<GetMallCardUpConditionResponse> GetMallCardUpCondition(GetMallCardUpConditionRequest request)
        {
            request.UID = UID;
            var res = await ifsService.GetMallCardUpCondition(request);
            return res;
        }
        #endregion

        #region IFS 进度条
        [HttpPost]
        [CheckUserToken]
        public async Task<GetMallCardUpConditionResponse> GetMemberGradeConsumption(GetMallCardUpConditionRequest request)
        {
            request.UID = UID;
            var res = await ifsService.GetMemberGradeConsumption(request);
            return res;
        }
        #endregion

        #region IFS 更新会员卡信息
        [HttpPost]
        //[CheckUserToken]
        public async Task<UpdateMemberResponse> UpdateMember(UpdateMemberRequest request)
        {
            //request.UID = UID;
            var res = await ifsService.UpdateMember(request);
            return res;
        }
        #endregion

        #region IFS 获取会员卡信息
        [HttpPost]
        //[CheckUserToken]
        public async Task<GetMemberResponse> GetMemberByVipCode(GetMallCardUpConditionRequest request)
        {
            //request.UID = UID;
            var res = await ifsService.GetMemberByVipCode(request);
            return res;
        }
        #endregion



        #region IFS 微信登录
        [HttpPost]

        public async Task<ResponseModel> wxLogin(GetMallCardUpConditionRequest request)
        {
            var res = await ifsService.wxLogin(request);
            return res;
        }
        #endregion


    }
}
