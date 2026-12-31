using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Movie.Model
{
    public class FilmModel
    {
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
