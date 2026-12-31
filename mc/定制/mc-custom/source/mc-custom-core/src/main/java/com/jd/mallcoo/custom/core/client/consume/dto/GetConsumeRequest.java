package com.jd.mallcoo.custom.core.client.consume.dto;

import java.time.LocalDateTime;

public class GetConsumeRequest {
    public SerialNumberStrongModel SerialNumberStrong;
    public SerialNumberWeakModel SerialNumberWeak;
    public static class SerialNumberStrongModel
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public Long MallID ;
        /// <summary>
        /// 商户ID【选填】
        /// </summary>
        public Long ShopID ;
        /// <summary>
        /// 第三方商户编号【选填】
        /// </summary>
        public String ShopCode ;
        /// <summary>
        /// 交易单号【必填】
        /// </summary>
        public String TradeNo ;
    }
    public static class SerialNumberWeakModel
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public Long MallID ;
        /// <summary>
        /// 商户ID【选填】
        /// </summary>
        public Long ShopID ;
        /// <summary>
        /// 第三方商户编号【选填】
        /// </summary>
        public String ShopCode ;
        /// <summary>
        /// 消费金额【必填】
        /// </summary>
        public double Amount ;
        /// <summary>
        /// 交易时间【必填】
        /// </summary>
        public LocalDateTime TradeTime ;
        /// <summary>
        ///设备ID【选填】
        /// </summary>
        public String DeviceID ;
        /// <summary>
        /// 交易流水号
        /// </summary>
        public String TradeSerialNo ;
    }
}
