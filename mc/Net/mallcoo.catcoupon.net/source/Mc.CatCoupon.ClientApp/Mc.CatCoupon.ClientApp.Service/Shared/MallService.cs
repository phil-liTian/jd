using Mc.CatCoupon.ClientApp.ContractModel.DTO;
using Mc.CatCoupon.ClientApp.Repository.Shared;
using Mc.CatCoupon.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.CatCoupon.ClientApp.Service.Service.Shared
{
    /// <summary>
    /// 商场
    /// </summary>
    public class MallService
    {
        /// <summary>
        /// 商场信息-异步仓储
        /// </summary>
        private MallRepo mallRepo
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<MallRepo>(); }
        }

        private ShopRepo ShopRepo
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<ShopRepo>(); }
        }


        #region 商场详情
        /// <summary>
        /// 商场详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<Mc.CatCoupon.ClientApp.ContractModel.DTO.GetMallResponse> Get(long mallID)
        {
            Mc.CatCoupon.ClientApp.ContractModel.DTO.GetMallResponse result = new Mc.CatCoupon.ClientApp.ContractModel.DTO.GetMallResponse();
            var item = await mallRepo.GetAsync(x => x.ID == mallID && x.Status == Mc.Mall.Enum.Status.Normal);
            if (item != null)
            {
                result.Data = GetData(item);
            }
            return result;
        }
        #endregion

        private MallModel GetData(Mc.Mall.Entity.Mall mall)
        {
            return new MallModel()
            {
                ID = mall.ID,
                Name = mall.Name,
                Address = mall.Address,
                City = mall.City,
                District = mall.District,
                ENName = mall.ENName,
                Telphone = mall.Telphone,
                Desc = mall.Desc,
                Logo = mall.Logo,
                Photo = mall.Photo
            };
        }

        #region 商户

        #region 根据ID获取对应的商户名称
        /// <summary>
        /// 根据ID获取对应的商户名称
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public async Task<string> GetShopNameByID(long mallID,long shopID)
        {
            return await ShopRepo.GetNameByID(mallID, shopID);
        }
        #endregion

        #endregion
    }
}
