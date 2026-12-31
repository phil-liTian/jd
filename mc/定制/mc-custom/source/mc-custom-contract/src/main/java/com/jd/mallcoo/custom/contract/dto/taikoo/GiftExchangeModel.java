package com.jd.mallcoo.custom.contract.dto.taikoo;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/1/14 10:10
 * @Desc 兑换返回券信息
 */
public class GiftExchangeModel {
    /**
     * 业务id
     */
    private String businessId;

    /**
     * 券码
     */
    private List<SendCouponModel> sendCouponList;


    public static  class SendCouponModel{
        /**
         * 券规则id
         */
        private long couponRuleId;

        /**
         * 券规则编码
         */
        private String couponRuleNo;

        /**
         * 券名称
         */
        private String couponName;

        /**
         * 有效期开始时间
         */
        private LocalDateTime enableTime;

        /**
         * 有效期截至时间
         */
        private LocalDateTime overdueTime;

        /**
         * 券码
         */
        private List<String> vCodes;

        public long getCouponRuleId() {
            return couponRuleId;
        }

        public void setCouponRuleId(long couponRuleId) {
            this.couponRuleId = couponRuleId;
        }

        public String getCouponRuleNo() {
            return couponRuleNo;
        }

        public void setCouponRuleNo(String couponRuleNo) {
            this.couponRuleNo = couponRuleNo;
        }

        public String getCouponName() {
            return couponName;
        }

        public void setCouponName(String couponName) {
            this.couponName = couponName;
        }

        public LocalDateTime getEnableTime() {
            return enableTime;
        }

        public void setEnableTime(LocalDateTime enableTime) {
            this.enableTime = enableTime;
        }

        public LocalDateTime getOverdueTime() {
            return overdueTime;
        }

        public void setOverdueTime(LocalDateTime overdueTime) {
            this.overdueTime = overdueTime;
        }

        public List<String> getvCodes() {
            return vCodes;
        }

        public void setvCodes(List<String> vCodes) {
            this.vCodes = vCodes;
        }
    }


    public String getBusinessId() {
        return businessId;
    }

    public void setBusinessId(String businessId) {
        this.businessId = businessId;
    }

    public List<SendCouponModel> getSendCouponList() {
        return sendCouponList;
    }

    public void setSendCouponList(List<SendCouponModel> sendCouponList) {
        this.sendCouponList = sendCouponList;
    }
}
