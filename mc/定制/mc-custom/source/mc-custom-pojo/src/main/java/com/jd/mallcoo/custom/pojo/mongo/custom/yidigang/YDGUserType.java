package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

@Document(collection = "YDGUserType")
public class YDGUserType extends BaseMallIdEntity {
    /**
     * 用户身份
     * 0：普通用户
     * 1：非普通用户
     */
    @Field(value = "Type")
    private Integer type;
    /**
     * 月租类型名称
     */
    @Field(value = "TypeName")
    private String typeName;

    /**
     * 月租车场id
     */
    @Field(value = "PmParkId")
    private String pmParkId;
    /**
     * 月租车分组名称
     */
    @Field(value = "GroupName")
    private String groupName;
    /**
     * 月租车分组id
     */
    @Field(value = "UsergroupId")
    private String usergroupId;

    /**
     * 办理开始时间
     */
    @Field(value = "Effective")
    private LocalDateTime effective;
    /**
     * 办理结束时间
     */
    @Field(value = "Expiration")
    private LocalDateTime expiration;

    /**
     * 单位
     * 0：天
     * 1：月
     * 2：固定日期
     * 3:包干价
     */
    @Field("Unit")
    private Integer unit;
    /**
     * 单价
     */
    @Field("Price")
    private Double price;
    /**
     * 数值
     */
    @Field("IntegerVal")
    private Integer integerVal;
    /**
     * 生效开始时间
     */
    @Field("Begin")
    private LocalDateTime begin;
    /**
     * 生效结束时间
     */
    @Field("End")
    private LocalDateTime end;

    /**
     * 协议管理
     */
    @Field(value = "AgreementManager")
    private String agreementManager;
    /**
     * 选择公司
     */
    @Field(value = "SelectCompany")
    public List<SelectCompany> selectCompany;
    @Field(value = "White")
    private Boolean white;

    public Boolean validity() {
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

    public Boolean getWhite() {
        return white;
    }

    public void setWhite(Boolean white) {
        this.white = white;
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

    public static class SelectCompany {
        @Field(value = "CompanyId")
        private Long companyId;
        @Field(value = "CompanyName")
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
