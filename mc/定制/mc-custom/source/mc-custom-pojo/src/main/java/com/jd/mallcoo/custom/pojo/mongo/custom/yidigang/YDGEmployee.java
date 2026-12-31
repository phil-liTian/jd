package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallNameEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "YDGEmployee")
public class YDGEmployee extends BaseMallNameEntity {
    @Field("UserId")
    private Long userId ;
    @Field("Mobile")
    private String mobile ;
    @Field("CompanyId")
    private Long companyId ;
    @Field("CnName")
    private String cnName ;
    @Field("EnName")
    private String enName ;
    @Field("Email")
    private String email ;
    /// <summary>
    /// 认证状态
    /// </summary>
    @Field("AuditStatus")
    private Integer aditStatus ;
    /// <summary>
    /// 账号状态
    /// </summary>

    @Field("IsEnable")
    private Boolean isEnable ;
    @Field("CompanyName")
    private String companyName ;
    @Field("Reason")
    private YDGRejectReason reason ;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getCompanyId() {
        return companyId;
    }

    public void setCompanyId(Long companyId) {
        this.companyId = companyId;
    }

    public String getCnName() {
        return cnName;
    }

    public void setCnName(String cnName) {
        this.cnName = cnName;
    }

    public String getEnName() {
        return enName;
    }

    public void setEnName(String enName) {
        this.enName = enName;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public Integer getAditStatus() {
        return aditStatus;
    }

    public void setAditStatus(Integer aditStatus) {
        this.aditStatus = aditStatus;
    }

    public Boolean getEnable() {
        return isEnable;
    }

    public void setEnable(Boolean enable) {
        isEnable = enable;
    }

    public String getCompanyName() {
        return companyName;
    }

    public void setCompanyName(String companyName) {
        this.companyName = companyName;
    }

    public YDGRejectReason getReason() {
        return reason;
    }

    public void setReason(YDGRejectReason reason) {
        this.reason = reason;
    }

    public static class YDGRejectReason{
        /// <summary>
        /// 原因名称
        /// </summary>
        @Field("Name")
        private String name;
        /// <summary>
        /// C端提示文案
        /// </summary>
        @Field("Tip")
        private String tip ;

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getTip() {
            return tip;
        }

        public void setTip(String tip) {
            this.tip = tip;
        }
    }
}
