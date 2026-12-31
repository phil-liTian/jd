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
    /// app信息
    /// </summary>
    public class AppInfoService
    {
        private readonly AppInfoRepo aiRepo;
        /// <summary>
        /// 构造
        /// </summary>
        public AppInfoService(AppInfoRepo aiRepo)
        {
            this.aiRepo = aiRepo;
        }
        public async Task<GetAppInfoResponse> GetAppInfoList(long projectAppId, MobileOSType os = MobileOSType.Android)
        {
            GetAppInfoResponse result = new GetAppInfoResponse();
            if (projectAppId <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var list = await aiRepo.GetListAsync(x => x.ProjectAppID == projectAppId && x.Status==Status.Normal);
            if (list == null)
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = CodeEnum.Fail.GetDesc();
                return result;
            }
            List<AppInfoModel> aList = new List<AppInfoModel>();
            foreach(var item in list)
            {
                aList.Add(ModelConverter.ConvertObject<AppInfo, AppInfoModel>(item));
            }
            result.Data = aList;
            return result;
        }
    }
}
