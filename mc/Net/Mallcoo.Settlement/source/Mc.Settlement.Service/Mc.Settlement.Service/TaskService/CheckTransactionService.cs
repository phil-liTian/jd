using Mc.Settlement.Business.BusinessCashCenter;
using Mc.Settlement.Cache;
using Mc.Settlement.Entity;
using Mc.Settlement.Repository.Implements;
using Mc.Settlement.Service.ContractModel;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Settlement.Service.TaskService
{
    public class CheckTransactionService
    {
        private readonly UniqueIndexCache _uniqueIndexCache;
        private readonly Occupy_ONSRepository _occupy_ONSRepository;
        private readonly CashBusinessRepository _cashBusinessRepository;
        private readonly BusinessCashDetailRepository _businessCashDetailRepository;
        private static CashPoolingRepository _cashPoolingRepository;
        private readonly BusinessCashContext _businessCashContext;
        public CheckTransactionService(UniqueIndexCache uniqueIndexCache, Occupy_ONSRepository occupy_ONSRepository, CashBusinessRepository cashBusinessRepository, BusinessCashDetailRepository businessCashDetailRepository, CashPoolingRepository cashPoolingRepository, BusinessCashContext businessCashContext)
        {
            _occupy_ONSRepository = occupy_ONSRepository;
            _cashBusinessRepository = cashBusinessRepository;
            _businessCashDetailRepository = businessCashDetailRepository;
            _cashPoolingRepository = cashPoolingRepository;
            _uniqueIndexCache = uniqueIndexCache;
            _businessCashContext = businessCashContext;
        }
        
        public async Task CheckTransaction()
        {
            try
            {
                var filterList = new List<FilterDefinition<Occupy_ONS>>
                {
                    Occupy_ONSRepository.Filter.Eq(t=>t.Status, Enum.Status.Normal),
                    Occupy_ONSRepository.Filter.Eq(t=>t.MsgStatus,1),
                    Occupy_ONSRepository.Filter.Where(t=>((t.LockSate == 0 && t.StartTime< DateTime.Now.AddSeconds(-5)) || (t.LockSate == 1 && t.StartTime < DateTime.Now.AddMinutes(-5))))
                };
                var filter = Occupy_ONSRepository.Filter.And(filterList);
                var update = Occupy_ONSRepository.Update.Set(x => x.StartTime, DateTime.Now).Set(x => x.LockSate, 1);
                var item = await _occupy_ONSRepository.FindOneAndUpdateAsync(filter, update);
                if (item != null)
                {
                    var res = await CheckTransactionStatus(item);
                    item.Remark = "_time:" + DateTime.Now + ",_res.code:" + res.Code + ",_res.msg" + res.Message;
                    item.UpdateTime = DateTime.Now;
                    if (res.Code == 2 || res.Code == 3)
                    {
                        await MallSettlementEnsure(item);

                        item.MsgStatus = res.Code;
                        await _occupy_ONSRepository.UpdateOneAsync(t => t.ID == item.ID, item);
                    }
                    else
                    {
                        await _occupy_ONSRepository.UpdateOneAsync(t => t.ID == item.ID, item);
                    }
                }    
            }
            catch (Exception ex)
            {

            }
        }

        public async Task<ResponseModel> CheckTransactionStatus(Occupy_ONS onsmodel)
        {
            var result = await _businessCashContext.CheckTransactionStatus(onsmodel);
            return result;
        }

        /// <summary>
        /// 资金操作确认
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public async Task MallSettlementEnsure(Occupy_ONS onsmodel)
        {
            await _businessCashContext.MallSettlementEnsure(onsmodel);
        }
    }
}
