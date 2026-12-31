package com.jd.mallcoo.custom.contract.dto.wushang;

public class TrdWSResponse<T> {
    private Integer rescode;
    private String restext;
    private String tranid;
    private  T data;

    public T getData() {
        return data;
    }

    public void setData(T data) {
        this.data = data;
    }

    public Integer getRescode() {
        return rescode;
    }

    public void setRescode(Integer rescode) {
        this.rescode = rescode;
    }

    public String getRestext() {
        return restext;
    }

    public void setRestext(String restext) {
        this.restext = restext;
    }

    public String getTranid() {
        return tranid;
    }

    public void setTranid(String tranid) {
        this.tranid = tranid;
    }
}
