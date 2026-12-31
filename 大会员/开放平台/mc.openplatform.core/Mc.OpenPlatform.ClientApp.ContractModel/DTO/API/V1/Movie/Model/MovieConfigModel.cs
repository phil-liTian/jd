using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Movie.Model
{
    public class MovieConfigModel
    {
        /// <summary>
        /// 商家ID
        /// </summary>
        public long McShopID { get; set; }

        /// <summary>
        /// 合作商影院编号
        /// </summary>
        public string CinemaID { get; set; }


        /// <summary>
        /// 是否开通第三方API
        /// </summary>
        public bool EnableThirdPartyAPI { get; set; }

        /// <summary>
        /// 是否开通售票功能
        /// </summary>
        public bool EnableSellTicket { get; set; }





    }
}
