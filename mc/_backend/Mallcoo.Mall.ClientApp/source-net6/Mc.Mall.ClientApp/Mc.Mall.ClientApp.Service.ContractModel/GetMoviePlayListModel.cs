using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 排片计划（某天某电影） 
    /// </summary>
    public class GetMoviePlayList
    {
        
    }

    public class GetMoviePlayListRequest : RequestModel
    {
        public long MallID { get; set; }

        public long ShopID { get; set; }

        /// <summary>
        /// 配置的影院ID（每个商户只有一个）
        /// </summary>
        public string CinemaID { get; set; }

        /// <summary>
        /// 选择的影片ID
        /// </summary>
        public string FilmId { get; set; }

        /// <summary>
        /// 时间类别（今天|1，明天|2，后台|3）
        /// </summary>
        public int TimeType { get; set; }
        
    }
}
