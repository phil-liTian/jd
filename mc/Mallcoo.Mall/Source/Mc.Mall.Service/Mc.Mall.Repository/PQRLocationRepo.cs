using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository
{
    /// <summary>
    /// 带参二维码-投放点
    /// </summary>
    public class PQRLocationRepo : MallSPBaseRepository_Mongo<PQRLocation, long>
    {
        public async Task<bool> UpdateLocation(long mallID, long locationId, string location)
        {
            await UpdateOneAsync(t =>t.MallID == mallID && t.ID==locationId, Update.Set(x => x.Location, location));

            return true;
        }

        public async Task<bool> UpdateShopID(string sceneid, string location,long shopId)
        {
            await UpdateOneAsync(t => t.SceneID== sceneid && t.Location == location, Update.Set(x => x.ShopID, shopId));

            return true;
        }
    }
}
