package com.jd.mallcoo.custom.pojo.mongo.custom.xtd;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 新天地保级明细
 * @author liuxiaoqing45
 * @date 2022-01-11
 */
@Document(collection = "XTDRelegationDetailed")
public class XTDRelegationDetailed extends BaseMallIdEntity {

    /**
     * 文件名
     */
    @Field(value = "FileName")
    private String fileName;
    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private Long userId;
    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;
    /**
     * 是否成功
     */
    @Field(value = "IsSuccess")
    private Boolean isSuccess;
    /**
     * 失败原因
     */
    @Field(value = "FailMessage")
    private String failMessage;
    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;
    /**
     * 明细ID
     */
    @Field(value = "RecordId")
    private long recordId;

    public long getRecordId() {
        return recordId;
    }

    public void setRecordId(long recordId) {
        this.recordId = recordId;
    }

    public String getFileName() {
        return fileName;
    }

    public void setFileName(String fileName) {
        this.fileName = fileName;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Boolean isSuccess() {
        return isSuccess;
    }

    public void setSuccess(Boolean success) {
        isSuccess = success;
    }

    public String getFailMessage() {
        return failMessage;
    }

    public void setFailMessage(String failMessage) {
        this.failMessage = failMessage;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }
}
