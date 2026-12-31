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
    public class CMManagerService
    {
        private CMManagerRepo cmManagerRepo = new CMManagerRepo();
        private CMCustomerRepo cmCustomerRepo = new CMCustomerRepo();

        /// <summary>
        /// 获取客户经理信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMManagerResponse> GetCMManager(CMManagerRequest request)
        {
            var res = new CMManagerResponse();
            ///获取用户绑定的客户经理ID
            var result =await cmCustomerRepo.GetCMCustomer(request.ID, request.MallID);
            if (result != null)
            {
                //获取详情
                var cmManager = await cmManagerRepo.GetCMManager(result.ManagerID.Value);
                if (cmManager == null)
                {
                    return new CMManagerResponse { Code = 0, Message = "当前用户无关联的客户经理" };
                }
                var cmManagerModel = ObjectMapperManager.DefaultInstance.GetMapper<CMManager, CMManagerModel>().Map(cmManager);
                res.Data = cmManagerModel;
            }
            else {
                return new CMManagerResponse { Code = 0, Message = "该用户不存在" };
            }
            return res;
        }

        public async Task<bool> Land(long ID,int Land)
        {
            var result =await cmManagerRepo.ModifyLand(ID, Land);

            return result;
        }
    }
}
