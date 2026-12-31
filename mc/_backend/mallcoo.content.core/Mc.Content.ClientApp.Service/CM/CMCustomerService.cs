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
    public class CMCustomerService
    {
        private  CMCustomerRepo cmCustomerRepo = new CMCustomerRepo();
        private CMManagerRepo cmManagerRepo = new CMManagerRepo();

        /// <summary>
        /// 获取用户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public  async Task<CMCustomerResponse> GetCMCustomerList(CMCustomerRequest request)
        {
            var result = new CMCustomerResponse();
            var manager = await cmManagerRepo.GetCMManager(request.ManagerUserID, request.MallID);
            if (manager!=null) {
                var res = await cmCustomerRepo.GetCMCustomerList(manager.RoleType,request.ManagerUserID, request.MallID, request.Mobile);
                var cmCustomer = ObjectMapperManager.DefaultInstance.GetMapper<List<CMCustomer>, List<CMCustomerModel>>().Map(res);
                result.Data = cmCustomer;
            }
            return result;
        }

        /// <summary>
        /// 查询客户详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMCustomerDetialResponse> GetCMCustomerDetial(CMCustomerDetialRequest request)
        {
            var result = new CMCustomerDetialResponse();
            var res = await cmCustomerRepo.GetCMCustomerDetial(request.ID, request.MallID);
            var cmManagerModel = ObjectMapperManager.DefaultInstance.GetMapper<CMCustomer, CMCustomerDetialModel>().Map(res);
            result.Data = cmManagerModel;

            return result;
        }

        /// <summary>
        /// 通过手机号获取用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMCustomerDetialResponse> GetCMCustomerByMobile(CMCustomerDetialRequest request)
        {
            var result = new CMCustomerDetialResponse();
            var res = await cmCustomerRepo.GetCMCustomerByMobile(request.Mobile, request.ManagerUserID, request.MallID);
            var cmManagerModel = ObjectMapperManager.DefaultInstance.GetMapper<CMCustomer, CMCustomerDetialModel>().Map(res);
            result.Data = cmManagerModel;

            return result;
        }
    }
}
