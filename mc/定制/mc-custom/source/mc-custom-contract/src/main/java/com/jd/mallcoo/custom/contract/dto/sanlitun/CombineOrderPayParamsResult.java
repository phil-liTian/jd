package com.jd.mallcoo.custom.contract.dto.sanlitun;

import lombok.Data;

/**
 * @author jiangzhiwei15
 */
public class CombineOrderPayParamsResult {
    /**
     * 电商收付通支付相关参数
     */
    private WxParamsNew WxParamsNew ;

    public CombineOrderPayParamsResult.WxParamsNew getWxParamsNew() {
        return WxParamsNew;
    }

    public void setWxParamsNew(CombineOrderPayParamsResult.WxParamsNew wxParamsNew) {
        WxParamsNew = wxParamsNew;
    }

    public static  class WxParamsNew{
        /// <summary>
        /// 电商收付通支付要素
        /// </summary>
        private String appId ;

        /// <summary>
        /// 电商收付通支付要素
        /// </summary>
        private String timeStamp;

        /// <summary>
        /// 电商收付通支付要素
        /// </summary>
        private String nonceStr ;

        /// <summary>
        /// 电商收付通支付要素
        /// </summary>
        private String ppackage;

        /// <summary>
        /// 电商收付通支付要素
        /// </summary>
        private String signType ;

        /// <summary>
        /// 电商收付通支付要素
        /// </summary>
        private String paySign ;

        public String getAppId() {
            return appId;
        }

        public void setAppId(String appId) {
            this.appId = appId;
        }

        public String getTimeStamp() {
            return timeStamp;
        }

        public void setTimeStamp(String timeStamp) {
            this.timeStamp = timeStamp;
        }

        public String getNonceStr() {
            return nonceStr;
        }

        public void setNonceStr(String nonceStr) {
            this.nonceStr = nonceStr;
        }

        public String getPpackage() {
            return ppackage;
        }

        public void setPpackage(String ppackage) {
            this.ppackage = ppackage;
        }

        public String getSignType() {
            return signType;
        }

        public void setSignType(String signType) {
            this.signType = signType;
        }

        public String getPaySign() {
            return paySign;
        }

        public void setPaySign(String paySign) {
            this.paySign = paySign;
        }
    }
}
