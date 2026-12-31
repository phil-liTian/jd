package com.jd.mallcoo.custom.core.client.wechar.dto;

public class WeCharResponseBase {
    private Integer errcode;
    private String errmsg;

    public Integer getErrcode() {

        if(errcode==null){return 0;}
        return errcode;

    }

    public void setErrcode(Integer errcode) {
        this.errcode = errcode;
    }

    public String getErrmsg() {
        return errmsg;
    }

    public void setErrmsg(String errmsg) {
        this.errmsg = errmsg;
    }
}
