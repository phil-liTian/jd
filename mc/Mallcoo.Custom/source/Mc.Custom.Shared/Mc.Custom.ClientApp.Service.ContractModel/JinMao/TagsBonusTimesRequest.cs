using System;

namespace Mc.Custom.ClientApp.Service.ContractModel.JinMao
{
    /// <summary>
    /// 
    /// </summary>
    public class TagsBonusTimesRequest
    {
        /// <summary>
        /// 猫ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime TranslateTime { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class TagsBonusTimesRespose : ResponseModel<TagsBonusTimesMax>
    {

    }

    /// <summary>
    /// 
    /// </summary>
    public class TagsBonusTimesMax
    {
        /// <summary>
        /// 积分倍数
        /// </summary>
        public double BonusTimes { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public bool IsOpen { get; set; }
    }
}
