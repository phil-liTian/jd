package com.jd.mallcoo.sms.center.pojo.mongo.SendRecord;

import com.jd.mallcoo.sms.center.common.enums.sendRecord.SendRecordLogStatusEnum;
import com.jd.mallcoo.sms.center.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2024-07-25
 */
@Document(collection = "SendRecordLog")
public class SendRecordLog extends BaseMallIdEntity {

    public SendRecordLog(){
        super();
    }
    /**
     * 记录Id
     */
    @Field("RecordId")
    private long recordId;

    /**
     * 第三方返回的记录ID
     */
    @Field("ThirdMsgId")
    private  String thirdMsgId;
    /**
     * 操作枚举
     */
    @Field("Status")
    private SendRecordLogStatusEnum status;

    /**
     * 操作说明
     */
    @Field(value = "OperationDesc")
    private String operationDesc;

    /**
     * 第三方接口操作日志
     */
    @Field(value = "ThirdLog")
    private String thirdLog;

    public long getRecordId() {
        return recordId;
    }

    public void setRecordId(long recordId) {
        this.recordId = recordId;
    }

    public String getThirdMsgId() {
        return thirdMsgId;
    }

    public void setThirdMsgId(String thirdMsgId) {
        this.thirdMsgId = thirdMsgId;
    }

    public SendRecordLogStatusEnum getStatus() {
        return status;
    }

    public void setStatus(SendRecordLogStatusEnum status) {
        this.status = status;
    }

    public String getOperationDesc() {
        return operationDesc;
    }

    public void setOperationDesc(String operationDesc) {
        this.operationDesc = operationDesc;
    }

    public String getThirdLog() {
        return thirdLog;
    }

    public void setThirdLog(String thirdLog) {
        this.thirdLog = thirdLog;
    }
}
