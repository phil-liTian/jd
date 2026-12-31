package com.jd.mallcoo.open.contract.openapi;

import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;

import javax.validation.constraints.NotNull;
import java.util.Map;

public class OpenApiRequest {

    @NotNull(message = "不能为空")
    private String url;

    private Object data;

    @NotNull(message = "不能为空")
    private BasicInfo basicInfo;

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public Object getData() {
        return data;
    }

    public void setData(Object data) {
        this.data = data;
    }

    public BasicInfo getBasicInfo() {
        return basicInfo;
    }

    public void setBasicInfo(BasicInfo basicInfo) {
        this.basicInfo = basicInfo;
    }
}
