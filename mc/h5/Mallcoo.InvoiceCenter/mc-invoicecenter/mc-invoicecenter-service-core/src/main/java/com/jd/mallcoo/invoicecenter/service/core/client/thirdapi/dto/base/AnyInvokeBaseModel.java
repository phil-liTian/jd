package com.jd.mallcoo.invoicecenter.service.core.client.thirdapi.dto.base;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 16:27
 * @desc : 文件描述
 */
public class AnyInvokeBaseModel {
    /**
     * mallid
     */
    @JsonProperty("MallID")
    private Long MallID;
    @JsonProperty("Response")
    private String Response;
    @JsonProperty("IsSuccess")
    private Boolean IsSuccess;
    @JsonProperty("ExceptionMessage")
    private String ExceptionMessage;

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long mallID) {
        MallID = mallID;
    }

    public String getResponse() {
        return Response;
    }

    public void setResponse(String response) {
        Response = response;
    }

    public Boolean getSuccess() {
        return IsSuccess;
    }

    public void setSuccess(Boolean success) {
        IsSuccess = success;
    }

    public String getExceptionMessage() {
        return ExceptionMessage;
    }

    public void setExceptionMessage(String exceptionMessage) {
        ExceptionMessage = exceptionMessage;
    }
}
