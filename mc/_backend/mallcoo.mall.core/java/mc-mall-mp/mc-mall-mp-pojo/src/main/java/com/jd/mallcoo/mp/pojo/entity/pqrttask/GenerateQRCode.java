package com.jd.mallcoo.mp.pojo.entity.pqrttask;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;

import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 生成二维码
 */
@Document(collection = "GenerateQRCode")
public class GenerateQRCode implements IAutoIncr<Long> {

    /**
     * 主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 小票二维码ID
     */
    @Field("STQCID")
    private Long smallTicketQrCodeID;

    /**
     * 投放ID
     */
    @Field("PICMID")
    private Long putInCouponManageID;

    /**
     * 投放点ID
     */
    @Field("DPID")
    private Long deliveryPointID;

    /**
     * 是否已经全部生成
     */
    @Field("IsComplate")
    private Boolean isComplate;

    /**
     * 失效时间
     */
    @Field("EndTime")
    private LocalDateTime endTime;

    /**
     * 创建时间
     */
    @Field("CreatTime")
    private LocalDateTime creatTime;

    /**
     * 导出状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 是否让后台操作
     */
    @Field("IsBackGroudOpe")
    private Boolean isBackGroudOpe;

    /**
     * 错误次数
     */
    @Field("ErrCount")
    private Integer errCount;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 构造函数
     */
    public GenerateQRCode() {
        this.errCount = 0;
        this.isBackGroudOpe = false;
        this.status = ExportExcelStatus.QUEUE.getCode();
        this.isComplate = false;
        this.creatTime = LocalDateTime.now();
        this.desc = "";
    }

    // Getters and Setters
    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getSmallTicketQrCodeID() {
        return smallTicketQrCodeID;
    }

    public void setSmallTicketQrCodeID(Long smallTicketQrCodeID) {
        this.smallTicketQrCodeID = smallTicketQrCodeID;
    }

    public Long getPutInCouponManageID() {
        return putInCouponManageID;
    }

    public void setPutInCouponManageID(Long putInCouponManageID) {
        this.putInCouponManageID = putInCouponManageID;
    }

    public Long getDeliveryPointID() {
        return deliveryPointID;
    }

    public void setDeliveryPointID(Long deliveryPointID) {
        this.deliveryPointID = deliveryPointID;
    }

    public Boolean getIsComplate() {
        return isComplate;
    }

    public void setIsComplate(Boolean isComplate) {
        this.isComplate = isComplate;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public LocalDateTime getCreatTime() {
        return creatTime;
    }

    public void setCreatTime(LocalDateTime creatTime) {
        this.creatTime = creatTime;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Boolean getIsBackGroudOpe() {
        return isBackGroudOpe;
    }

    public void setIsBackGroudOpe(Boolean isBackGroudOpe) {
        this.isBackGroudOpe = isBackGroudOpe;
    }

    public Integer getErrCount() {
        return errCount;
    }

    public void setErrCount(Integer errCount) {
        this.errCount = errCount;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }
}
