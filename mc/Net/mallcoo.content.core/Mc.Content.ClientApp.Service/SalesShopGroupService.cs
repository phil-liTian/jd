using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmitMapper;
using Mc.Content.ClientApp.Repository;
using Mc.Content.ClientApp.Repository.Sales;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity;
using Mc.Content.Entity.Sales;

namespace Mc.Content.ClientApp.Service
{
    public class SalesShopGroupService
    {
        #region 实例化
        private SalesShopGroupService() { }
        private static Lazy<SalesShopGroupService> salesShop => new Lazy<SalesShopGroupService>(() => new SalesShopGroupService());

        /// <summary>
        /// 商户组别
        /// </summary>
        private static SalesShopGroupRepo salesShopGroupRepo => RepositoryContainer.Resolve<SalesShopGroupRepo>();
        /// <summary>
        /// 商场配置
        /// </summary>
        private static SPMallConfigRepo mallConfigRepo => RepositoryContainer.Resolve<SPMallConfigRepo>();

        public static SalesShopGroupService GetInstance
        {
            get { return salesShop.Value; }
        }
        #endregion

        /// <summary>
        /// 获取商户组别列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<SalesShopGroupResponse>>> GetSalesShopGroupListAsync(long mallID)
        {
            var result = new List<SalesShopGroupResponse>();
            var mallConfig = await mallConfigRepo.GetByMallId(mallID);
            if (mallConfig!=null  && mallConfig.IsSalesShopGroup) {
                var list = await salesShopGroupRepo.GetSalesShopGroupListAsync(mallID);
                result = ObjectMapperManager.DefaultInstance.GetMapper<List<SalesShopGroup>, List<SalesShopGroupResponse>>().Map(list);
            }

            return new ResponseModel<List<SalesShopGroupResponse>> { Data = result };
        }
    }
}
