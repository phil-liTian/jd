package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.api.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 14:08
 * @desc : 文件描述
 */
@ApiModel("查询指定用户所有的有效抬头列表")
public class QueryAliInvoiceTitleRequest extends BaseMallIdRequest {

    @ApiModelProperty(value = "AppID")
    @JsonProperty("AppID")
    private String AppID;

    @ApiModelProperty(value = "Dynamic")
    @JsonProperty("Dynamic")
    private String Dynamic;

    public String getAppID() {
        return AppID;
    }

    public void setAppID(String appID) {
        AppID = appID;
    }

    public String getDynamic() {
        return Dynamic;
    }

    public void setDynamic(String dynamic) {
        Dynamic = dynamic;
    }
}
