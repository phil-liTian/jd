package com.jd.mallcoo.custom.core.client.thirdapi.response;

public class ReturnConsumeModel {
    /// <summary>
    /// 错误代码 0：成功
    /// </summary>
    public int Code;

    /// <summary>
    /// 错误信息
    /// </summary>
    public String ErrMsg;

    /// <summary>
    /// 返回结果
    /// </summary>
    public ReturnConsumeResult result;

    /// <summary>
    /// 返回结果
    /// </summary>
    public static class ReturnConsumeResult
    {
        /// <summary>
        /// 当前处理的退单ID
        /// </summary>
        public String CurrentReturnID;

        /// <summary>
        /// 积分差值
        /// </summary>
        public String BonusDifference;

        /// <summary>
        /// 实际扣除积分
        /// </summary>
        public String RealBonus;

        /// <summary>
        /// 整单异步处理状态
        /// </summary>
        public int SyncState;

        /// <summary>
        ///  单据异常提示
        /// </summary>
        public String ErrMsg;

        /// <summary>
        /// 积分异步处理状态
        /// </summary>
        public int BonusSyncState;

        /// <summary>
        /// 退积分异常提示 
        /// </summary>
        public String BonusErrMsg;

        /// <summary>
        /// 会员卡当前卡等级ID
        /// </summary>
        public String CardTypeID;

        /// <summary>
        /// 扣除消费积分(应扣积分)
        /// </summary>
        public double ComsumeBonus;
    }
}
