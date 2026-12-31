package com.jd.mallcoo.custom.contract.dto.taikoo;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.util.List;

public class WXCouponRuleGetAllResponse {

    @JsonProperty("Count")
    private Long count;

    @JsonProperty("CouponRuleList")
    private List<WXCouponRuleModel> couponRuleList;

    public Long getCount() {
        return count;
    }

    public void setCount(Long count) {
        this.count = count;
    }

    public List<WXCouponRuleModel> getCouponRuleList() {
        return couponRuleList;
    }

    public void setCouponRuleList(List<WXCouponRuleModel> couponRuleList) {
        this.couponRuleList = couponRuleList;
    }

    public static class WXCouponRuleModel {
        @JsonProperty("CouponRuleNo")
        private String couponRuleNo;

        @JsonProperty("CouponName")
        private String couponName;

        @JsonProperty("CouponSubtitle")
        private String couponSubtitle;

        @JsonProperty("StoreCount")
        private Integer storeCount;

        @JsonProperty("StoreOverCount")
        private Integer storeOverCount;

        @JsonProperty("Verification")
        private Integer verification;

        @JsonProperty("CreateTime")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
        private LocalDateTime createTime;

        @JsonProperty("UpdateTime")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
        private LocalDateTime updateTime;

        @JsonProperty("FixedDateBegin")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
        private LocalDateTime fixedDateBegin;

        @JsonProperty("FixedDateEnd")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
        private LocalDateTime fixedDateEnd;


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

        public String getCouponSubtitle() {
            return couponSubtitle;
        }

        public void setCouponSubtitle(String couponSubtitle) {
            this.couponSubtitle = couponSubtitle;
        }

        public Integer getStoreCount() {
            return storeCount;
        }

        public void setStoreCount(Integer storeCount) {
            this.storeCount = storeCount;
        }

        public Integer getStoreOverCount() {
            return storeOverCount;
        }

        public void setStoreOverCount(Integer storeOverCount) {
            this.storeOverCount = storeOverCount;
        }

        public Integer getVerification() {
            return verification;
        }

        public void setVerification(Integer verification) {
            this.verification = verification;
        }

        public LocalDateTime getCreateTime() {
            return createTime;
        }

        public void setCreateTime(LocalDateTime createTime) {
            this.createTime = createTime;
        }

        public LocalDateTime getUpdateTime() {
            return updateTime;
        }

        public void setUpdateTime(LocalDateTime updateTime) {
            this.updateTime = updateTime;
        }

        public LocalDateTime getFixedDateBegin() {
            return fixedDateBegin;
        }

        public void setFixedDateBegin(LocalDateTime fixedDateBegin) {
            this.fixedDateBegin = fixedDateBegin;
        }

        public LocalDateTime getFixedDateEnd() {
            return fixedDateEnd;
        }

        public void setFixedDateEnd(LocalDateTime fixedDateEnd) {
            this.fixedDateEnd = fixedDateEnd;
        }
    }
}
