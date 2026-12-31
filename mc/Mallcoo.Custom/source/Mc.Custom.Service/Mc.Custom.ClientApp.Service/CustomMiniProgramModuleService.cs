using Mc.Custom.ClientApp.Repository.MiniProgramModule;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.CustomMiniProgramModule;
using Mc.Custom.Entity.CustomMiniProgramModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class CustomMiniProgramModuleService<T>
    {
        private static CustomMiniProgramModuleSettingRepo<T> repo => MongoDB.Repository.RepositoryContainer.Resolve<CustomMiniProgramModuleSettingRepo<T>>();
        public static async Task<ResponseModel<T>> GetAsync(CustomMiniProgramModuleRequest request)
        {
            var entity = await repo.GetAsync(request.MallID, request.ItemID, request.Name, request.Page);
            if (entity != null)
            {
                return new ResponseModel<T>()
                {
                    Data = entity.ModuleData
                };
            }
            else
            {
                return new ResponseModel<T>()
                {
                    Code = 0
                };
            }
        }
    }
}
