package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 用户冻结解冻记录列表参数
 *
 * @author YUANCHENGMAN
 * @date 2020-09-14
 */
@ApiModel("用户冻结解冻记录列表参数")
public class UserBizStatusHistoryPageQueryRequest extends PageBaseRequest {
    /**
     * 用户id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "用户id", required = true)
    private Long userId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}
