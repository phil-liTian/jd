using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.ITC;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.ITC
{
    public class ITCShopConsumeVoucherRepository : CustomBaseRepository_Mongo<ITCShopConsumeVoucher, long>
    {
        public ITCShopConsumeVoucherRepository() : base()
        {

        }

        public async Task<ITCShopConsumeVoucher> GetITCShopConsumeVoucherByID(long id)
        {
            return await base.GetAsync(s => s.ID == id && !s.IsDel);
        }

        public async Task AddITCShopConsumeVoucher(ITCShopConsumeVoucher shopConsumeVoucher)
        {
            shopConsumeVoucher.CreateTime = DateTime.Now;
            shopConsumeVoucher.UpdateTime = DateTime.Now;
            shopConsumeVoucher.IsDel = false;
            shopConsumeVoucher.VoucherType = Enum.ITC.VoucherTypeEnum.Invoice;
            await base.InsertAsync(shopConsumeVoucher);
        }

        public async Task UpdateITCShopConsumeVoucher(long id, ITCShopConsumeVoucher shopConsumeVoucher)
        {
            shopConsumeVoucher.UpdateTime = DateTime.Now;
            await base.FindOneAndUpdateAsync(s => s.ID == id, shopConsumeVoucher);
        }

        public async Task<Tuple<List<ITCShopConsumeVoucher>, long>> GetITCShopConsumeVoucherList(long mallID, string shopid, string shopname, int pageindex, int pagesize)
        {
            var filter = GetFilter(mallID, shopid, shopname);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pagesize, (pageindex - 1) * pagesize);

            long count = await CountAsync(filter);

            return new Tuple<List<ITCShopConsumeVoucher>, long>(list, count);
        }

        private FilterDefinition<ITCShopConsumeVoucher> GetFilter(long mallID, string shopid, string shopname)
        {
            List<FilterDefinition<ITCShopConsumeVoucher>> filterList = new List<FilterDefinition<ITCShopConsumeVoucher>>
            {
                Filter.Where(x => x.MallID == mallID&&!x.IsDel)
            };
            if (!string.IsNullOrWhiteSpace(shopname))
            {
                filterList.Add(Filter.Where(x => x.Shops.Any(s => s.ShopName.Contains(shopname))));
            }

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
