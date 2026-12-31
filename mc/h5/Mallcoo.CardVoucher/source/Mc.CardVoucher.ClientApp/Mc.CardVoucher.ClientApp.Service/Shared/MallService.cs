using System.Threading.Tasks;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Mall.Model;
using Mc.CardVoucher.ClientApp.Repository.Shared;
using MongoDB.Repository;

namespace Mc.CardVoucher.ClientApp.Service.Shared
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
            get { return RepositoryContainer.Resolve<MallRepo>(); }
        }

        private ShopRepo ShopRepo
        {
            get { return RepositoryContainer.Resolve<ShopRepo>(); }
        }

        /// <summary>
        /// 根据商场ID获取其对应名称
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<string> GetMallNameById(long id)
        {
            var mall = await mallRepo.GetBaseInfoById(id);
            return mall?.Name;
        }


        #region 商场详情
        /// <summary>
        /// 商场详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Mall.Model.GetMallResponse> Get(long mallID)
        {
            Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Mall.Model.GetMallResponse result = new Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Mall.Model.GetMallResponse();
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
        public async Task<string> GetShopNameByID(long mallID, long shopID)
        {
            return await ShopRepo.GetNameByID(mallID, shopID);
        }
        #endregion

        #endregion
    }
}
