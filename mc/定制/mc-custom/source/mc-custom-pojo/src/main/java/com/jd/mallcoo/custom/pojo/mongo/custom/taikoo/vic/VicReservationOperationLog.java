package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;

/**
 * 预约记录操作日志表
 * 用于记录对预约记录的各种操作
 */
@Document(collection = "VicReservationOperationLog")
public class VicReservationOperationLog extends BaseIDEntity {

    /**
     * 关联的预约记录ID
     */
    private Long reservationRecordId;

    /**
     * 操作人ID
     */
    private Long operatorId;

    /**
     * 操作人姓名
     */
    private String operatorName;

    /**
     * 操作信息
     * 例如：创建预约、取消预约、修改预约、确认入场、确认离场等
     */
    private String operationInfo;

    /**
     * 备注
     */
    private String remark;

    public Long getReservationRecordId() {
        return reservationRecordId;
    }

    public void setReservationRecordId(Long reservationRecordId) {
        this.reservationRecordId = reservationRecordId;
    }

    public Long getOperatorId() {
        return operatorId;
    }

    public void setOperatorId(Long operatorId) {
        this.operatorId = operatorId;
    }

    public String getOperatorName() {
        return operatorName;
    }

    public void setOperatorName(String operatorName) {
        this.operatorName = operatorName;
    }

    public String getOperationInfo() {
        return operationInfo;
    }

    public void setOperationInfo(String operationInfo) {
        this.operationInfo = operationInfo;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}