using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.FrogPro;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class FrogProController : BaseApiController
    {

        private FrogProService frogProService => new FrogProService();

        #region 核销券码验证
        [HttpPost]
        public async Task<ResponseModel<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CheckVCodeModel>> BatchCheckVCode(CheckVCodeRequest request)
        {
            return await frogProService.BatchCheckVCode(request);
        }

        #endregion


        #region 批量核销 青蛙核销 固定核销人ID 
        [HttpPost]
        public async Task<ResponseModel<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCouponModel>> BatchVerify(BatchVerifyRequest request)
        {
            return await frogProService.BatchVerify(request);

        }

        #endregion



        #region 已核销券明细列表
        [HttpPost]
        public async Task<VerifyDetalListResponse> GetVerifyDetailList(GetUseDetailListRequest request)
        {
            return await frogProService.GetVerifyDetailList(request);
        }

        #endregion


        #region 核销券详情
        [HttpPost]
        public async Task<ResponseModel<VerifyDetailModel>> GetVerifyDetail(GetUseDetailListRequest request)
        {
            return await frogProService.GetVerifyDetail(request);
        }

        #endregion


    }
}
