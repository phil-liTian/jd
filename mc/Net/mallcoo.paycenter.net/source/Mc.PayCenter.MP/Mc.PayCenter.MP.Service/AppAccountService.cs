using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Mc.PayCenter.Service
{

    [DependencyIoc(typeof(AppAccountService))]
    public class AppAccountService
    {
        private AppAccountRepositoryAsync _repository = new AppAccountRepositoryAsync();
        //private static AppAccountService _instance = new AppAccountService();

        private OPLogRepoAsync _oprepo
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<OPLogRepoAsync>(); }
        }

        public static AppAccountService Instance
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<AppAccountService>(); }
        }

        public async Task<AppAccount> GetById(int id)
        {
            return await _repository.GetAsync(id);
        }

        public async Task<long> Delete(int id, long opid, string opname)
        {
            var result = await _repository.DeleteOneAsync(id, WriteConcern.Acknowledged);
            Dictionary<string, string> after = new Dictionary<string, string>();
            after.Add("应用账号[应用编号]", id.ToString());
            await _oprepo.Add(new OPLog()
            {
                OPID = opid,
                OPName = opname,
                TableName = TableName.AppAccount.Description(),
                Type = LogType.Delete,
                ContentAfter = after
            });
            return result.DeletedCount;
        }

        public async Task<bool> IsAppAccountExists(int id)
        {
            return await _repository.IsAppAccountExists(id);
        }

        public async Task<List<AppAccount>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task Add(AppAccount entity)
        {
            await _repository.Add(entity);
            Dictionary<string, string> after = new Dictionary<string, string>();
            after.Add("应用编号", entity.ID.ToString());
            after.Add("应用名", entity.Name);
            after.Add("应用密钥", entity.AppSecret);
            after.Add("支付回调域名", entity.PayNotifyHost);
            after.Add("支付回调地址", entity.PayNotifyUri);
            after.Add("退款回调域名", entity.RefundNotifyHost);
            after.Add("退款回调地址", entity.RefundNotifyUri);
            after.Add("订单详情地址", entity.OrderDetailUrl);
            await _oprepo.Add(new OPLog()
            {
                OPID = entity.UpdateUserId,
                OPName = entity.UpdateUserName,
                TableName = TableName.AppAccount.Description(),
                Type = LogType.Add,
                ContentAfter = after
            });
        }

        public async Task Edit(AppAccount entity)
        {

            var t = await _repository.GetAsync(entity.ID);
            await _repository.Edit(entity);
            Dictionary<string, string> before = new Dictionary<string, string>();
            before.Add("应用编号", t.ID.ToString());
            before.Add("应用名", t.Name);
            before.Add("应用密钥", t.AppSecret);
            before.Add("支付回调域名", t.PayNotifyHost);
            before.Add("支付回调地址", t.PayNotifyUri);
            before.Add("退款回调域名", t.RefundNotifyHost);
            before.Add("退款回调地址", t.RefundNotifyUri);
            before.Add("订单详情地址", t.OrderDetailUrl);
            before.Add("业务是否需要接受失败通知", t.NotifyExceptionPay.ToString());
            before.Add("支付中心失败是否回滚相关金额数据", t.PayCenterRoolbackFund.ToString());
            before.Add("业务类型", t.Type.Description());
            Dictionary<string, string> after = new Dictionary<string, string>();
            after.Add("应用编号", entity.ID.ToString());
            after.Add("应用名", entity.Name);
            after.Add("应用密钥", entity.AppSecret);
            after.Add("支付回调域名", entity.PayNotifyHost);
            after.Add("支付回调地址", entity.PayNotifyUri);
            after.Add("退款回调域名", entity.RefundNotifyHost);
            after.Add("退款回调地址", entity.RefundNotifyUri);
            after.Add("订单详情地址", entity.OrderDetailUrl);
            after.Add("业务是否需要接受失败通知", entity.NotifyExceptionPay.ToString());
            after.Add("支付中心失败是否回滚相关金额数据", entity.PayCenterRoolbackFund.ToString());
            after.Add("业务类型", t.Type.Description());
            await _oprepo.Add(new OPLog()
            {
                OPID = entity.UpdateUserId,
                OPName = entity.UpdateUserName,
                TableName = TableName.AppAccount.Description(),
                Type = LogType.Update,
                ContentBefore = before,
                ContentAfter = after
            });
        }

        public Task<Tuple<List<AppAccount>, long>> GetList(int id, string name, int skip = 0, int limit = 10)
        {
            return _repository.GetList(id, name, skip: skip, limit: limit);
        }

        /// <summary>
        /// 根据IDList查询数据
        /// </summary>
        /// <param name="idlist">IDList</param>
        /// <returns></returns>
        public async Task<List<AppAccount>> GetListByIDList_Async(List<int> idlist)
        {
            return await _repository.GetListByIDList_Async(idlist: idlist);
        }


        /// <summary>
        /// 获取商场所属应用列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>

        public Task<List<AppAccount>> GetMallAppAccountList(long mallId)
        {
            return _repository.GetMallAppAccountList(mallId);
        }

        /// <summary>
        /// 刷应用数据
        /// </summary>
        /// <returns></returns>
        public async Task<string> SetAppAccountDoBrush()
        {
            int UpdateSuccessCount = 0;
            var appAccountList = await _repository.GetListAsync(null);
            if (appAccountList != null && appAccountList.Count > 0)
            {
                foreach (var appAccount in appAccountList)
                {
                    appAccount.Type = AppAccountType.Standard;
                    await _repository.UpdateAppAccountType(appAccount);
                    UpdateSuccessCount++;
                }
            }
            return $"执行刷{UpdateSuccessCount}条记录";
        }

       /// <summary>
       ///   根据应用名称获取
       /// </summary>
       /// <param name="appName"></param>
       /// <returns></returns>
        public async Task<AppAccount> GetByName(string appName)
        {
            return await _repository.GetAsync(x => x.Name == appName);
        }
    }
}