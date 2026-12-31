package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.data;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 种树&证书记录
 */
@Document(value = "EXTHJCertificateRecord")
public class EXTHJCertificateRecord extends BaseIDEntity {

    /**
     * 第三方记录ID
     * 唯一值
     */
    @Field(value = "RefRecordID")
    private String refRecordID;

    /**
     * OpenID
     */
    @Field(value = "OpenID")
    private String openID;

    /**
     * 类型
     * 6: 种树
     * 7： 兑换碳
     */
    @Field(value = "Type")
    private Integer type;

    /**
     * 兑换时间
     */
    @Field(value = "Time")
    private String time;


    /**
     * 项目ID
     */
    @Field(value = "ActivityID")
    private String activityID;


    /**
     * 种树证书编号
     */
    @Field(value = "CertificateNo")
    private String certificateNo;

    /**
     * 兑换值
     * 碳值 kg
     * 树苗数量为1
     */
    @Field(value = "Value")
    private Double value;

    /**
     * 消耗值
     */
    @Field(value = "EnergyValue")
    private Integer energyValue;

    public String getRefRecordID() {
        return refRecordID;
    }

    public void setRefRecordID(String refRecordID) {
        this.refRecordID = refRecordID;
    }

    public String getOpenID() {
        return openID;
    }

    public void setOpenID(String openID) {
        this.openID = openID;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getTime() {
        return time;
    }

    public void setTime(String time) {
        this.time = time;
    }

    public String getActivityID() {
        return activityID;
    }

    public void setActivityID(String activityID) {
        this.activityID = activityID;
    }

    public String getCertificateNo() {
        return certificateNo;
    }

    public void setCertificateNo(String certificateNo) {
        this.certificateNo = certificateNo;
    }

    public Double getValue() {
        return value;
    }

    public void setValue(Double value) {
        this.value = value;
    }

    public Integer getEnergyValue() {
        return energyValue;
    }

    public void setEnergyValue(Integer energyValue) {
        this.energyValue = energyValue;
    }
}
