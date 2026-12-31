using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business
{
    public static class ProjectConfigBusiness
    {
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }
        /// <summary>
        /// 保存配置数据
        /// </summary>
        public static async Task<string> Save(ProjectConfig appSettingObj, bool isAdd, long? appId)
        {
            string msg = "";
            #region 必须项验证

            if (isAdd && await projectConfigRepo.ExistsAsync(t => t.ID == appSettingObj.ID))
            {
                msg = "参数错误,该表识Id已存在";
                return msg;
            }
            #endregion
            if (isAdd)
            {
                await projectConfigRepo.InsertAsync(appSettingObj);
            }
            else
            {
                ProjectConfig cfg = await projectConfigRepo.GetAsync(t => t.ID == appId);
                if (cfg == null)
                {
                    msg = "状态修改失败，数据不存在";
                    return msg;
                }
                //cfg.Category = appSettingObj.Category;
                cfg.IDList = appSettingObj.IDList;
                //cfg.Logo = appSettingObj.Logo;
                cfg.Name = appSettingObj.Name;
                //cfg.PinYin = appSettingObj.PinYin;
                await projectConfigRepo.UpdateOneAsync(t => t.ID == appId, cfg);
            }

            return msg;
        }
    }
}
