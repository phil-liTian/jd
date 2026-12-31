using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.ITC;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Itc
{
    public class ITCShopConsumeVoucherRepository : CustomBaseRepository_Mongo<ITCShopConsumeVoucher, long>
    {
        public ITCShopConsumeVoucherRepository() : base()
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallid"></param>
        /// <param name="shopid"></param>
        /// <returns></returns>
        public async Task<List<ITCShopConsumeVoucher>> GetShopConsumeVoucherByMallID(long mallid, long shopid)
        {
            return await base.GetListAsync(s => !s.IsDel && s.MallID == mallid && s.Shops.Any(x => x.ShopID == shopid));
        }
    }
}
