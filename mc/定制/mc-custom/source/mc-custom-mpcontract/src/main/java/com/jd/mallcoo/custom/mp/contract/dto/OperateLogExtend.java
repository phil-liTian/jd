package com.jd.mallcoo.custom.mp.contract.dto;

public class OperateLogExtend<T> extends OperateLog {
    private String logId;

    private T record;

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
