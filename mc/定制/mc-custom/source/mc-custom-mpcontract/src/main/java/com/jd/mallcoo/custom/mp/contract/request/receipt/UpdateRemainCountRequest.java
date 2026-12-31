package com.jd.mallcoo.custom.mp.contract.request.receipt;

import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * 更新剩余量请求
 */
@ApiModel(value = "更新剩余量请求")
public class UpdateRemainCountRequest extends BaseIdRequest {

    @ApiModelProperty(value = "正数表示增加，负数表示减少，如：10表示增加10，-10表示减少10", required = true)
    @NotNull(message = "剩余量变更数量不能为空")
    private Integer remainCountChange;

    public Integer getRemainCountChange() {
        return remainCountChange;
    }

    public void setRemainCountChange(Integer remainCountChange) {
        this.remainCountChange = remainCountChange;
    }
}