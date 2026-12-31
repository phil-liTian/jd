using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Content.ClientApp.Repository.CM;
using Mc.Content.ClientApp.Service.CM;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity.CM;
using Mc.Mall.Code;

namespace Mc.Content.ClientApp.WebApi.Controllers
{
    public class CMMPManagerController: BaseApiController
    {
        /// <summary>
        /// 客户经理
        /// </summary>
        private static CMManagerService cmManagerService = new CMManagerService();
        /// <summary>
        /// 客户
        /// </summary>
        private static CMCustomerService cmCustomerService = new CMCustomerService();
        /// <summary>
        /// 服务记录
        /// </summary>
        private static CMServiceService cmServiceService = new CMServiceService();
        /// <summary>
        /// 留言
        /// </summary>
        private static CMMessageService cmMessageService = new CMMessageService();
        /// <summary>
        /// 服务事项
        /// </summary>
        private static CMServiceItemService cmServiceItemService = new CMServiceItemService();


        #region 客户经理 CMManager
        /// <summary>
        /// 获取客户经理信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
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
        #endregion

        #region 客户 CMCustomer
        /// <summary>
        /// 获取客户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CMCustomerResponse> GetCMCustomerList(CMCustomerRequest request)
        {

            var result = new CMCustomerResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await cmCustomerService.GetCMCustomerList(request);

            return result;
        }

        /// <summary>
        /// 获取客户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CMCustomerDetialResponse> GetCMCustomerByMobile(CMCustomerDetialRequest request)
        {

            var result = new CMCustomerDetialResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await cmCustomerService.GetCMCustomerByMobile(request);

            return result;
        }

        /// <summary>
        /// 获取客户详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CMCustomerDetialResponse> GetCMCustomerDetial(CMCustomerDetialRequest request)
        {

            var result = new CMCustomerDetialResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await cmCustomerService.GetCMCustomerDetial(request);

            return result;
        }
        #endregion

        #region 留言 CMMessage
        /// <summary>
        /// 获取留言列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CMMessageResponse> GetCMMessageList(CMMessageRequest request)
        {

            var result = new CMMessageResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await cmMessageService.GetCMMessageList(request);

            return result;
        }

        /// <summary>
        /// 是否有未读留言
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CMMessageResponse> GetNoReadList(CMMessageRequest request)
        {
            var result = new CMMessageResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await cmMessageService.GetNoReadList(request);

            return result;
        }

        /// <summary>
        /// 留言更新为已读
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UpdateIsRead(CMMessageRequest request)
        {

            var result = new ResponseModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await cmMessageService.UpdateIsRead(request);

            return result;
        }
        #endregion

        #region 服务记录 CMService

        /// <summary>
        /// 获取服务记录详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CMServiceDetialResponse> GetCMServiceDetial(CMServiceDetialRequest request)
        {

            var result = new CMServiceDetialResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await cmServiceService.GetCMServiceDetial(request);

            return result;
        }

        /// <summary>
        /// 获取服务记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CMServiceResponse> GetCMServiceList(CMServiceRequest request)
        {

            var result = new CMServiceResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await cmServiceService.GetCMServiceList(request);

            return result;
        }

        /// <summary>
        /// 新增服务记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<AddCMServiceResponse> AddCMService(AddCMServiceRequest request)
        {
            var result = new AddCMServiceResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await cmServiceService.AddCMService(request);


            return result;
        }

        /// <summary>
        /// 修改服务记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ModifyCMService(AddCMServiceRequest request)
        {
            var result = new ResponseModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await cmServiceService.ModifyCMService(request);


            return result;
        }
        #endregion

        #region 服务事项 CMServiceItem

        [HttpPost]
        public async Task<CMServiceItemDetialResponse> GetCMServiceItemDetial(CMServiceItemDetialRequest request)
        {

            var result = new CMServiceItemDetialResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await cmServiceItemService.GetCMServiceItemDetial(request);

            return result;
        }

        /// <summary>
        /// 获取服务事项列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CMServiceItemResponse> GetCMServiceItemList(CMServiceItemRequest request)
        {

            var result = new CMServiceItemResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await cmServiceItemService.GetCMServiceItemList(request);

            return result;
        }

        /// <summary>
        /// 服务事项中客户消费信息列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<List<ItemConsume>> GetItemConsumeList(ItemConsumeRequest request)
        {
            var result = await cmServiceItemService.GetItemConsumeList(request);
            return result;
        }

        /// <summary>
        /// 新增服务事项
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AddCMServiceItem(AddCMServiceItemRequest request)
        {
            var result = new ResponseModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await cmServiceItemService.AddCMServiceItem(request);


            return result;
        }

        /// <summary>
        /// 编辑/修改服务事项
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ModifyCMServiceItem(AddCMServiceItemRequest request)
        {
            var result = new ResponseModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await cmServiceItemService.ModifyCMServiceItem(request);


            return result;
        }

        /// <summary>
        /// 删除服务事项
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> DeleteCMServiceItem(DeleteCMServiceItemRequest request)
        {
            var result = new ResponseModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var cmServiceItem = new CMServiceItem();
            result = await cmServiceItemService.DeleteCMServiceItem(request);


            return result;
        }
        #endregion


    }
}
