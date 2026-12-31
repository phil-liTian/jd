using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Content.Entity;
using Mc.Content.Service.Code;
using Mc.Content.Service.ContractModel.Module.Model;
using Mc.Content.Service.ContractModel.Module.Params;
using Mc.Content.Service.Repository;

namespace Mc.Content.Service.Module
{
    /// <summary>
    /// 服务模块业务层
    /// </summary>
    public class ServiceModuleService
    {
        #region 初始化
        private ServiceModuleRepo serviceModuleRepo => RepositoryContainer.Resolve<ServiceModuleRepo>();
        #endregion

        /// <summary>
        /// 获取服务模块列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetModuleListResponse> GetModuleList(GetModuleListRequest request)
        {
            GetModuleListResponse result = new GetModuleListResponse();
            if (request.MallID <= 0 || request.PageIndex < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var list = await serviceModuleRepo.GetModuleListPaged(request);

            result.Data = new List<ServiceModuleModel>();
            if (list != null && list.Any())
            {
                foreach (var item in list)
                {
                    result.Data.Add(new ServiceModuleModel
                    {
                        ID = item.ID,
                        Title = item.Title,
                        Status = (int)item.Status,
                        Icon = item.TitleImage
                    });
                }
            }

            return result;
        }
    }
}