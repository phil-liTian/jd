package com.jd.mallcoo.custom.mp.contract.request.receipt;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

/**
 * 根据录入ID查询小票请求
 */
@ApiModel("根据录入ID查询小票请求")
public class QueryReceiptByEnterIdRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "录入ID", required = true)
    @NotBlank(message = "录入ID不能为空")
    private String enterId;

    @ApiModelProperty(value = "是否查询全部状态，true：查询全部，false：只查询状态为2（营销失败）的数据", required = true)
    @NotNull(message = "查询类型不能为空")
    private Boolean queryAll;

    public String getEnterId() {
        return enterId;
    }

    public void setEnterId(String enterId) {
        this.enterId = enterId;
    }

    public Boolean getQueryAll() {
        return queryAll;
    }

    public void setQueryAll(Boolean queryAll) {
        this.queryAll = queryAll;
    }
}