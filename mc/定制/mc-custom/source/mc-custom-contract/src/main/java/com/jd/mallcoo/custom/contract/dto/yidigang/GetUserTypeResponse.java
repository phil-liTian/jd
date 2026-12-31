package com.jd.mallcoo.custom.contract.dto.yidigang;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.BaseDto;

import java.time.LocalDateTime;
import java.util.List;

public class GetUserTypeResponse extends BaseDto {

    /**
     * 用户身份
     * 0：普通用户
     * 1：普通用户
     */

    private Integer type;
    /**
     * 月租类型名称
     */

    private String typeName;

    /**
     * 月租车场id
     */

    private String pmParkId;
    /**
     * 月租车分组名称
     */

    private String groupName;
    /**
     * 月租车分组id
     */

    private String usergroupId;

    /**
     * 该配置生效时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime effective;
    /**
     * 该配置失效时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime expiration;

    /**
     * 单位
     * 0：天
     * 1：月
     * 2：固定日期
     */

    private Integer unit;
    /**
     * 单价
     */

    private Double price;
    /**
     * 数值
     */

    private Integer integerVal;
    /**
     * 生效开始时间
     */

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime begin;
    /**
     * 生效结束时间
     */

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime end;

    /**
     * 协议管理
     */

    private String agreementManager;
    /**
     * 选择公司
     */

    public List<SelectCompany> selectCompany;

    private Boolean white;

    public Boolean validity() {
        if(getBizStatus()!=1){
            return false;
        }
        if(effective==null||expiration==null){
            return false;
        }
        var now = LocalDateTime.now();
        if (now.isAfter(effective) && now.isBefore(expiration)) {
//            if (unit == 2) {
//                if(begin==null||end==null){
//                    return false;
//                }
//                return now.isAfter(begin) && now.isBefore(end);
//            }
            return true;
        }
        return false;
    }

    public Boolean getvalidity(){
        return validity();
    }
    public Boolean getToll() {
        return price != null && price > 0;
    }


    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }

    public String getPmParkId() {
        return pmParkId;
    }

    public void setPmParkId(String pmParkId) {
        this.pmParkId = pmParkId;
    }

    public String getGroupName() {
        return groupName;
    }

    public void setGroupName(String groupName) {
        this.groupName = groupName;
    }

    public String getUsergroupId() {
        return usergroupId;
    }

    public void setUsergroupId(String usergroupId) {
        this.usergroupId = usergroupId;
    }

    public LocalDateTime getEffective() {
        return effective;
    }

    public void setEffective(LocalDateTime effective) {
        this.effective = effective;
    }

    public LocalDateTime getExpiration() {
        return expiration;
    }

    public void setExpiration(LocalDateTime expiration) {
        this.expiration = expiration;
    }

    public Integer getUnit() {
        return unit;
    }

    public void setUnit(Integer unit) {
        this.unit = unit;
    }

    public Double getPrice() {
        return price;
    }

    public void setPrice(Double price) {
        this.price = price;
    }

    public Integer getIntegerVal() {
        return integerVal;
    }

    public void setIntegerVal(Integer integerVal) {
        this.integerVal = integerVal;
    }

    public LocalDateTime getBegin() {
        return begin;
    }

    public void setBegin(LocalDateTime begin) {
        this.begin = begin;
    }

    public LocalDateTime getEnd() {
        return end;
    }

    public void setEnd(LocalDateTime end) {
        this.end = end;
    }

    public String getAgreementManager() {
        return agreementManager;
    }

    public void setAgreementManager(String agreementManager) {
        this.agreementManager = agreementManager;
    }

    public List<SelectCompany> getSelectCompany() {
        return selectCompany;
    }

    public void setSelectCompany(List<SelectCompany> selectCompany) {
        this.selectCompany = selectCompany;
    }

    public Boolean getWhite() {
        return white;
    }

    public void setWhite(Boolean white) {
        this.white = white;
    }

    public static class SelectCompany {

        private Long companyId;

        private String companyName;

        public Long getCompanyId() {
            return companyId;
        }

        public void setCompanyId(Long companyId) {
            this.companyId = companyId;
        }

        public String getCompanyName() {
            return companyName;
        }

        public void setCompanyName(String companyName) {
            this.companyName = companyName;
        }
    }
}
