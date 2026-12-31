using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.OCRTemplate;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class OCRShopTemplateRepo : MallBaseOcrRepository_Mongo<OcrShopTemplate, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopName"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<OcrShopTemplate>> GetList(long mallID, long? shopID, string shopName, int missConfigItem, int templateStatus, List<long> shopIds, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, shopID, shopName, missConfigItem, templateStatus, shopIds, null, null);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            var rlis = list.ToList();
            return rlis;
        }
        /// <summary>
        /// 获取导出列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopName"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<OcrShopTemplate>> GetExportList(long mallID, long? shopID, string shopName, DateTime? exportTime, int missConfigItem, int templateStatus, List<long> shopIds, int pageSize, long? id)
        {
            var filter = GetFilter(mallID, shopID, shopName, missConfigItem, templateStatus, shopIds, exportTime, id);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID));
            var rlis = list.ToList();
            return rlis;
        }
        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopName"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long mallID, long? shopID, string shopName, int missConfigItem, int templateStatus, List<long> shopIds)
        {
            var filter = GetFilter(mallID, shopID, shopName, missConfigItem, templateStatus, shopIds, null, null);

            long count = await CountAsync(filter);
            return count;
        }
        /// <summary>
        /// 获取导出数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopName"></param>
        /// <returns></returns>
        public async Task<long> GetExportCount(long mallID, long? shopID, string shopName, DateTime? exportTime, int missConfigItem, int templateStatus, List<long> shopIds)
        {
            var filter = GetFilter(mallID, shopID, shopName, missConfigItem, templateStatus, shopIds, exportTime, null);

            long count = await CountAsync(filter);
            return count;
        }
        /// <summary>
        /// 查询条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopName"></param>
        /// <returns></returns>
        private FilterDefinition<OcrShopTemplate> GetFilter(long mallID, long? shopID, string shopName, int missConfigItem, int templateStatus, List<long> shopIds, DateTime? exportTime, long? id)
        {
            List<FilterDefinition<OcrShopTemplate>> filterList = new List<FilterDefinition<OcrShopTemplate>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));

            if (shopID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ShopID, shopID.Value));
            }
            if (shopIds != null)
            {
                filterList.Add(Filter.Where(x => shopIds.Contains(x.ShopID)));
            }
            if (!string.IsNullOrWhiteSpace(shopName))
            {
                shopName.Replace("+", "\\+");
                filterList.Add(Filter.Where(x => x.ShopName.ToLower().Contains(shopName.ToLower())));
            }
            if (missConfigItem > 0)
            {
                filterList = GetMissConfigItemFilter(missConfigItem, filterList);
            }
            if (templateStatus > -1)
            {
                if (templateStatus == 0)
                {
                    filterList.Add(Filter.Eq(x => x.Status, Mall.Enum.Status.Freezed));
                }
                if (templateStatus == 1)
                {
                    filterList.Add(Filter.Eq(x => x.Status, Mall.Enum.Status.Normal));
                }
            }
            if (exportTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.CreateTime, exportTime.Value));
            }
            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }
            filterList.Add(Filter.Ne(x => x.Status, Mc.Mall.Enum.Status.Deleted));
            var filter = Filter.And(filterList);

            return filter;
        }
        private List<FilterDefinition<OcrShopTemplate>> GetMissConfigItemFilter(int missConfigItem, List<FilterDefinition<OcrShopTemplate>> filterList)
        {
            switch (missConfigItem)
            {
                case 1:
                    filterList.Add(Filter.Eq(x => x.TemplateIndependent, 0));
                    break;
                case 2:
                    filterList.Add(Filter.Where(x => string.IsNullOrEmpty(x.ShopAlias)));
                    break;
                case 3:
                    filterList.Add(Filter.Where(x => string.IsNullOrEmpty(x.ShopAlias2)));
                    break;
                case 4:
                    filterList.Add(Filter.Where(x => string.IsNullOrEmpty(x.TemplateDivide)));
                    break;
                case 5:
                    filterList.Add(Filter.Where(x => string.IsNullOrEmpty(x.InvoiceAlias)));
                    break;
                case 6:
                    filterList.Add(Filter.Where(x => string.IsNullOrEmpty(x.TradeAmountPrefix)));
                    break;
                case 7:
                    filterList.Add(Filter.Eq(x => x.TradeAmountMax, 0));
                    break;
                case 8:
                    filterList.Add(Filter.Eq(x => x.TradeAmountMin, 0));
                    break;
                case 9:
                    filterList.Add(Filter.Eq(x => x.TradeAmountNumType, 0));
                    break;
                case 10:
                    filterList.Add(Filter.Where(x => string.IsNullOrEmpty(x.TradeDatePrefix)));
                    break;
                case 11:
                    filterList.Add(Filter.Where(x => string.IsNullOrEmpty(x.TradeTimePrefix)));
                    break;
                case 12:
                    filterList.Add(Filter.Where(x => string.IsNullOrEmpty(x.TradeDateTpl)));
                    break;
                case 13:
                    filterList.Add(Filter.Where(x => string.IsNullOrEmpty(x.TradeTimeTpl)));
                    break;
                case 14:
                    filterList.Add(Filter.Eq(x => x.TradeDateReverse, 0));
                    break;
                case 15:
                    filterList.Add(Filter.Eq(x => x.TradeTimeReverse, 0));
                    break;
                case 16:
                    filterList.Add(Filter.Eq(x => x.TradeTimeZero, 0));
                    break;
                case 17:
                    filterList.Add(Filter.Where(x => string.IsNullOrEmpty(x.TradeTimeZeroDefault)));
                    break;
                case 18:
                    filterList.Add(Filter.Eq(x => x.TradeNoOut, 0));
                    break;
                case 19:
                    filterList.Add(Filter.Where(x => string.IsNullOrEmpty(x.TradeNoPrefix)));
                    break;
                case 20:
                    filterList.Add(Filter.Eq(x => x.TradeNoType, 0));
                    break;
                case 21:
                    filterList.Add(Filter.Where(x => string.IsNullOrEmpty(x.TradeNoAdvcomp)));
                    break;
                case 22:
                    filterList.Add(Filter.Eq(x => x.TradeNoStart, 0));
                    break;
                case 23:
                    filterList.Add(Filter.Eq(x => x.TradeNoBaseLen, 0));
                    break;
                case 24:
                    filterList.Add(Filter.Eq(x => x.TradeNoMinLen, 0));
                    break;
                case 25:
                    filterList.Add(Filter.Where(x => string.IsNullOrEmpty(x.MallAlias)));
                    break;
                case 26:
                    filterList.Add(Filter.Where(x => string.IsNullOrEmpty(x.RiskAlias)));
                    break;
                case 27:
                    filterList.Add(Filter.Where(x => string.IsNullOrEmpty(x.InvalidAlias)));
                    break;
            }
            return filterList;
        }
    }
}
