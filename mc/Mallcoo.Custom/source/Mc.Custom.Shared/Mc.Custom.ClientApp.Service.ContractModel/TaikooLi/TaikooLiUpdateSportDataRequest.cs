using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TaikooLi
{
    /// <summary>
    /// 
    /// </summary>
    public class TaikooLiUpdateSportDataRequest : BaseRequest
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 当日跑步总里程（单位：米 ）
        /// </summary>
        public int Distance { get; set; }
        /// <summary>
        /// 历史跑步总里程（单位：米 ）
        /// </summary>
        public int TotalDistance { get; set; }
        /// <summary>
        /// 当日总运动时长 （单位：秒 ）
        /// </summary>
        public int SportTime { get; set; }
        /// <summary>
        /// 当日平均配速 （单位：秒 ）
        /// </summary>
        public int AveragePace { get; set; }
        /// <summary>
        /// 当日总能量消耗 （单位：千卡）
        /// </summary>
        public double Energy { get; set; }
        /// <summary>
        /// 历史总能量消耗 （单位：千卡）
        /// </summary>
        public double TotalEnergy { get; set; }
        /// <summary>
        /// 运动日期（运动数据产生的日期时间）
        /// </summary>
        public string SportsDate { get; set; }
        /// <summary>
        /// 运动标签（周运动统计）
        /// </summary>
        public string MotionLabel { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"MallID:{MallID},Mobile:{Mobile}";
        }

    }
}
