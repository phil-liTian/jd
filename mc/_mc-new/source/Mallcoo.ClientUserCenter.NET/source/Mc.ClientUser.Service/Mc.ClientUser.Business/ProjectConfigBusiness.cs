
using Mc.ClientUser.Repository;
using Mc.Mall.Entity;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business
{
    /// <summary>
    /// 项目配置信息
    /// </summary>
    public class ProjectConfigBusiness
    {
        public static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        #region 根据mid获取ProjectType
        /// <summary>
        /// 根据mid获取ProjectType
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public async Task<int> ProjectType(long mid)
        { 
            ProjectConfig projectConfig = await projectConfigRepo.GetAsync(s => s.IDList.Contains(mid));
            int projectType = 0;
            if (projectConfig != null)
            {
                projectType = (int)projectConfig.ID;
            }
            return projectType;
        }
        #endregion
    }
}
