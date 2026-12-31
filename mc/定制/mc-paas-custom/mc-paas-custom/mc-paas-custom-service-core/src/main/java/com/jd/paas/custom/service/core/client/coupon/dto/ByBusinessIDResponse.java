package com.jd.paas.custom.service.core.client.coupon.dto;

import java.util.HashMap;
import java.util.List;

public class ByBusinessIDResponse {
    private HashMap<String, List<ByBusinessID>> getCouponListByBusinessIDsDic;

    public HashMap<String, List<ByBusinessID>> getGetCouponListByBusinessIDsDic() {
        return getCouponListByBusinessIDsDic;
    }

    public void setGetCouponListByBusinessIDsDic(HashMap<String, List<ByBusinessID>> getCouponListByBusinessIDsDic) {
        this.getCouponListByBusinessIDsDic = getCouponListByBusinessIDsDic;
    }

    public static class ByBusinessID {

        private Long cVIID;
        private Long couponRuleID;
        private Long couponID;
        private String name;
        private String vCode;
        private Integer type;
        private Integer useState;
        private Integer state;
        private Integer showType;
        private String codeUrl;
        private String validityPeriodDesc;
        private String enableTime;
        private String overdueTime;

        public Long getcVIID() {
            return cVIID;
        }

        public void setcVIID(Long cVIID) {
            this.cVIID = cVIID;
        }

        public Long getCouponRuleID() {
            return couponRuleID;
        }

        public void setCouponRuleID(Long couponRuleID) {
            this.couponRuleID = couponRuleID;
        }

        public Long getCouponID() {
            return couponID;
        }

        public void setCouponID(Long couponID) {
            this.couponID = couponID;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getvCode() {
            return vCode;
        }

        public void setvCode(String vCode) {
            this.vCode = vCode;
        }

        public Integer getType() {
            return type;
        }

        public void setType(Integer type) {
            this.type = type;
        }

        public Integer getUseState() {
            return useState;
        }

        public void setUseState(Integer useState) {
            this.useState = useState;
        }

        public Integer getState() {
            return state;
        }

        public void setState(Integer state) {
            this.state = state;
        }

        public Integer getShowType() {
            return showType;
        }

        public void setShowType(Integer showType) {
            this.showType = showType;
        }

        public String getCodeUrl() {
            return codeUrl;
        }

        public void setCodeUrl(String codeUrl) {
            this.codeUrl = codeUrl;
        }

        public String getValidityPeriodDesc() {
            return validityPeriodDesc;
        }

        public void setValidityPeriodDesc(String validityPeriodDesc) {
            this.validityPeriodDesc = validityPeriodDesc;
        }

        public String getEnableTime() {
            return enableTime;
        }

        public void setEnableTime(String enableTime) {
            this.enableTime = enableTime;
        }

        public String getOverdueTime() {
            return overdueTime;
        }

        public void setOverdueTime(String overdueTime) {
            this.overdueTime = overdueTime;
        }
    }
}
