package com.jd.mallcoo.custom.pojo.mongo.base;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.UUID;

@Document(collection = "OperateLogExtend")
public class OperateLogExtend<T> extends OperateLog {

    public OperateLogExtend() {
    }
//    public OperateLogExtend(T record) {
//        logId= UUID.randomUUID().toString();
//        this.record = record;
//    }

    //    public OperateLogExtend(long operatorId, String operatorName, LocalDateTime operatorTime, String remarks, T record) {
//        super(operatorId, operatorName, operatorTime, remarks);
//        logId= UUID.randomUUID().toString();
//        this.record = record;
//    }
    public OperateLogExtend(long operatorId, String operatorName, LocalDateTime operatorTime, String remarks, T record, String practical, Integer type) {
        super(operatorId, operatorName, operatorTime, remarks);
        logId = UUID.randomUUID().toString();
        this.record = record;
        this.practical = practical;
        this.type = type;
    }
    public OperateLogExtend(Long keyId,long operatorId, String operatorName, LocalDateTime operatorTime, String remarks, T record, String practical, Integer type) {
        super(operatorId, operatorName, operatorTime, remarks);
        this.keyId = keyId;
        logId = UUID.randomUUID().toString();
        this.record = record;
        this.practical = practical;
        this.type = type;
    }
    public void initData(long operatorId, String operatorName, LocalDateTime operatorTime, String remarks, T record,Long keyId,String practical, Integer type) {
        setOperatorID(operatorId);
        setOperatorName(operatorName);
        setOperatorTime(operatorTime);
        setRemarks(remarks);
        logId = UUID.randomUUID().toString();
        setRecord(record);
        setPractical(practical);
        setKeyId(keyId);
        setType(type);
    }
    @Field(value = "LogId")
    private String logId;

    @Field(value = "Practical")
    private String practical;


    @Field(value = "Record")
    private T record;
    @Field(value = "Type")
    private Integer type;
    @Field(value = "KeyId")
    private Long keyId;

    public Long getKeyId() {
        return keyId;
    }

    public void setKeyId(Long keyId) {
        this.keyId = keyId;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }


    public String getPractical() {
        return practical;
    }

    public void setPractical(String practical) {
        this.practical = practical;
    }

    public String getLogId() {
        return logId;
    }

    public void setLogId(String logId) {
        this.logId = logId;
    }

    public T getRecord() {
        return record;
    }

    public void setRecord(T record) {
        this.record = record;
    }
}
