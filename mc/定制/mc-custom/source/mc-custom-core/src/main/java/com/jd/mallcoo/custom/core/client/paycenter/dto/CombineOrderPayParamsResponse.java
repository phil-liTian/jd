package com.jd.mallcoo.custom.core.client.paycenter.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.dto.sanlitun.CombineOrderPayParamsResult;
import lombok.Data;

/**
 * @author jiangzhiwei15
 */
public class CombineOrderPayParamsResponse {
    /**
     * 电商付费通支付相关参数
     */
    private WxParamsNew WxParamsNew ;

    public WxParamsNew getWxParamsNew() {
        return WxParamsNew;
    }

    public void setWxParamsNew(WxParamsNew wxParamsNew) {
        WxParamsNew = wxParamsNew;
    }

    public static  class WxParamsNew{
        /// <summary>
        ///
        /// </summary>
        private String appId ;

        /// <summary>
        ///
        /// </summary>
        private String timeStamp;

        /// <summary>
        ///
        /// </summary>
        private String nonceStr ;

        /// <summary>
        ///
        /// </summary>
        @JsonProperty("package")
        private String ppackage;

        /// <summary>
        ///
        /// </summary>
        private String signType ;

        /// <summary>
        ///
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
