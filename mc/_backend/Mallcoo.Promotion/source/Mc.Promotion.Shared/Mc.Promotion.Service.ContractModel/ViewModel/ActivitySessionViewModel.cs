using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Mc.Promotion.Service.ContractModel.ViewModel
{
   public  class ActivitySessionViewModel
    {


        public long ID { get; set; }

        public string FlagID { get; set; }

        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 所在商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 活动id
        /// </summary>
        public long PromotionID { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string PromotionName { get; set; }

        /// <summary>
        /// 场次时间
        /// </summary>
        public DateTime SessionStartDate { get; set; }


        /// <summary>
        /// 场次开始时间
        /// </summary>
        public DateTime SessionStartTime { get; set; }

        /// <summary>
        /// 场次结束时间
        /// </summary>
        public DateTime SessionEndTime { get; set; }

        /// <summary>
        /// 入场开始时间
        /// </summary>
        public DateTime EnterStartTime { get; set; }
        /// <summary>
        /// 入场结束时间
        /// </summary>
        public DateTime EnterEndTime { get; set; }

        /// <summary>
        /// 总名额
        /// </summary>
        public int TotalCount { get; set; }
        /// <summary>
        /// 剩余名额
        /// </summary>
        public int RemainCount { get; set; }


        public string SessionStatStr { get; set; }
        public string SessionEndStr { get; set; }

        public string EnterStartStr { get; set; }
        public string EnterEndStr { get; set; }

        public string SessionStartDateStr { get {
                return SessionStartDate.ToString("yyyy-MM-dd");
            } }

        public string SessionTxt { get {
                return SessionStartTime.ToString("HH:mm") + "到" + SessionEndTime.ToString("HH:mm");
            } }

        public string Enter { get {
                return EnterStartTime.ToString("HH:mm") + "到" + EnterEndTime.ToString("HH:mm");
            } }

    }
}
