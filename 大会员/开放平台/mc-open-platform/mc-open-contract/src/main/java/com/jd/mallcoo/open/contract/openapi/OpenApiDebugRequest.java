package com.jd.mallcoo.open.contract.openapi;

import com.jd.mallcoo.open.contract.mpapi.pojo.Param;
import com.jd.mallcoo.open.contract.mpapi.pojo.ReturnCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.util.List;
import java.util.Map;

public class OpenApiDebugRequest {

    @ApiModelProperty("内部接口地址")
    @NotNull(message = "内部接口不能为空")
    private String innerApiUrl;

    @ApiModelProperty("超时时间")
    @NotNull(message = "超时时间不能为空")
    private Integer readTimeout;

    @ApiModelProperty("请求数据")
    private Map requestData;

    @ApiModelProperty("请求参数")
    private List<Param> requestParamsList;

    @ApiModelProperty("返回参数")
    private List<Param> responseParamsList;

    @ApiModelProperty("返回码")
    private List<ReturnCode> returnCodeList;

    @NotNull(message = "开放平台公共参数basicInfo不能为空")
    @ApiModelProperty("开放平台公共参数")
    private BasicInfo basicInfo;

    public String getInnerApiUrl() {
        return innerApiUrl;
    }

    public void setInnerApiUrl(String innerApiUrl) {
        this.innerApiUrl = innerApiUrl;
    }

    public Integer getReadTimeout() {
        return readTimeout;
    }

    public void setReadTimeout(Integer readTimeout) {
        this.readTimeout = readTimeout;
    }

    public Map getRequestData() {
        return requestData;
    }

    public void setRequestData(Map requestData) {
        this.requestData = requestData;
    }

    public List<Param> getRequestParamsList() {
        return requestParamsList;
    }

    public void setRequestParamsList(List<Param> requestParamsList) {
        this.requestParamsList = requestParamsList;
    }

    public List<Param> getResponseParamsList() {
        return responseParamsList;
    }

    public void setResponseParamsList(List<Param> responseParamsList) {
        this.responseParamsList = responseParamsList;
    }

    public List<ReturnCode> getReturnCodeList() {
        return returnCodeList;
    }

    public void setReturnCodeList(List<ReturnCode> returnCodeList) {
        this.returnCodeList = returnCodeList;
    }

    public BasicInfo getBasicInfo() {
        return basicInfo;
    }

    public void setBasicInfo(BasicInfo basicInfo) {
        this.basicInfo = basicInfo;
    }
}
