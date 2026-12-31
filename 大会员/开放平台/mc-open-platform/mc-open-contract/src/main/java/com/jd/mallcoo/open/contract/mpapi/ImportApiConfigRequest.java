package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.NotNull;


public class ImportApiConfigRequest {

    @NotNull(message = "swagger文档地址不能为空")
    private String swaggerUrl;

    private String innerApiUrl;

    private String methodName;

    public String getSwaggerUrl() {
        return swaggerUrl;
    }

    public void setSwaggerUrl(String swaggerUrl) {
        this.swaggerUrl = swaggerUrl;
    }

    public String getInnerApiUrl() {
        return innerApiUrl;
    }

    public void setInnerApiUrl(String innerApiUrl) {
        this.innerApiUrl = innerApiUrl;
    }

    public String getMethodName() {
        return methodName;
    }

    public void setMethodName(String methodName) {
        this.methodName = methodName;
    }
}
