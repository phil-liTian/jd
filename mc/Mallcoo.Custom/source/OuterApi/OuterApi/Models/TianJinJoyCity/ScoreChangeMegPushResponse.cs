using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.TianJinJoyCity
{
    /// <summary>
    /// 天津大悦城--积分变动消息推送Response
    /// </summary>
    public class ScoreChangeMegPushResponse : ResponseModel
    {
        public int code { get; set; }
        public int result_code { get; set; }
        public string timestamp { get; set; }
        public string sign { get; set; }

        public override string GetCode()
        {
            //Code的对应需要重新处理！
            if (code == 0)
            {
                Code = 1;
            }
            return base.GetCode();
        }
    }
}