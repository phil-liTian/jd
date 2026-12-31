package com.jd.mallcoo.custom.pojo.mongo.base;

import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 简单日志记录
 * @author liuxiaoqing45
 * @date 2022-01-11
 */
public class OperateLog extends BaseIDEntity {
    public OperateLog(){

    }
    public OperateLog(long operatorId,String operatorName,LocalDateTime operatorTime,String remarks){
        this.setOperatorID(operatorId);
        this.setOperatorName(operatorName);
        this.setOperatorTime(operatorTime);
        this.setRemarks(remarks);
    }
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
