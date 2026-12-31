using System.Threading.Tasks;
using Mc.PayCenter.Entity.OpenPlatformExt;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IThirdPartyShopCodeRepository:IMongoRepository<ThirdPartyShopCode,long>
    {
        /// <summary>
        /// 根据外部门店号获取猫酷门店编号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="thirdId"></param>
        /// <param name="shopcode"></param>
        /// <param name="isinline"></param>
        /// <returns></returns>
        Task<long> GetByThirdPartyCode(long mallId, string thirdId, string shopcode, bool isinline);
    }
}
