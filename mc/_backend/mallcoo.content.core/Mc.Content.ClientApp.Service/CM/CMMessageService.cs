using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmitMapper;
using Mc.Content.ClientApp.Repository.CM;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity.CM;

namespace Mc.Content.ClientApp.Service.CM
{
    public class CMMessageService
    {
        private CMMessageRepo cmMessageRepo = new CMMessageRepo();
        private CMCustomerRepo cmCustomerRepo = new CMCustomerRepo();
        private CMManagerRepo cmManagerRepo = new CMManagerRepo();

        /// <summary>
        /// 添加留言
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AddMessage(AddCMMessageRequest request)
        {
            var result = new ContractModel.ResponseModel();
            var cmMessage = new CMMessage(); 
            ///获取用户绑定的客户经理ID
            var cmCustomer = await cmCustomerRepo.GetCMCustomer(request.UserID, request.MallID);
            if (cmCustomer!=null) {
                cmMessage.UserID = request.UserID;
                cmMessage.UserRealName = cmCustomer.UserRealName;
                cmMessage.MallCardNo = cmCustomer.MallCardNo;
                cmMessage.UserMobile = cmCustomer.UserMobile;
                cmMessage.ManagerID = cmCustomer.ManagerID;
                cmMessage.Content = request.Content;
                cmMessage.MallID = cmCustomer.MallID;
                cmMessage.MallName = cmCustomer.MallName;
                cmMessage.CreateTime = DateTime.Now;

                //重新获取客户经理详情 防止客户、客户经理绑定关系中只存了ManagerID
                var cmManager = await cmManagerRepo.GetCMManager(cmCustomer.ManagerID.Value);
                if (cmManager!=null) {
                    cmMessage.CmsUserID = cmManager.CmsUserID;
                    cmMessage.CmsUserName = cmManager.CmsUserName;
                    cmMessage.ManagerRealName = cmManager.RealName;
                    cmMessage.ManagerNickName = cmManager.NickName;
                    cmMessage.ManagerMobile = cmManager.Mobile;

                }
            }
            var res =await cmMessageRepo.InsertCMMessageAsync(cmMessage);
            if (res)
            {
                result.Code = 1;
            }
            else {
                result.Code = 0;
                result.Message = "添加留言失败";
            }
           
            return result;
        }

        /// <summary>
        /// 查询2小时内留言条数
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="managerID"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<long> GetCMMessageCount(long userID, long managerID, long mallID)
        {
            return await cmMessageRepo.GetCMMessageCount(userID, managerID, mallID);

        }

        /// <summary>
        /// 获取留言列表
        /// </summary>
        /// <param name="managerID"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<CMMessageResponse> GetCMMessageList(CMMessageRequest request)
        {
            var result = new CMMessageResponse();
            var res= await cmMessageRepo.GetCMMessageList(request.UserID, request.MallID,request.pageIndex,request.pageSize);
            var cmMessage = ObjectMapperManager.DefaultInstance.GetMapper<List<CMMessage>, List<CMMessageModel>>().Map(res);
            result.Data = cmMessage;
            return result;
        }

        /// <summary>
        /// 获取未读留言列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMMessageResponse> GetNoReadList(CMMessageRequest request)
        {
            var result = new CMMessageResponse();
            var res = await cmMessageRepo.GetNoReadList(request.UserID, request.MallID);
            var cmMessage = ObjectMapperManager.DefaultInstance.GetMapper<List<CMMessage>, List<CMMessageModel>>().Map(res);
            result.Data = cmMessage;
            return result;
        }

        /// <summary>
        /// 更新为已读
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> UpdateIsRead(CMMessageRequest request)
        {
            var result = new ResponseModel();
            var res = await cmMessageRepo.UpdateIsRead(request.ID);
            if (res)
            {
                result.Code = 1;
            }
            else
            {
                result.Code = 0;
                result.Message = "新增服务事项失败";
            }

            return result;
        }
    }
}
