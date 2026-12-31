using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    public class ProjectConfigService
    {
        private readonly ProjectConfigRepo pcRepo;

        public ProjectConfigService(ProjectConfigRepo pcRepo)
        {
            this.pcRepo = pcRepo;
        }

        #region 根据Mid获取ProjectConfig
        /// <summary>
        /// 根据Mid获取ProjectConfig
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<GetProjectConfigResponse> GetByMallID(long mallID)
        {
            GetProjectConfigResponse result = new GetProjectConfigResponse();
            result.Data = new ProjectConfigModel();
            result.Data.MallIDList = new List<long>();
            if (mallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var item = await pcRepo.GetAsync(x => x.IDList.Contains(mallID) && x.Status == Status.Normal);
            if (item == null) {
                result.Code = CodeEnum.MallConfigNotCompalte.GetValue();
                result.Message = CodeEnum.MallConfigNotCompalte.GetDesc();
                return result;
            }
            result.Data.ProjectConfigID = item.ID;
            result.Data.MallIDList = item.IDList;
            //result.Data = ModelConverter.ConvertObject<ProjectConfig, ProjectConfigModel>(item);
            return result;
        }
        #endregion
    }
}
