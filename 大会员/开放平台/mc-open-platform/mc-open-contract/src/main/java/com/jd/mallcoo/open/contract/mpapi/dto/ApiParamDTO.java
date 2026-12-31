package com.jd.mallcoo.open.contract.mpapi.dto;

import com.jd.mallcoo.open.contract.mpapi.pojo.Param;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

@ApiModel
public class ApiParamDTO {

    @ApiModelProperty("请求参数")
    private List<Param> requestParamsList;

    @ApiModelProperty("返回参数")
    private List<Param> responseParamsList;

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
}
