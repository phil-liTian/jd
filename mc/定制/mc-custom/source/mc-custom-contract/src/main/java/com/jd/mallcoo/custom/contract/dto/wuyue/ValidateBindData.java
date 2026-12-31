package com.jd.mallcoo.custom.contract.dto.wuyue;

import java.time.LocalDateTime;

public class ValidateBindData {
    public ValidateBindData(boolean isBind, String bindUserName) {
        this.isBind = isBind;
        this.bindUserName = bindUserName;
    }
    private  LocalDateTime begin;
    private LocalDateTime end;
    private boolean isBind;
    private String bindUserName;

    public boolean isBind() {
        return isBind;
    }

    public void setBind(boolean bind) {
        isBind = bind;
    }

    public String getBindUserName() {
        return bindUserName;
    }

    public void setBindUserName(String bindUserName) {
        this.bindUserName = bindUserName;
    }

    public LocalDateTime getBegin() {
        return begin;
    }

    public void setBegin(LocalDateTime begin) {
        this.begin = begin;
    }

    public LocalDateTime getEnd() {
        return end;
    }

    public void setEnd(LocalDateTime end) {
        this.end = end;
    }
}
