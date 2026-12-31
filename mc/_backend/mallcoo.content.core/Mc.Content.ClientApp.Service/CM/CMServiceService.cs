using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmitMapper;
using Mc.Content.ClientApp.Repository.CM;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.ClientApp.Service.Util;
using Mc.Content.Entity.CM;
using Mc.Content.Enum.CM;

namespace Mc.Content.ClientApp.Service.CM
{
    public class CMServiceService
    {
        private CMCustomerRepo cmCustomerRepo = new CMCustomerRepo();
        private CMManagerRepo cmManagerRepo = new CMManagerRepo();
        private CMServiceRepo cmServiceRepo = new CMServiceRepo();

        /// <summary>
        /// 获取服务记录详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMServiceDetialResponse> GetCMServiceDetial(CMServiceDetialRequest request)
        {
            var result = new CMServiceDetialResponse();
            var res = await cmServiceRepo.GetCMServiceDetial(request.ID);
            var cmServiceItemModel = ObjectMapperManager.DefaultInstance.GetMapper<CMService, CMServiceDetialModel>().Map(res);
            result.Data = cmServiceItemModel;

            return result;
        }

        /// <summary>
        /// 获取服务记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMServiceResponse> GetCMServiceList(CMServiceRequest request)
        {
            var result = new CMServiceResponse();
            var res = await cmServiceRepo.GetCMServiceList(request.UserID, request.MallID,request.isComplete,request.pageIndex,request.pageSize,request.isByManager);
            var cmServiceItemModel = ObjectMapperManager.DefaultInstance.GetMapper<List<CMService>, List<CMServiceModel>>().Map(res);
            result.Data = cmServiceItemModel;

            return result;
        }

        /// <summary>
        /// 新增服务记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AddCMServiceResponse> AddCMService(AddCMServiceRequest request)
        {
            var result = new AddCMServiceResponse();
            result.Data = new Response();
            var cmService = new CMService();
            var cmCustomer = await cmCustomerRepo.GetCMCustomer(request.UserID, request.MallID);
            if (cmCustomer!=null) {
                cmService.UserID = cmCustomer.UserID;
                cmService.UserRealName = cmCustomer.UserRealName;
                cmService.UserMobile = cmCustomer.UserMobile;
                cmService.MallCardNo = cmCustomer.MallCardNo;
            }
            cmService.ServiceType = request.ServiceType;
            cmService.ServiceStartTime = request.ServiceStartTime;
            cmService.ServiceEndTime = request.ServiceEndTime;
            cmService.Description = request.Description;
            //重新获取客户经理详情 防止客户、客户经理绑定关系中只存了ManagerID
            var cmManager = await cmManagerRepo.GetCMManager(cmCustomer.ManagerID.Value);
            if (cmManager!=null) {
                cmService.ManagerID = cmCustomer.ManagerID.Value;
                cmService.CmsUserID = cmManager.CmsUserID;
                cmService.CmsUserName = cmManager.CmsUserName;
                cmService.ManagerRealName = cmManager.RealName;
                cmService.ManagerNickName = cmManager.NickName;
            }
            cmService.OrderId = IdBuilder.CreateOrderId(cmCustomer.UserID);
            cmService.MallID = request.MallID;
            cmService.CreatorID = request.CreatorID;
            cmService.Creator = request.Creator;
            var ID = await cmServiceRepo.InsertCMServiceAsync(cmService);
            if (ID>0)
            {
                result.Code = 1;
                result.Data.ID = ID;
            }
            else
            {
                result.Code = 0;
                result.Message = "新增服务记录失败";
            }
            return result;

        }

        /// <summary>
        /// 修改服务记录
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ModifyCMService(AddCMServiceRequest request)
        {
            var result = new ResponseModel();
            var res = false;
            if (request.OnlyPhoto)//上传图片时时保存
            {
                var cmServicePhoto = new CMService()
                {
                    ID = request.ID,
                    PhotoList = request.PhotoList,
                };
                res = await cmServiceRepo.ModifyCMServicePhoto(cmServicePhoto);

            }else {//提交服务单
                var cmService = new CMService()
                {
                    ID = request.ID,
                    Description = request.Description,
                    PhotoList = request.PhotoList,
                    ServiceStatus = ServiceStatus.Completed,
                    ServiceEndTime = request.ServiceEndTime,
                    UpdatorID = request.UpdatorID,
                    Updator = request.Updator,
                    UpdateTime = DateTime.Now,

                };
                res = await cmServiceRepo.ModifyCMService(cmService);
            }
            
            if (res)
            {
                result.Code = 1;
            }
            else
            {
                result.Code = 0;
                result.Message = "修改服务记录失败";
            }
            return result;

        }
    }
}
