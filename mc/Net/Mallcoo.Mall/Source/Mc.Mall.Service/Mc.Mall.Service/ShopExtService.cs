using Mc.Mall.Repository;
using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.ContractModel.Shop;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Mall.Service
{
    /// <summary>
    /// 商家扩展-Service
    /// </summary>
    public class ShopExtService
    {

        private static ShopGrouponRepo shopGrouponRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ShopGrouponRepo>();
            }
        }


        /// <summary>
        /// 获取商户中包含哪些团购信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<long>>> GetShopGrouponIDList(GetShopGrouponIDListRequest request)
        {
            var res = new ResponseModel<List<long>>();
            res.Code = 1;
            res.Message = "成功";

            var idList= await shopGrouponRepo.GetShopGrouponIDList(request.MallID, request.ShopID);
            if (idList == null || idList.Count <= 0)
            {
                idList = new List<long>();
            }
            res.Data = idList;

            return res;
        }


    }
}
