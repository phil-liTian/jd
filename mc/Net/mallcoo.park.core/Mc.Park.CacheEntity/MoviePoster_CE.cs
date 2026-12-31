using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.CacheEntity
{
    /// <summary>
    /// 影院电影海报缓存实体
    /// </summary>
    public class MoviePoster_CE
    {

        /// <summary>
        /// 影片ID
        /// </summary>
        public string FilmId { get; set; }

        /// <summary>
        /// 影片名称
        /// </summary>
        public string FilmName { get; set; }

        /// <summary>
        /// 影片类型(2D/3D等)
        /// </summary>
        public string Dimensional { get; set; }

        /// <summary>
        /// 时长(分钟)
        /// </summary>
        public string Duration { get; set; }

        /// <summary>
        /// 语言
        /// </summary>
        public string Language { get; set; }

        /// <summary>
        /// 海报
        /// </summary>
        public string Picture { get; set; }

        /// <summary>
        /// redis KEY
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetKey(string key)
        {
            return string.Format("{0}{1}", Mc.CacheEntity.Util.Prefix_MoviePoster, key);
        }
    }

    /// <summary>
    /// 影片排片
    /// </summary>
    public class MoviePlan_CE
    {
        /// <summary>
        /// 场次编号
        /// </summary>
        public string ShowId { get; set; }
        /// <summary>
        /// 影院编号
        /// </summary>
        public string CinemaId { get; set; }
        /// <summary>
        /// 影院名称
        /// </summary>
        public string CinemaName { get; set; }
        /// <summary>
        /// 影厅编号
        /// </summary>
        public string HallId { get; set; }
        /// <summary>
        /// 影厅名称
        /// </summary>
        public string HallName { get; set; }
        /// <summary>
        /// 影片编号
        /// </summary>
        public string FilmId { get; set; }
        /// <summary>
        /// 影片名称
        /// </summary>
        public string FilmName { get; set; }
        /// <summary>
        /// 放映日期 2014-07-01
        /// </summary>
        public string ShowDate { get; set; }
        /// <summary>
        /// 放映时间  930 为 9:30；1200 为 12:00
        /// </summary>
        public string FShowTime { get; set; }
        /// <summary>
        /// 放映时间203 1200
        /// </summary>
        public string ShowTime { get; set; }
        /// <summary>
        /// 标准价格
        /// </summary>
        public string StaPrice { get; set; }
        /// <summary>
        /// 用户价格 [用户价格 = 影院底价 + 朋务费]
        /// </summary>
        public string UserPrice { get; set; }
        /// <summary>
        /// 影院底价 可用于价格验证，规避影院调价
        /// </summary>
        public string MerPrice { get; set; }
        /// <summary>
        /// 朋务费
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

        /// <summary>
        /// redis KEY
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetKey(string key)
        {
            return string.Format("{0}{1}", Mc.CacheEntity.Util.Prefix_MoviePlan, key);
        }
    }
}
