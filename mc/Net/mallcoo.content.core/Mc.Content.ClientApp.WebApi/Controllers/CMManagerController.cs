using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Content.ClientApp.Repository.CM;
using Mc.Content.ClientApp.Service.CM;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Content.Entity;
using Mc.Mobile.API.Util.Filters;

namespace Mc.Content.ClientApp.WebApi.Controllers
{
    public class CMManagerController: BaseApiController
    {
        private static CMManagerService cmManagerService = new CMManagerService();
        private static CMMessageService cmMessageService = new CMMessageService();
        private static CMCustomerRepo cmCustomerRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CMCustomerRepo>();
            }
        }
        private static CMManagerRepo cmManagerRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CMManagerRepo>();
            }
        }


        /// <summary>
        /// 添加评论
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> AddMessage(AddCMMessageRequest request)
        {
            var result = new ResponseModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            ///获取用户绑定的客户经理ID
            var cmCustomer = await cmCustomerRepo.GetCMCustomer(UID, request.MallID);
            var count =await cmMessageService.GetCMMessageCount(UID, cmCustomer.ManagerID.Value,request.MallID);
            if (count>=3) {
                result.Code = 2;
                result.Message = "2小时内最多发3条，您留言太快了";
                return result;
            }

            request.UserID = UID;
            var res =await cmMessageService.AddMessage(request);
            result.Code = res.Code;
            result.Message = res.Message;
            return result;
        }

        /// <summary>
        /// 点赞
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> addLand(CMManagerRequest request)
        {
            var result = new ResponseModel();
            var flag = false;
            request.ID = UID;
            var res = await cmCustomerRepo.GetCMCustomer(request.ID, request.MallID);
            if (res != null)
            {
                //获取详情
                var cmManager = await cmManagerRepo.GetCMManager(res.ManagerID.Value);
                if (cmManager != null)
                {
                    flag=await cmManagerService.Land(cmManager.ID, cmManager.Land+1);
                }
 
            }
            if (flag)
            {
                result.Code = 1;
            }
            else {
                result.Code = 0;
            }

            return result;
        }

        /// <summary>
        /// 获取客户经理信息(C端)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<CMManagerResponse> GetCMManager(CMManagerRequest request)
        {

            var result = new CMManagerResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.ID = UID;
            result = await cmManagerService.GetCMManager(request);
            result.Data.CustomerUserID = UID;
            return result;
        }
    }
}
