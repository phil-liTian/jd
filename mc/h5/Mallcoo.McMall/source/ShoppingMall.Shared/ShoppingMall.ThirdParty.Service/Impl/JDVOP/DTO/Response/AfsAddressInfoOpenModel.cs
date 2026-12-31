using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    public class AfsAddressInfoOpenModel
    {
        /// <summary>
        /// 售后收货人
        /// </summary>
        public string afterServiceReceiver { get; set; }

        /// <summary>
        /// 售后收货人电话
        /// </summary>

        public string afterServiceTel { get; set; }

        /// <summary>
        /// 售后地址描述
        /// </summary>
        public string afterServiceAddress { get; set; }

        /// <summary>
        /// 售后收货人手机号
        /// </summary>
        public string afterServicePhone { get; set; }
    }
}
