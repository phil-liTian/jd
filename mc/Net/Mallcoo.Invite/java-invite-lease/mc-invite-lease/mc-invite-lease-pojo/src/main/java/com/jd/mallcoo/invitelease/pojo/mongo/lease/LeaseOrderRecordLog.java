package com.jd.mallcoo.invitelease.pojo.mongo.lease;

import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 租借订单记录日志
 * @author mallcoo
 */
public class LeaseOrderRecordLog {

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private long updatorId;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    /**
     * 操作内容
     */
    @Field("Operation")
    private String operation;

    /**
     * 修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 默认构造函数
     */
    public LeaseOrderRecordLog() {
    }

    public LeaseOrderRecordLog(String operation, LocalDateTime logTime, String updator) {
        this.operation = operation;
        this.updator = updator;
        this.updatorId = 0L;
        this.updateTime = logTime;
    }

    public LeaseOrderRecordLog(String operation, String operationInfo, String updator) {
        this.operation =  String.format("%s ----> %s", operation, operationInfo);
        this.updatorId = 0L;
        this.updateTime = LocalDateTime.now();
        this.updator = updator;
    }

    public LeaseOrderRecordLog(String operation, String operationInfo, Long updatorId, String updator) {
        this.operation =  String.format("%s ----> %s", operation, operationInfo);
        this.updatorId = updatorId;
        this.updateTime = LocalDateTime.now();
        this.updator = updator;
    }


    /**
     * 全参数构造函数
     *
     * @param operation 操作内容
     * @param updateTime 修改时间
     * @param updator 修改人
     * @param updatorId 修改人ID
     */
    public LeaseOrderRecordLog(String operation, LocalDateTime updateTime, String updator, long updatorId) {
        this.operation = operation;
        this.updateTime = updateTime;
        this.updator = updator;
        this.updatorId = updatorId;
    }

    /**
     * 简化构造函数（用于向后兼容）
     *
     * @param updator 修改人
     * @param operation 操作内容
     * @param updatorId 修改人ID
     * @param remark 备注
     */
    public LeaseOrderRecordLog(String updator, String operation, long updatorId, String remark) {
        this.operation = operation;
        this.updator = updator;
        this.updatorId = updatorId;
        this.updateTime = LocalDateTime.now();
    }

    // Getters and Setters

    public long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(long updatorId) {
        this.updatorId = updatorId;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public String getOperation() {
        return operation;
    }

    public void setOperation(String operation) {
        this.operation = operation;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
