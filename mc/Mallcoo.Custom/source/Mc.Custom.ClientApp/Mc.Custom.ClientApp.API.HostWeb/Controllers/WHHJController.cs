using Mc.Content.Service.Code;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Repository.FYZHLS;
using Mc.Custom.ClientApp.Repository.WHHJ;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.FYZHLS;
using Mc.Custom.ClientApp.Service.ContractModel.WHHJ;
using Mc.Custom.ClientApp.Service.Gather;
using Mc.Custom.Entity.WHHJ;
using Mc.MallCardHelper;
using Mc.OpenPlatform.ClientApp.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 武汉荟聚
    /// </summary>
    public class WHHJController : BaseApiController
    {
        private static WHHJShopRepo _WHHJShopRepo => RepositoryContainer.Resolve<WHHJShopRepo>();
        /// <summary>
        ///
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<WHHJShopResponse> GetGoodsPic(WHHJShopRequest request)
        {
            var fitler = WHHJShopRepo.Filter.Where(d => d.MallID == request.MallID && d.IsDel == false);
            if (request.IsPopular.HasValue && request.IsPopular.Value)
                fitler = WHHJShopRepo.Filter.And(fitler, WHHJShopRepo.Filter.Where(d => d.IsPopular == true));
            if (request.ShopID > 0)
                fitler = WHHJShopRepo.Filter.And(fitler, WHHJShopRepo.Filter.Where(d => d.ShopID == request.ShopID));
            var result = await _WHHJShopRepo.GetAsync(fitler);
            if (result == null)
                return new WHHJShopResponse { Code = ClientCode.Fail.GetValue(), Message = "未配置该商户" };
            var model = Mc.Util.ModelConverter.ConvertObject<WHHJShop, WHHJShopModel>(result);
            return new WHHJShopResponse { Code = ClientCode.Success.GetValue(), Data = model };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<WHHJShopsResponse> GetPopularShops(WHHJShopRequest request)
        {
            var fitler = WHHJShopRepo.Filter.Where(d => d.MallID == request.MallID && d.IsDel == false && d.IsPopular == true);
            var sort = WHHJShopRepo.Sort.Descending(d => d.Rank);
            var result = await _WHHJShopRepo.GetListAsync(fitler, sort: sort);
            if (result != null)
            {
                foreach (var item in result)
                {
                    var shop = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest
                    {
                        MallID = item.MallID,
                        ShopID = item.ShopID,
                    });
                    if (shop.Code == 1 && shop.Data != null)
                    {
                        item.FloorID = shop.Data.FloorID;
                        item.FloorName = shop.Data.FloorName;
                    }
                }

            }
            var model = Mc.Util.ModelConverter.ConvertObject<List<WHHJShop>, List<WHHJShopModel>>(result);
            return new WHHJShopsResponse { Code = ClientCode.Success.GetValue(), Data = model };
        }

        private GatherService _GatherService => new GatherService();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<WHHJShopResponse> GetGatherShop(GatherShopRequest request)
        {
            return await _GatherService.GetGatherShop(request);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel InsertGatherShop(InertGatherShopRequest request)
        {
            new Task(async () => await _GatherService.InsertGatherShop(request)).Start();
            return new ResponseModel();
        }
    }
}
