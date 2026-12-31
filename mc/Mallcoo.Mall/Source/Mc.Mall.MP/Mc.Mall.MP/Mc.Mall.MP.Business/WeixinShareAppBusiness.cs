using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using Mc.Mall.ViewModel;
using MongoDB.Bson;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business
{
    public static class WeixinShareAppBusiness
    {
        #region 初始化
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static WeixinShareAppRepo weixinShareAppRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WeixinShareAppRepo>();
            }
        }
        #endregion


        /// <summary>
        /// add or update
        /// </summary>
        /// <returns></returns>
        public static async Task UpdateOne(WeixinShareApp model, long userID, string userName)
        {
            DateTime now = DateTime.Now;
            if (model.ID > 0)
            {//编辑
                var orginModel = await weixinShareAppRepo.GetAsync(t => t.ID == model.ID);
                if (orginModel == null)
                {
                    return;
                }

                //update
                var oldomcc = orginModel.ToBsonDocument();
                orginModel.AppMallID = model.AppMallID;

                await weixinShareAppRepo.UpdateAsync(t => t.ID == orginModel.ID, orginModel, oldomcc, userID, userName);
            }
            else
            {//新增
                await weixinShareAppRepo.InsertAsync(model, userID, userName);
            }
        }


        public static async Task DeleteAsync(long ID, long userID, string userName)
        {
            await weixinShareAppRepo.DeleteAsync(t => t.ID == ID, userID, userName);
        }

        /// <summary>
        /// 取得微信公众号所在的商场（用于多商场共用同一公众号）
        /// </summary>
        /// <param name="subMallID"></param>
        public static async Task<string> GetAppMallString(long subMallID)
        {
            var model = await weixinShareAppRepo.GetAsync(t => t.MallID == subMallID && t.AppMallID != subMallID && t.Status == Enum.Status.Normal);
            if (model == null)
            {
                return "";
            }

            //get appMall
            var appMall = await mallRepo.GetAsync(t => t.ID == model.AppMallID && t.Status == Enum.Status.Normal);
            if (appMall == null)
            {
                return "";
            }

            return string.Format("{0}[{1}]", appMall.Name, appMall.ID);
        }

    }
}
