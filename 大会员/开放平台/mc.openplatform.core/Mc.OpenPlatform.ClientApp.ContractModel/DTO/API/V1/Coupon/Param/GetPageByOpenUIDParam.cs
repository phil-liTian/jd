using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 通过OpenUserID查询用户所有券列表 入参
    /// </summary>
    public class GetPageByOpenUIDParam : BaseParam
    {
        /// <summary>
        /// 用户id（即openUID，必填）
        /// </summary>
        public string OpenUserID { get; set; }

        /// <summary>
        /// 券类型【选填（不填则默认传全部）】
        /// </summary>
        public int CouponType { get; set; }

        /// <summary>
        /// 券使用状态【选填（不填则默认为待使用）】
        /// 3：待使用，2：已过期，1：已使用，5：已作废，0：全部）（备注：筛选券状态为正常，领取状态为已领取的券）
        /// </summary>
        public int UseState { get; set; }

        /// <summary>
        /// 查询小于XX券ID的数据【必填】（首页则填写0）【分页查询这里传入的是上次请求返回结果中最小的那个券ID即可】
        /// </summary>
        public long MinID { get; set; }

        /// <summary>
        /// 每页查询数量【选填（不传默认10条）】
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public GetPageByOpenUIDParam()
        {
            //0表示查询全部
            CouponType = 0;
            UseState = 3;
            PageSize = 10;
        }
    }
}
