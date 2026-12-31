using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Repository.FundOversea;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service
{

    [DependencyIoc(typeof(FundOverseaService))]
    public class FundOverseaService
    {
        private FundOverseaPayOrderRepository _fundOverseaPayOrderRepository = GlobalAppContext.ServiceProvider.GetRequiredService<FundOverseaPayOrderRepository>();
        private FundOverseaRecordRepository fundOverseaRecordRepository = GlobalAppContext.ServiceProvider.GetRequiredService<FundOverseaRecordRepository>();
        private OverseaShopConfigRepository _overseaShopConfigRepository = GlobalAppContext.ServiceProvider.GetRequiredService<OverseaShopConfigRepository>();


        /// <summary>
        /// 根据支付单号列表获取资金出境单列表
        /// </summary>
        /// <param name="payOrderIds"></param>
        /// <returns></returns>
        public async Task<List<FundOverseaPayOrder>> GetOrdersByPayOrderIds(List<string> payOrderIds)
        {
            return await _fundOverseaPayOrderRepository.GetOrdersByPayOrderIds(payOrderIds);
        }

        #region  境外商户基础信息配置
        /// <summary>
        /// 保存境外商户基础信息配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task SaveOverseaShopConfig(OverseaShopConfig config)
        {
            if (config.ID > 0)
            {
                await _overseaShopConfigRepository.UpdateOneAsync(x => x.ID == config.ID, config, false);
            }
            else
            {
                await _overseaShopConfigRepository.InsertAsync(config);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        public async Task<OverseaShopConfig> GetOverseaShopConfigByMchId(long mchId)
        {
            return await _overseaShopConfigRepository.GetConfigByMchId(mchId);
        }


        #endregion

        #region 出境单列表查询

        /// <summary>
        /// 出境单列表查询
        /// </summary>
        /// <param name="fundOverseaPayOrder"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <param name="exchangeRateStartTime"></param>
        /// <param name="exchangeRateEndTime"></param>
        /// <returns></returns>
        public async Task<Pager<FundOverseaPayOrder>> GetFundOverseaOrderList(FundOverseaPayOrder fundOverseaPayOrder,QueryFundOverSeaStatus QueryStatus, int pageSize, int pageIndex)
        {
            return await _fundOverseaPayOrderRepository.GetFundOverseaOrderList(fundOverseaPayOrder,QueryStatus, pageSize, pageIndex);
        }

        /// <summary>
        /// 查询支付单的出境记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public async Task<List<FundOverseaRecord>> GetRecordList(long mallId, string payOrderId)
        {
            return await fundOverseaRecordRepository.GetRecordList(mallId, payOrderId);
        }

        #endregion

    }
}
