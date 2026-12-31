using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.JoyCity
{
    /// <summary>
    /// 大悦城悦云配置
    /// </summary>
    public class JoyCityYueYunAPIConfig
    {
        /// <summary>
        /// 猫酷MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 大悦城悦云MallID
        /// </summary>
        public string JoyCityMallID { get; set; }
        /// <summary>
        /// 大悦城悦云AppSecret
        /// </summary>
        public string AppSecret { get; set; }
        /// <summary>
        /// ScoreChangeInform不传递TransID
        /// </summary>
        public bool ScoreChangeInformNoTransID { get; set; }
        /// <summary>
        /// 支持退券
        /// </summary>
        public bool ScoreChangeInformCancelCoupon { get; set; }
    }
}