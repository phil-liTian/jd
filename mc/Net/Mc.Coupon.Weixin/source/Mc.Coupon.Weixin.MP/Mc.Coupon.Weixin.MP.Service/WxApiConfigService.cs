using Mc.Coupon.Weixin.Entity;
using Mc.Coupon.Weixin.Entity.Config;
using Mc.Coupon.Weixin.MP.Repository;
using Mc.Coupon.Weixin.Repository;
using Mc.OPService.Client;
using Mc.OPService.ContractModel;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.MP.Service
{
    public class WxApiConfigService
    {
        /// <summary>
        /// 配置仓储
        /// </summary>
        WxApiConfigRepoAsync configRepo
        {
            get { return RepositoryContainer.Resolve<WxApiConfigRepoAsync>(); }
        }
        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<WxApiConfig> GetByMallId(long mallId)
        {
            var config = await configRepo.GetAsync(WxApiConfigRepoAsync.Filter.Where(w => w.MallID == mallId));
            if (config == null) { config = new WxApiConfig { MallID = mallId }; }
            //OPService获取appid
            var req = new AccessTokenRequest() { MallID = mallId };
            var res = await APIClient.GetInstance.GetAppIDAsync(req);
            if (res != null && res.Code == OPService.Code.CodeEnum.Success)
            {
                config.AppId = res.Data;
            }
            return config;
        }
        /// <summary>
        /// 存储配置
        /// </summary>
        /// <param name="defaultMallId">默认服务商配置所在商场编号</param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task SaveAsync(long defaultMallId, WxApiConfig entity)
        {
            var defaultConfig = await configRepo.GetAsync(WxApiConfigRepoAsync.Filter.Where(w => w.MallID == defaultMallId));
            if (defaultConfig != null)
            {
                entity.Cert = defaultConfig.Cert;
                entity.CertKey = defaultConfig.CertKey;
                entity.PayKey = defaultConfig.PayKey;
            }
            await SaveAsync(entity);
        }
        /// <summary>
        /// 保存配置
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task SaveAsync(WxApiConfig entity)
        {
            if (entity.ID == 0)
            {
                entity.CreateTime = entity.UpdateTime;
                entity.Creator = entity.Creator;
                entity.CreatorID = entity.CreatorID;
                await configRepo.InsertAsync(entity);
            }
            else
            {
                var filter = WxApiConfigRepoAsync.Filter.Where(w => w.ID == entity.ID);
                var update = WxApiConfigRepoAsync.Update.Set(w => w.MchId, entity.MchId)
                    .Set(w => w.AppId, entity.AppId)
                    .Set(w => w.IsChildMch, entity.IsChildMch)
                    .Set(w => w.Cert, entity.Cert)
                    .Set(w => w.CertKey, entity.CertKey)
                    .Set(w => w.PayKey, entity.PayKey)
                    .Set(w => w.UpdateTime, entity.UpdateTime)
                    .Set(w => w.Updator, entity.Updator)
                    .Set(w => w.UpdatorID, entity.UpdatorID);
                await configRepo.UpdateOneAsync(filter, update);
            }
        }

        public async Task Copy10008ToFu10000(long mallId)
        {
            var configfu1000 = await configRepo.GetAsync(WxApiConfigRepoAsync.Filter.Where(w => w.MallID == mallId));
            if (configfu1000 == null)
            {
                var config = await configRepo.GetAsync(WxApiConfigRepoAsync.Filter.Where(w => w.MallID == 10008));
                config.MallID = mallId;
                config.MallName = "微信卡券服务商证书";
                await configRepo.InsertAsync(config);
            }

        }
    }
}