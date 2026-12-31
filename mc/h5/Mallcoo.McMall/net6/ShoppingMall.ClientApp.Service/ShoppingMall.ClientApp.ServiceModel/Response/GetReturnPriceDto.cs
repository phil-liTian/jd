using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{
    /// <summary>
    /// 获取退款金额
    /// </summary>
    public class GetReturnPriceDto
    {
        public GetReturnPriceDto()
        {
        }

        public GetReturnPriceDto(decimal returnPrice, decimal returnPoints, int backQty)
        {
            ReturnPrice = returnPrice;
            ReturnPoints = returnPoints;
            BackQty = backQty;
        }



        /// <summary>
        /// 退金额
        /// </summary>
        public decimal ReturnPrice { get; set; }

        /// <summary>
        /// 退积分
        /// </summary>
        public decimal ReturnPoints { get; set; }

        /// <summary>
        /// 退款数量
        /// </summary>
        public int BackQty { get; set; }


    }
}
