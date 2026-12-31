package com.jd.mallcoo.custom.pojo.mongo.custom.xinghe;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2024-12-11
 * 星河-山姆停车记录
 */
@Document(collection = "XingHeShanMuFreeParking")
public class ShanMuFreeParking extends BaseIDEntity {

    /**
     * 用户ID
     */
    @Field("UserId")
    private  long userId;
    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;
    /**
     * 车牌号
     */
    @Field("PlateNo")
    private  String plateNo;

    /**
     * 山姆返回值
     */
    @Field("ShanMuResult")
    private  String shanMuResult;

    /**
     * 是否发送过MQ
     */
    @Field("IsMqSend")
    private  boolean hasMqSend;
    /**
     * mq推送返回值
     */
    @Field("MqResult")
    private String mqResult;
    /**
     * 备注
     */
    @Field("Remarks")
    private String  remarks;

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public String getShanMuResult() {
        return shanMuResult;
    }

    public void setShanMuResult(String shanMuResult) {
        this.shanMuResult = shanMuResult;
    }

    public boolean isHasMqSend() {
        return hasMqSend;
    }

    public void setHasMqSend(boolean hasMqSend) {
        this.hasMqSend = hasMqSend;
    }

    public String getMqResult() {
        return mqResult;
    }

    public void setMqResult(String mqResult) {
        this.mqResult = mqResult;
    }
}
