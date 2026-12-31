using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.OpenPlatform_Ext;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.OpenPlatform_Ext
{
    public class ThirdPartyShopCodeRepo : OpenPlatform_ExtBaseRepository_Mongo<ThirdPartyShopCode, long>
    {
        public async Task<long> GetShopIDByThirdPartyCode(long mallID, string thirdPartyCode)
        {
            var info = await GetAsync(o => o.MallID == mallID && o.ThirdPartyCode == thirdPartyCode && o.IsDel == false);
            if (info != null)
            {
                return info.ShopID;
            }
            return 0;
        }

        public async Task<string> GetShopIDByshopId(long mallID, long? shopId)
        {
            if (shopId.HasValue)
            {
                var info = await GetAsync(o => o.MallID == mallID && o.ShopID == shopId && o.IsDel == false);
                if (info != null)
                {
                    return info.ThirdPartyCode;
                }
            }
            return "0";
        }


        public async Task<long> GetShopIDByThirdPartyCode(long mallID, string thirdPartyCode, long devId)
        {
            var info = await GetAsync(o => o.MallID == mallID && o.ThirdPartyCode == thirdPartyCode && o.DevID == devId && o.IsDel == false);
            if (info != null)
            {
                return info.ShopID;
            }
            return 0;
        }

        public async Task<Tuple<long, long>> GetShopIDByThirdPartyCode(string thirdPartyCode, List<long> mids)
        {
            var info = await GetAsync(o => mids.Contains(o.MallID) && o.ThirdPartyCode == thirdPartyCode && o.IsDel == false);
            if (info != null)
            {
                return new Tuple<long, long>(info.ShopID, info.MallID);
            }
            return new Tuple<long, long>(0, 0);
        }

        public async Task insertOrUpdateThirdPartyShopCode(ThirdPartyShopCode thirdPartyShop)
        {
            var shop = await GetAsync(o => o.MallID == thirdPartyShop.ShopID && o.ThirdPartyCode == thirdPartyShop.ThirdPartyCode && o.IsDel == false);
            if (shop == null)
            {
                await InsertAsync(thirdPartyShop);
            }
            else
            {
                shop.ShopID = thirdPartyShop.ShopID;
                shop.ThirdPartyCode = thirdPartyShop.ThirdPartyCode;
                shop.DevID = thirdPartyShop.DevID;
                shop.IsDel = thirdPartyShop.IsDel;
                await UpdateOneAsync(s => s.ID == shop.ID, shop);
            }
        }
    }
}
