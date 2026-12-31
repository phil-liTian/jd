using Mc.Mall.SharedRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.SharedRepository
{
    public class ProjectConfigRepo : SPMallBaseRepository_Mongo<GeneralEntity.ProjectConfig, long>
    {
        /// <summary>
        /// 项目版仓储
        /// </summary>
        private AppSettingRepo appSettingRepo = new AppSettingRepo();

        public long GetProjectConfigID(long mallID)
        {
            if (Common.IsSPMall(mallID))
            {
                var entity = Get(t => t.IDList.Contains(mallID));
                return (entity != null ? entity.ID : 0);
            }
            else
            {
                return appSettingRepo.GetAppSettingID(mallID);
            }
        }

        public string GetPPGroupName(long groupID)
        {
            var entity = appSettingRepo.Get(t => t.ProjectType == (int)groupID);
            return entity != null ? entity.Name : null;
        }

        #region 项目版仓储
        private class AppSettingRepo : MallBaseRepository_Mongo<GeneralEntity.AppSetting, string>
        {
            public long GetAppSettingID(long mallID)
            {
                var entity = Get(t => t.Product_Ver == 2 && t.IDList.Contains(mallID));
                return (entity != null ? entity.ProjectType : 0);
            }
        }
        #endregion
    }
}
