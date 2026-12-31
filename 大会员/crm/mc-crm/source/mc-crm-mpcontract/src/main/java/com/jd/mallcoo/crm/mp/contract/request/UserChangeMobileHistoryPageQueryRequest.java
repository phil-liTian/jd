package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 用户手机变更记录查询参数
 *
 * @author YUANCHENGMAN
 * @date 2020-09-15
 */
@ApiModel("用户手机变更记录查询参数")
public class UserChangeMobileHistoryPageQueryRequest extends PageBaseRequest {
    /**
     * 用户id
     */
    @NotNull
    @Min(1)
    private Long userId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}
