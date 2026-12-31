package com.jd.mallcoo.custom.pojo.mongo.base;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 订单日志记录
 */
@Document(collection = "OrderConciseOperateLog")
public class OrderConciseOperateLog extends BaseIDEntity{

    @Field(value = "SourceID")
    private Long sourceID;
    @Field(value = "SourceNo")
    private String sourceNo;
    @Field(value = "SourceTable")
    private String sourceTable;

    /**
     * 操作人ID
     */
    @Field(value = "OperatorID")
    private long operatorID ;
    /**
     * 操作人名称
     */
    @Field(value = "OperatorName")
    private String operatorName;
    /**
     * 操作时间
     */
    @Field(value = "OperatorTime")
    private LocalDateTime operatorTime;
    /**
     * 备注
     */
    @Field(value = "Remarks")
    private  String remarks;


    public Long getSourceID() {
        return sourceID;
    }

    public void setSourceID(Long sourceID) {
        this.sourceID = sourceID;
    }

    public String getSourceNo() {
        return sourceNo;
    }

    public void setSourceNo(String sourceNo) {
        this.sourceNo = sourceNo;
    }

    public String getSourceTable() {
        return sourceTable;
    }

    public void setSourceTable(String sourceTable) {
        this.sourceTable = sourceTable;
    }

    public long getOperatorID() {
        return operatorID;
    }

    public void setOperatorID(long operatorID) {
        this.operatorID = operatorID;
    }

    public String getOperatorName() {
        return operatorName;
    }

    public void setOperatorName(String operatorName) {
        this.operatorName = operatorName;
    }

    public LocalDateTime getOperatorTime() {
        return operatorTime;
    }

    public void setOperatorTime(LocalDateTime operatorTime) {
        this.operatorTime = operatorTime;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }
}
