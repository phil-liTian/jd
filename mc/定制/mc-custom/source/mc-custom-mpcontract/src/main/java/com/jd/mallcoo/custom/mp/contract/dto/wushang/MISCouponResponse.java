package com.jd.mallcoo.custom.mp.contract.dto.wushang;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;

public class MISCouponResponse {
    private String status;
    private String message;
    private List<CouponResponse> data;

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public List<CouponResponse> getData() {
        return data;
    }

    public void setData(List<CouponResponse> data) {
        this.data = data;
    }

    public static class CouponResponse{
        private String id;
        private String code;
        private String name;
        private String type;
        private Double amount;
        private Boolean fixed;
        private String validity;
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
        private LocalDateTime effectBegin;
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
        private LocalDateTime effectEnd;
        private Integer effectDay;
        private Integer effectDays;
        private String effectDayTime;
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
        private LocalDateTime updateTime;
        private String remark;
        private String orgCode;
        private String orgName;
        private String state;
        private Integer stock;
        private String fileKey;
        private Long useCost;
        private Double plaza_percent;
        private Double store_percent;
        private String useBusiness;
        private String sendShopCode;
        private String businessType;


        public String getId() {
            return id;
        }

        public void setId(String id) {
            this.id = id;
        }

        public String getCode() {
            return code;
        }

        public void setCode(String code) {
            this.code = code;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getType() {
            return type;
        }

        public void setType(String type) {
            this.type = type;
        }

        public Double getAmount() {
            return amount;
        }

        public void setAmount(Double amount) {
            this.amount = amount;
        }

        public Boolean getFixed() {
            return fixed;
        }

        public void setFixed(Boolean fixed) {
            this.fixed = fixed;
        }

        public String getValidity() {
            return validity;
        }

        public void setValidity(String validity) {
            this.validity = validity;
        }

        public LocalDateTime getEffectBegin() {
            return effectBegin;
        }

        public void setEffectBegin(LocalDateTime effectBegin) {
            this.effectBegin = effectBegin;
        }

        public LocalDateTime getEffectEnd() {
            return effectEnd;
        }

        public void setEffectEnd(LocalDateTime effectEnd) {
            this.effectEnd = effectEnd;
        }

        public Integer getEffectDay() {
            return effectDay;
        }

        public void setEffectDay(Integer effectDay) {
            this.effectDay = effectDay;
        }

        public Integer getEffectDays() {
            return effectDays;
        }

        public void setEffectDays(Integer effectDays) {
            this.effectDays = effectDays;
        }

        public String getEffectDayTime() {
            return effectDayTime;
        }

        public void setEffectDayTime(String effectDayTime) {
            this.effectDayTime = effectDayTime;
        }

        public LocalDateTime getUpdateTime() {
            return updateTime;
        }

        public void setUpdateTime(LocalDateTime updateTime) {
            this.updateTime = updateTime;
        }

        public String getRemark() {
            return remark;
        }

        public void setRemark(String remark) {
            this.remark = remark;
        }

        public String getOrgCode() {
            return orgCode;
        }

        public void setOrgCode(String orgCode) {
            this.orgCode = orgCode;
        }

        public String getOrgName() {
            return orgName;
        }

        public void setOrgName(String orgName) {
            this.orgName = orgName;
        }

        public String getState() {
            return state;
        }

        public void setState(String state) {
            this.state = state;
        }

        public Integer getStock() {
            return stock;
        }

        public void setStock(Integer stock) {
            this.stock = stock;
        }

        public String getFileKey() {
            return fileKey;
        }

        public void setFileKey(String fileKey) {
            this.fileKey = fileKey;
        }

        public Long getUseCost() {
            return useCost;
        }

        public void setUseCost(Long useCost) {
            this.useCost = useCost;
        }

        public Double getPlaza_percent() {
            return plaza_percent;
        }

        public void setPlaza_percent(Double plaza_percent) {
            this.plaza_percent = plaza_percent;
        }

        public Double getStore_percent() {
            return store_percent;
        }

        public void setStore_percent(Double store_percent) {
            this.store_percent = store_percent;
        }

        public String getUseBusiness() {
            return useBusiness;
        }

        public void setUseBusiness(String useBusiness) {
            this.useBusiness = useBusiness;
        }

        public String getSendShopCode() {
            return sendShopCode;
        }

        public void setSendShopCode(String sendShopCode) {
            this.sendShopCode = sendShopCode;
        }

        public String getBusinessType() {
            return businessType;
        }

        public void setBusinessType(String businessType) {
            this.businessType = businessType;
        }
    }
}