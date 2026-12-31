using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(PayOrderExtendRepository))]
    public class PayOrderExtendRepository : BaseRepositoryAsync<PayOrderExtend, string>
    {
        static PayOrderExtendRepository _instance;
        public new static PayOrderExtendRepository Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (typeof(PayOrderExtendRepository))
                        _instance = new PayOrderExtendRepository();
                }
                return _instance;
            }
        }
        /// <summary>
        /// 根据多个订单Id,查询多个订单扩展表
        /// </summary>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        public async Task<List<PayOrderExtend>> GetOrderExtendByOrderIds(List<string> orderIds)
        {
            var filter = Filter.In(nameof(PayOrderExtend.ID), orderIds);
            return await this.GetListAsync(filter);
        }

        /// <summary>
        /// 更新appid
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="appid"></param>
        /// <returns></returns>
        public async Task<bool> SetAppId(string orderNo, string appid)
        {
            var filter = Filter.Eq(nameof(PayOrderExtend.ID), orderNo);
            var update = Update.Set(nameof(PayOrderExtend.AppId), appid);
            await this.UpdateOneAsync(filter, update);
            return true;
        }


    }
}
