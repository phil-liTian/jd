using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Movie.Param
{
    /// <summary>
    /// 
    /// </summary>
    public class GetFilmDetailParam : BaseParam
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long McShopID { get; set; }

        /// <summary>
        /// 影片ID
        /// </summary>
        public string FilmID { get; set; }

    }
}
