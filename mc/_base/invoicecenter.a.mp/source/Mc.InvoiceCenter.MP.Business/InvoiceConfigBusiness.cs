using Mc.InvoiceCenter.ClientApp.Repository;
using Mc.InvoiceCenter.Entity;
using Mc.InvoiceCenter.Enum;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.MP.Business
{
    /// <summary>
    /// 开票基础配置
    /// </summary>
    public class InvoiceConfigBusiness
    {
        private static InvoiceConfigRepo invoiceConfigRepo => RepositoryContainer.Resolve<InvoiceConfigRepo>();
        private static RegionRepo regionRepo => RepositoryContainer.Resolve<RegionRepo>();

        public static async Task<InvoiceConfig> GetInvoiceConfigById(long id)
        {
            return await invoiceConfigRepo.GetAsync(e => e.ID == id && !e.IsDel);
        }

        public static async Task Update(InvoiceConfig model)
        {
            await invoiceConfigRepo.UpdateOneAsync(e => e.ID == model.ID, model);
        }

        public static async Task Insert(InvoiceConfig model)
        {
            await invoiceConfigRepo.InsertAsync(model);
        }

        public static async Task<Tuple<long, List<InvoiceConfig>>> GetInvoiceConfigList(long mallId, int pageIndex, int pageSize)
        {
            var filter = InvoiceConfigRepo.Filter.Where(e => e.MallID == mallId && !e.IsDel);
            try
            {
                var count = await invoiceConfigRepo.CountAsync(filter);
                var list = await invoiceConfigRepo.GetListAsync(filter, sort: InvoiceConfigRepo.Sort.Descending(e => e.ID), limit: pageSize, skip: (pageIndex - 1) * pageSize);
                return new Tuple<long, List<InvoiceConfig>>(count, list);
            }
            catch (Exception ex)
            {

            }
            return null;
        }

        public static async Task<bool> UpdateInvoiceConfigStatus(InvoiceConfig InvoiceConfig)
        {
            var filter = InvoiceConfigRepo.Filter.Where(e => e.ID == InvoiceConfig.ID);
            var updator = Builders<InvoiceConfig>.Update.Set(e => e.Status, InvoiceConfig.Status)
                  .Set(e => e.IsDel, InvoiceConfig.IsDel).Set(e => e.UpdateTime, InvoiceConfig.UpdateTime)
                .Set(e => e.UpdatorID, InvoiceConfig.UpdatorID).Set(e => e.Updator, InvoiceConfig.Updator);
            return await invoiceConfigRepo.FindOneAndUpdateAsync(filter, update: updator) != null;
        }

        /// <summary>
        /// 业务类型是否已存在
        /// </summary>
        /// <param name="iD"></param>
        /// <param name="businessType"></param>
        /// <returns></returns>
        public static async Task<bool> IsBusinessExist(long id, BusinessType businessType, long mallID)
        {
            if (id > 0)
            {
                return await invoiceConfigRepo.ExistsAsync(e => !e.IsDel && e.ID != id && e.BusinessType == businessType && e.MallID == mallID);
            }
            return await invoiceConfigRepo.ExistsAsync(e => !e.IsDel && e.BusinessType == businessType && e.MallID == mallID);
        }
        /// <summary>
        /// 业务类型下 业务编号是否已存在
        /// </summary>
        /// <param name="id"></param>
        /// <param name="businessType"></param>
        /// <param name="mallID"></param>
        /// <param name="busnumber"></param>
        /// <returns></returns>
        public static async Task<bool> IsBusinessNumberExist(long id, BusinessType businessType, long mallID, string busnumber)
        {
            if (id > 0)
            {
                return await invoiceConfigRepo.ExistsAsync(e => !e.IsDel && e.ID != id && e.BusinessType == businessType && e.MallID == mallID && e.BusinessNumber == busnumber);
            }
            return await invoiceConfigRepo.ExistsAsync(e => !e.IsDel && e.BusinessType == businessType && e.MallID == mallID && e.BusinessNumber == busnumber);
        }
        public static async Task<List<Region>> GetRegionList()
        {
            return await regionRepo.GetListAsync();
        }

        public static async Task<InvoiceConfig> GetInvoiceConfig(long mallID, string busnumber, BusinessType businessType = BusinessType.ParkingLot)
        {
            try
            {
                var invoceConfig = new InvoiceConfig();
                if (string.IsNullOrWhiteSpace(busnumber))
                {
                    invoceConfig = await invoiceConfigRepo.GetAsync(e => !e.IsDel && e.MallID == mallID && e.Status == Status.Normal && e.BusinessType == businessType);
                }
                else
                {
                    invoceConfig = await invoiceConfigRepo.GetAsync(e => !e.IsDel && e.MallID == mallID && e.Status == Status.Normal && e.BusinessType == businessType && e.BusinessNumber == busnumber);
                }
                if (invoceConfig == null || string.IsNullOrEmpty(invoceConfig.SalesTaxNo))
                {
                    return null;
                }
                return invoceConfig;
            }
            catch (Exception)
            {

            }

            return null;
        }
    }
}
