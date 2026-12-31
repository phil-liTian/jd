using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Mall.Entity;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    public class ProjectAppService
    {
        private readonly ProjectAppRepo paRepo;

        public ProjectAppService(ProjectAppRepo paRepo)
        {
            this.paRepo = paRepo;
        }

        #region 根据mid获取ProjectApp
        /// <summary>
        /// 根据mid获取ProjectApp
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<GetProjectAppResponse> GetByMallID(long mallID)
        {
            GetProjectAppResponse result = new GetProjectAppResponse();
            result.Data = new ProjectAppModel();
            result.Data.MallIDList = new List<long>();
            if (mallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var item = await paRepo.GetAsync(x => x.MallIDs.Contains(mallID) && x.Status == Status.Normal);
            result.Data.MallIDList = item.MallIDs;
            //result.Data = ModelConverter.ConvertObject<ProjectConfig, ProjectConfigModel>(item);
            return result;
        }
        #endregion

        #region 根据id获取ProjectApp
        /// <summary>
        /// 根据id获取ProjectApp
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<GetProjectAppResponse> GetByID(long id)
        {
            GetProjectAppResponse result = new GetProjectAppResponse();
            result.Data = new ProjectAppModel();
            result.Data.MallIDList = new List<long>();
            if (id <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var item = await paRepo.GetAsync(x => x.ID == id && x.Status == Status.Normal);
            result.Data = ModelConverter.ConvertObject<ProjectApp,ProjectAppModel>(item);
            result.Data.MallIDList = item.MallIDs;
            return result;
        }
        #endregion
    }
}
