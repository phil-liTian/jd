package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallNameEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;
@Document(collection = "YDGCompany")
public class YDGCompany extends BaseMallNameEntity {
    @Field(value = "CnName")
    private String cnName;
    @Field(value = "EnName")
    private String enName;
    @Field(value = "EmailSuffix")
    private String emailSuffix;

    @Field(value = "Remark")
    private String remark;
    @Field(value = "buildId")
    private Integer buildid;
    /// <summary>
    /// 是否启用
    /// </summary>
    @Field(value = "IsEnable")
    private Boolean isEnable;
    @Field(value = "Reason")
    private YDGRejectReason reason;

    public Integer getBuildid() {
        return buildid;
    }
    public String getBuildName() {

        switch (buildid) {
            case 1:
                return "颐堤港一座";
            default:
                return "";
        }
    }

    public void setBuildid(Integer buildid) {
        this.buildid = buildid;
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

    public String getEmailSuffix() {
        return emailSuffix;
    }

    public void setEmailSuffix(String emailSuffix) {
        this.emailSuffix = emailSuffix;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Boolean getEnable() {
        return isEnable;
    }

    public void setEnable(Boolean enable) {
        isEnable = enable;
    }

    public YDGRejectReason getReason() {
        return reason;
    }

    public void setReason(YDGRejectReason reason) {
        this.reason = reason;
    }
}
