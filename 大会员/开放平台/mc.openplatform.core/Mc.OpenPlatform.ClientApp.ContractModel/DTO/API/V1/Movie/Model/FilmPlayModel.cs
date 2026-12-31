using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Movie.Model
{
    public class FilmPlayModel
    {
        /// <summary>
        /// 影院编号
        /// </summary>
        //public string CinemaID { get; set; }

        /// <summary>
        /// 影院名称
        /// </summary>
        //public string CinemaName { get; set; }


        /// <summary>
        /// 场次编号
        /// </summary>
        public string ShowID { get; set; }

        /// <summary>
        /// 放映日期 2014-07-01
        /// </summary>
        public string ShowDate { get; set; }

        /// <summary>
        /// 放映时间  930 为 9:30；1200 为 12:00
        /// </summary>
        public string ShowTime { get; set; }


        /// <summary>
        /// 影厅编号
        /// </summary>
        public string HallID { get; set; }

        /// <summary>
        /// 影厅名称
        /// </summary>
        public string HallName { get; set; }


        /// <summary>
        /// 影片编号
        /// </summary>
        public string FilmID { get; set; }

        /// <summary>
        /// 影片名称
        /// </summary>
        public string FilmName { get; set; }

        /// <summary>
        /// 海报
        /// </summary>
        public string Picture { get; set; }

        /// <summary>
        /// 标准价格
        /// </summary>
        public string StaPrice { get; set; }

        /// <summary>
        /// 用户价格 [用户价格 = 影院底价 + 服务费]
        /// </summary>
        public string UserPrice { get; set; }

        /// <summary>
        /// 影院底价 可用于价格验证，规避影院调价
        /// </summary>
        //public string MerPrice { get; set; }

        /// <summary>
        /// 服务费
        /// </summary>
        public string FeePrice { get; set; }

        /// <summary>
        /// 影片语言 如：国语
        /// </summary>
        public string Language { get; set; }

        /// <summary>
        /// 片长 如：118，为 118 分钟 
        /// </summary>
        public string Duration { get; set; }

        /// <summary>
        /// 影片维度 2D、 3D 、 4D 
        /// </summary>
        public string Dimensional { get; set; }

        
    }
}
