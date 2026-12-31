using Mc.Custom.ClientApp.Service.ContractModel.LKF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Mc.Mall.Code;
using Mc.Custom.ClientApp.Service.ContractModel.LYH;
using EmitMapper;
using Mc.Custom.ClientApp.Repository.LYH;
using MongoDB.Repository;

namespace Mc.Custom.ClientApp.Service
{
    public class LYHService
    {
        private static CouponRebateRepo couponRebateRepo => RepositoryContainer.Resolve<CouponRebateRepo>();

        public async Task<CouponRebateResponse> GetCouponRebateConfig(CouponRebateRequest request)
        {
            var result = new CouponRebateResponse();
            var rightData = await couponRebateRepo.GetCouponRebateAsync(request.MallID);
            if (rightData != null)
            {
                var rList = ObjectMapperManager.DefaultInstance.GetMapper<Mc.Custom.Entity.Coupons.HXDCouponRebate, CouponRebateModel>().Map(rightData);
                result.Data = rList;
                result.Code = 1;
            }
            else
            {
                result.Code = 0;
                result.Message = "暂无配置";
            }
            return result;
        }

       
    }
}
