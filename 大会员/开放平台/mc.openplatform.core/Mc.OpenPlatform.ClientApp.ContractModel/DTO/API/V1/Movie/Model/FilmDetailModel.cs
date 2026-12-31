using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Movie.Model
{
    public class FilmDetailModel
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
        /// 图片
        /// </summary>
        public string Picture { get; set; }

        /// <summary>
        /// 英文名称
        /// </summary>
        public string EnglishName { get; set; }

        /// <summary>
        /// 影片语言
        /// </summary>
        public string Language { get; set; }
        /// <summary>
        /// 片长
        /// </summary>
        public string Duration { get; set; }

        /// <summary>
        /// 影片维度
        /// </summary>
        public string Dimensional { get; set; }

        /// <summary>
        /// 国家/地区
        /// </summary>
        public string Country { get; set; }

        /// <summary>
        /// 导演
        /// </summary>
        public string Director { get; set; }

        /// <summary>
        /// 主演
        /// </summary>
        public string Actor { get; set; }

        /// <summary>
        /// 上映日期
        /// </summary>
        public string OpeningDate { get; set; }

        /// <summary>
        ///  影片类型
        /// </summary>
        public string Catalog { get; set; }

        /// <summary>
        /// 电影描述
        /// </summary>
        public string Description { get; set; }

    }
}
