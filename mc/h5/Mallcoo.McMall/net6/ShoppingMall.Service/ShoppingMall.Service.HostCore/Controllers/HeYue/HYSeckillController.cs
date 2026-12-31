using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.HeYue.Request;
using ShoppingMall.ContractModel.HeYue.Response;

namespace ShoppingMall.Service.HostCore.Controllers.HeYue
{
    /// <summary>
    /// 和悦 定制接口
    /// </summary>
    [Route("heyue/seckill")]
    public class HYSeckillController : BaseApiController
    {

        /// <summary>
        /// 获取秒杀下拉数据接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("select/get")]
        public ResponseModel<List<GetHYSeckillSelectModel>> GetSeckillForSelect(GetHYSeckillSelectRequest request) {
            return SeckillService.GetInstance.GetSeckillForSelect(request);
        }


        /// <summary>
        /// 获取详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("detail/get")]
        public ResponseModel<GetHYSeckillDetailModel> GetDetail(GetHYSeckillDetailRequest request) {
            return SeckillService.GetInstance.GetDetail(request);
        }

    }
}
