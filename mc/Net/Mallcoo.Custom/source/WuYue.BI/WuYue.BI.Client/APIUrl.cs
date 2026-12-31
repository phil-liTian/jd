using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.Client
{
    internal class APIUrl
    {
        /// <summary>
        /// 车场空车位、当日车流量
        /// </summary>
        internal const string Traffic = "Park/Traffic";

        /// <summary>
        /// 进出场明细
        /// </summary>
        internal const string EntryAndExit = "Park/EntryAndExit";

        /// <summary>
        /// 车牌号修改
        /// </summary>
        internal const string CarNoCorrect = "Park/CarNoCorrect";


        /// <summary>
        /// 异常放行
        /// </summary>
        internal const string AbnormalRelease = "Park/AbnormalRelease";

        /// <summary>
        /// 查询车场车位、车流信息
        /// </summary>
        internal const string GetTraffic = "Park/GetTraffic";
    }
}
