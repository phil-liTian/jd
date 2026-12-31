using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 消息推送配置
    /// </summary>
    public class MessageConfigBusiness
    {
        #region GetInstance

        private static Lazy<MessageConfigBusiness> _instance = new Lazy<MessageConfigBusiness>(() => new MessageConfigBusiness());
        public static MessageConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        MessageConfigRepository messageConfigRep => RepositoryContainer.Resolve<MessageConfigRepository>();
        #endregion


        /// <summary>
        /// 获取商场的消息推送配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public Result<MessageConfig> GetConfigs(long mallId)
        {
            var result = new Result<MessageConfig>();
            result.Data = messageConfigRep.GetByMallId(mallId);
            return result;
        }

        /// <summary>
        /// 保存商场 消息推送配置
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result SaveMessageConfigs(SaveMessageConfigRequest request, CMSUserSModel user)
        {
            Result result = CheckData(request);
            if (result.Code != CodeEnum.Success) { return result; }

            var entity = messageConfigRep.GetByMallId(request.MallId);
            if (entity == null) { AddConfig(request, user); }
            else { UpdateConfig(request, user); }
            return result;

        }

        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Result CheckData(SaveMessageConfigRequest request)
        {
            Result result = new Result();
            if (request.MallId <= 0)
            {
                result.SetError("mallId不能为0");
                return result;
            }
            if (request.Configs == null || request.Configs.Count == 0)
            {
                result.SetError("推送配置不能为空");
                return result;
            }

            foreach (var item in request.Configs)
            {
                if (item.PushType <= 0 || (item.PushType == 1 && string.IsNullOrWhiteSpace(item.Time)))
                {
                    result.SetError($"{item.MessageType.GetDescription()}推送配置参数有误，请检查");
                    return result;
                }
                if (item.Hours <= 0 && item.Days <= 0) {
                    result.SetError($"{item.MessageType.GetDescription()}推送配置时间需大于0，请检查");
                    return result;
                }
            }
            return result;
        }

        /// <summary>
        /// 更新配置
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        private void UpdateConfig(SaveMessageConfigRequest request, CMSUserSModel user)
        {
            var configs = ModelConverter.ConvertObject<List<MessageConfigModel>, List<MessageConfigItem>>(request.Configs);
            messageConfigRep.UpdateOne(x => x.MallId == request.MallId && x.Status == Mc.Mall.Enum.Status.Normal, x => x.Set(t => t.Configs, configs)
                     .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
        }

        /// <summary>
        /// 新增配置
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        private void AddConfig(SaveMessageConfigRequest request, CMSUserSModel user)
        {
            var entity = new MessageConfig();
            entity.Creator = user.Name;
            entity.CreatorID = user.ID;
            entity.Updator = user.Name;
            entity.UpdatorID = user.ID;
            entity.MallId = request.MallId;
            entity.Configs = ModelConverter.ConvertObject<List<MessageConfigModel>, List<MessageConfigItem>>(request.Configs);
            messageConfigRep.Insert(entity);
        }
    }
}
