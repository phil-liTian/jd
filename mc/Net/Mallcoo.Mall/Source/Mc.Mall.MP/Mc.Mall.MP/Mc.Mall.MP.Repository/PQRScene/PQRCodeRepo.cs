using Mc.Mall.Entity;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 
    /// </summary>
    public class PQRCodeRepo : MallSPBaseRepository_Mongo<PQRCode, string>
    {
        /// <summary>
        /// 获取带参二维码
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PQRCode> GetByLocationID(long mallId, long locationId)
        {
            var model = await GetAsync(o => o.MallID == mallId && o.LocationID == locationId);

            return model;
        }
    }
}
