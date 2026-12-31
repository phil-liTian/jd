using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Dev.Model;
using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Entity.Basic;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.Dev
{
    /// <summary>
    /// 开发者
    /// </summary>
    public class DevService
    {

        #region 实例化
        /// <summary>
        /// 应用密钥--异步仓储
        /// </summary>
        private AppKeyRepositoryAsync appKeyRepAsync
        {
            get { return RepositoryContainer.Resolve<AppKeyRepositoryAsync>(); }
        }

        /// <summary>
        /// 应用--异步仓储
        /// </summary>
        private AppRepositoryAsync appRepAsync
        {
            get { return RepositoryContainer.Resolve<AppRepositoryAsync>(); }
        }

        #endregion

        /// <summary>
        /// 获取应用列表 访问量很少，一年才100次左右
        /// </summary>
        /// <param name="devID"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<AppModel>>> GetAppList(long devID,long? mallID=null)
        {
            var appKey = new AppKey();
            var appModelList = new List<AppModel>();

            var appList = await appRepAsync.GetListByDevID(devID,mallID);
            if(appList==null || appList.Count<=0)
            {
                ResponseBuilder.Create<List<AppModel>>(ClientCode.DataIsNull);
            }

            foreach (var item in appList)
            {
                appKey = await appKeyRepAsync.GetByAppID(item.ID);

                var model = new AppModel();
                
                model.AppID = item.ID;
                model.AppName = item.Name;
                model.PrivateKey = appKey.PrivateKey;
                model.PublicKey = appKey.PublicKey;
                model.IsPerpetual = item.IsPerpetual;
                model.BeginTime = item.IsPerpetual?DateTime.MinValue : item.BeginTime;
                model.EndTime = item.IsPerpetual ? DateTime.MaxValue:item.EndTime;
                model.MallID = item.MallID;
                model.MallName = item.MallName;

                appModelList.Add(model);
            }

            var result= ResponseBuilder.Create<List<AppModel>>(ClientCode.Success,data: appModelList);

            return result;
        }
    }

}
