using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business
{
    public static class AppInfoBusiness
    {
        private static AppInfoRepo appInfoRepo = new AppInfoRepo();
        /// <summary>
        /// 保存配置数据
        /// </summary>
        public static async Task<string> Save(AppInfo appInfoObj, bool isAdd, int? appId)
        {
            string msg = "";
            #region 必须项验证
            if (isAdd)
            {

                if (await appInfoRepo.ExistsAsync(t => t.AppID == appInfoObj.AppID))
                {
                    msg = "参数错误,该表识Id已存在";
                    return msg;
                }
                if (await appInfoRepo.ExistsAsync(t => t.OSType == appInfoObj.OSType && t.AppSettingID==appInfoObj.AppSettingID) )
                {
                    msg = "参数错误,AppSetting关联配置Id已存在";
                    return msg;
                }
            }
            #endregion
            if (isAdd)
            {
                 await appInfoRepo.InsertAsync(appInfoObj);
                msg = appInfoObj.ID.ToString();
            }
            else
            {
                
                AppInfo cfg = new AppInfo ();
                if(appId.HasValue)
                {
                    cfg=await appInfoRepo.GetAsync(t=>t.AppID==appId);
                }
                if (cfg == null)
                {
                    msg = "状态修改失败，数据不存在";
                    return msg;
                }
                cfg.AppSettingID = appInfoObj.AppSettingID;
                cfg.AppUrl = appInfoObj.AppUrl;
                cfg.OSType = appInfoObj.OSType;
                cfg.PushKey = appInfoObj.PushKey;
                cfg.PushSecret = appInfoObj.PushSecret;
                cfg.UpdateDownloadUrl = appInfoObj.UpdateDownloadUrl;
                cfg.Name = appInfoObj.Name;

               await  appInfoRepo.UpdateOneAsync(t=>t.AppID==appId,cfg);

                msg = "保存成功";
            }

            return msg;
        }
    }
}
