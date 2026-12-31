using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Event;
using Mc.Custom.ClientApp.Service.MQ;
using Mc.Custom.Entity.Event;
using Mc.Custom.Util;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.MQEvent
{
    public class MQEventService : BaseBusiness
    {

        private static MLong_CustomRepostory<AutoEventConfig> AutoEventConfigResp => RepositoryContainer.Resolve<MLong_CustomRepostory<AutoEventConfig>>();


        public async Task<Tuple<List<AutoEventConfig>, long>> SearchAutoEventConfig(SearchAutoEventConfigRequest request)
        {
            Expression<Func<AutoEventConfig, bool>> where = x => x.ID > 0;
            if (!string.IsNullOrEmpty(request.RouteKey))
            {
                where = where.And(x => x.RouteKey.Contains(request.RouteKey));
            }
            if (!string.IsNullOrEmpty(request.GroupId))
            {
                where = where.And(x => x.GroupId.Contains(request.GroupId));
            }
            if (!string.IsNullOrEmpty(request.ExChangeName))
            {
                where = where.And(x => x.ExChangeName.Contains(request.ExChangeName));
            }
            if (!string.IsNullOrEmpty(request.QueueName))
            {
                where = where.And(x => x.QueueName.Contains(request.QueueName));
            }
            if (!string.IsNullOrEmpty(request.EventId))
            {
                where = where.And(x => x.EventId.Contains(request.EventId));
            }
            if (!string.IsNullOrEmpty(request.EventName))
            {
                where = where.And(x => x.EventName.Contains(request.EventName));
            }
            if (request.EventType.HasValue)
            {
                where = where.And(x => x.EventType == request.EventType);
            }
            return await AutoEventConfigResp.TupleList(where, null, x => x.ID, SortType.Descending, null, null, request.PageInfo.PageIndex, request.PageInfo.PageSize);

        }
        public async Task<bool> EditEventConfig(EditEventConfigRequest request)
        {
            bool result = true;
            var entity = await AutoEventConfigResp.GetAsync(x => x.EventId == request.EventId && x.GroupId == request.GroupId);
            if (!request.Edit)
            {
                if (entity == null)
                {
                    throw new BaseCustomException("未找到配置");
                }
                entity.EventType = request.EventType;
                entity.CreateTime = DateTime.Now;
                entity.Creator = request.Creator;
                entity.CreatorID = request.CreatorID;
                entity.UpdateTime = DateTime.Now;
                entity.Updator = request.Updator;
                entity.UpdatorID = request.UpdatorID;
                await AutoEventConfigResp.FindOneAndUpdateAsync(x => x.ID == entity.ID, entity);
                IdRequest idreq = new IdRequest()
                {
                    Id = entity.ID
                };
                for (int i = 0; i < entity.ServiceCount * 2; i++)
                {
                    result = result && CustomRabbitClient.MQClient.Publish(JsonConvert.SerializeObject(idreq), CustomRabbitClient.AddMQEventRouteKey, CustomRabbitClient.AddMQEventEXCHANGE);
                }
            }
            else
            {
                entity = await AutoEventConfigResp.FindOneAndUpdateAsync(x => x.EventId == request.EventId && x.GroupId == request.GroupId, new AutoEventConfig()
                {
                    CreateTime = DateTime.Now,
                    GroupId = request.GroupId,
                    EventId = request.EventId,
                    Creator = request.Creator,
                    CreatorID = request.CreatorID,
                    EventName = request.EventName,
                    ExChangeName = request.ExChangeName,
                    IsDel = request.IsDel,
                    MallExConfigKey = request.MallExConfigKey,
                    QueueName = request.QueueName,
                    RouteKey = request.RouteKey,
                    UpdateTime = DateTime.Now,
                    Updator = request.Updator,
                    UpdatorID = request.UpdatorID,
                    Url = request.Url,
                    exchangeType = string.IsNullOrEmpty(request.exchangeType) ? "direct" : request.exchangeType,
                    ServiceCount = request.ServiceCount,
                    MQConnectionStr = request.MQConnectionStr,
                    execMallids = request.execMallids,
                    ExtendConfig = request.ExtendConfig,
                    EventType = entity == null ? 0 : entity.EventType
                }, true);
            }
            return result;
        }
    }
}
