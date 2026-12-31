using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.BFC;
using Mc.Custom.Entity.PushPlan;
using Mc.Custom.MP.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class PushPlanBusiness : BaseBusiness
    {
        private PushPlanRepository pushPlanRepostory => RepositoryContainer.Resolve<PushPlanRepository>();

        public async Task<Tuple<List<PushPlan>, long>> GetPushPlanList(long mallid, string name, int pageIndex = 1, int pageSize = 10)
        {
            List<FilterDefinition<PushPlan>> filterList = new List<FilterDefinition<PushPlan>>();
            filterList.Add(PushPlanRepository.Filter.Where(x => x.MallID == mallid && x.IsDel == false));
            if (!string.IsNullOrEmpty(name))
            {
                filterList.Add(PushPlanRepository.Filter.Where(x => x.Name.Contains(name)));
            }
            return await pushPlanRepostory.TupleList(MLong_CustomRepostory<PushPlan>.Filter.And(filterList),
                MLong_CustomRepostory<PushPlan>.Sort.Descending(x => x.CreateTime), pageIndex, pageSize);
        }

        public async Task<Tuple<bool, string>> SavePlan(PushPlan entity)
        {
            try
            {
                entity = DefaultVal<PushPlan>(entity);
                if (entity.IsSend)
                {
                    entity.SendStatus = Enum.SendStatus.Sended;
                    entity.PublishTime = DateTime.Now;
                }
                if (entity.ID > 0)
                {
                   var plan= await pushPlanRepostory.GetAsync(x => x.MallID == entity.MallID && x.ID == entity.ID);
                    if (plan==null) {
                        return new Tuple<bool, string>(false, "保存失败：未查询到该数据");
                    }
                    plan.UpdateTime = entity.UpdateTime;
                    plan.Updator = entity.Updator;
                    plan.UpdatorID = entity.UpdatorID;
                    plan.SendCount = entity.SendCount;
                    plan.Name = entity.Name;
                    plan.MarketTargets = entity.MarketTargets;
                    plan.Template = entity.Template;
                    plan.SendStatus = entity.SendStatus;
                    plan.MsgType = entity.MsgType;
                    plan.MailMessage = entity.MailMessage;
                    if(plan.MsgType == Enum.PushPlan.MsgType.Message)
                    {
                        plan.Template = null;
                    }
                    else
                    {
                        plan.MailMessage = null;
                    }
                    await pushPlanRepostory.UpdatePushPlanAsync(entity.ID, plan);
                }
                else
                {
                    await pushPlanRepostory.InsertAsync(entity);
                }
                return new Tuple<bool, string>(true, string.Empty);
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }
        /// <summary>
        /// 获取计划
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PushPlan> GetPlan(long mallid,long id) 
        {
            return await pushPlanRepostory.GetAsync(x => x.MallID == mallid && x.ID == id);
        }
        /// <summary>
        /// 删除计划
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool,string>> DeletePlan(long mallid, long id) 
        {
            var entity = await pushPlanRepostory.GetAsync(x => x.MallID == mallid && x.ID == id);
            if (entity==null) {
                return new Tuple<bool, string>(false,"计划不存在");
            }
            entity = DefaultVal<PushPlan>(entity);
            entity.IsDel = true;
            await pushPlanRepostory.UpdatePushPlanAsync(entity.ID, entity);
            return new Tuple<bool, string>(true, "");
        }

        public async Task UpdateSendStatus(PushPlan entity)
        {
            entity = DefaultVal<PushPlan>(entity);
            entity.SendStatus = Enum.SendStatus.Sended;
            entity.PublishTime = DateTime.Now;
            await pushPlanRepostory.UpdatePushPlanAsync(entity.ID, entity);
        }
    }
}
