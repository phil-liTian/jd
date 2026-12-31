using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 邀请好友分享配置
    /// </summary>
    public class ShareConfigBusiness
    {
        #region GetInstance

        private static Lazy<ShareConfigBusiness> _instance = new Lazy<ShareConfigBusiness>(() => new ShareConfigBusiness());
        public static ShareConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        ShareConfigRepository shareConfigRep => RepositoryContainer.Resolve<ShareConfigRepository>();

        /// <summary>
        /// 数据保存
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public Result Save(ShareConfig config, CMSUserSModel user) {
            var result = new Result();
            if (config.MallID < 1000 || string.IsNullOrWhiteSpace(config.Title) || string.IsNullOrWhiteSpace(config.Content) || string.IsNullOrWhiteSpace(config.Photo)) {
                result.SetError("参数错误");
                return result;
            }
            var entity = shareConfigRep.Get(x=>x.MallID==config.MallID);
            if (entity == null) { entity = new ShareConfig(); }
            if (entity.ID > 0) {
                shareConfigRep.UpdateOne(x => x.MallID == config.MallID, t => t.Set(x => x.Photo, config.Photo)
                     .Set(x => x.Title, config.Title).Set(x => x.Content, config.Content)
                     .Set(x=>x.UpdateTime,DateTime.Now).Set(x=>x.Updator,user.NickName).Set(x=>x.UpdatorID,user.ID));
                return result;
            }
            entity.Creator = user.NickName;
            entity.CreatorID = user.ID;
            entity.UpdatorID = user.ID;
            entity.Updator = user.NickName;
            entity.Title = config.Title;
            entity.Content = config.Content;
            entity.Photo = config.Photo;
            entity.MallID = config.MallID;
            shareConfigRep.Insert(entity);
            return result;
        }

        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public Result<ShareConfig> GetInfo(long mallId) {
            var result = new Result<ShareConfig>();
            result.Data= shareConfigRep.Get(x => x.MallID == mallId);
            return result;
        }
    }
}
