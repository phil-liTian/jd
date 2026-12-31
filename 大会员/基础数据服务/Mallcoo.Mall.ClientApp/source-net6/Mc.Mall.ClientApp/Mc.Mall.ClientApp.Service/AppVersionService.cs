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
    /// <summary>
    /// 版本管理
    /// </summary>
    public class AppVersionService
    {
        private readonly AppVersionRepo avRepo;

        public AppVersionService(AppVersionRepo avRepo)
        {
            this.avRepo = avRepo;
        }


        #region 根据AppType（AppID）获取版本管理
        /// <summary>
        /// 根据AppType（AppID）获取版本管理
        /// </summary>
        /// <param name="appType"></param>
        /// <returns></returns>
        public async Task<GetAppVersionResponse> GetAppVersion(long projectAppId, DataSource ds = DataSource.Android)
        {
            GetAppVersionResponse result = new GetAppVersionResponse();
            if (projectAppId <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var item = await avRepo.GetAsync(x => x.ProjectAPPID == projectAppId && x.AppDataSource == ds && x.Status == Status.Normal);
            if (item == null)
            {
                result.Code = CodeEnum.DataIsNull.GetValue();
                result.Message = CodeEnum.DataIsNull.GetDesc();
                return result;
            }
            result.Data = ModelConverter.ConvertObject<AppVersion_SP, AppVersionModel>(item);
            return result;
        }
        #endregion
    }
}
