package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.NotEmpty;

public class GetMutilBasicDataRequest {

    @NotEmpty(message = "请求参数不能为空")
    private String[] codeArray;

    public String[] getCodeArray() {
        return codeArray;
    }

    public void setCodeArray(String[] codeArray) {
        this.codeArray = codeArray;
    }
}
