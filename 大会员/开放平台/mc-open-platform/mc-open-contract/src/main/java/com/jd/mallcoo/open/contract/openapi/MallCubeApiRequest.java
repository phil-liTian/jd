package com.jd.mallcoo.open.contract.openapi;

import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;

import javax.validation.constraints.NotNull;
import java.util.Map;

public class MallCubeApiRequest {

    @NotNull(message = "不能为空")
    private String method;

    private Map data;

    @NotNull(message = "不能为空")
    private BasicInfo basicInfo;

    public String getMethod() {
        return method;
    }

    public void setMethod(String method) {
        this.method = method;
    }

    public Map getData() {
        return data;
    }

    public void setData(Map data) {
        this.data = data;
    }

    public BasicInfo getBasicInfo() {
        return basicInfo;
    }

    public void setBasicInfo(BasicInfo basicInfo) {
        this.basicInfo = basicInfo;
    }
}
