package com.jd.mallcoo.open.contract.mpapi.dto;

import java.util.Map;

public class OpenApiDTO {

    private Map result;
    private String sign;
    private String timeStamp;

    public Map getResult() {
        return result;
    }

    public void setResult(Map result) {
        this.result = result;
    }

    public String getSign() {
        return sign;
    }

    public void setSign(String sign) {
        this.sign = sign;
    }

    public String getTimeStamp() {
        return timeStamp;
    }

    public void setTimeStamp(String timeStamp) {
        this.timeStamp = timeStamp;
    }
}
