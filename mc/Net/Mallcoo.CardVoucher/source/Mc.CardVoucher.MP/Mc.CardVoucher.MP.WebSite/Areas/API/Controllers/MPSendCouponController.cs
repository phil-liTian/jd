using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon;
using Mc.CardVoucher.Enum;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Areas.API.Controllers
{
    public class MPSendCouponController : BaseController
    {

        #region 保存数据
        /// <summary>
        /// 保存后台发券信息
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse> SaveMPPutInCoupon(SaveMPSendCouponParam param)
        {
            var result = new MPResponse();
            #region 入参判断
            if (param == null || string.IsNullOrEmpty(param.Title) || param.UserInfoList==null || param.UserInfoList.Count<1 || param.CouponInfoList==null || param.CouponInfoList.Count<1)
            {
                result.Code = Enum.Code.ParameterError;
                result.Message=Enum.Code.ParameterError.Description();
                return result;
            }
            
            #region 修改或删除的数据中投放ID是否存在
            var modifyOrDelCouponList = param.CouponInfoList.FindAll(x => x.IsNewAdd == false);
            if(modifyOrDelCouponList!=null && modifyOrDelCouponList.Count > 0)
            {
                var findEn = modifyOrDelCouponList.Find(x => x.PICMID < 1);
                if(findEn!=null)
                {
                    result.Code = Enum.Code.ParameterError;
                    result.Message = string.Format("修改或删除的投放ID等于0[{0}]",findEn.CVRID) ;
                    return result;
                }
            }
            #endregion 

            #endregion

            return result;
        }

        #endregion 

    }
}