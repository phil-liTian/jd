package com.jdd.mallcoo.risk.control.mp.contract.request;

import com.jdd.mallcoo.risk.control.common.PageParam;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2020-12-08
 */
@ApiModel
public class RiskUserHistoryPageRequest extends PageParam {

    /**
     * 用户id
     */
    //@NotNull
    @Min(1)
    @ApiModelProperty(value = "集团ID", required = true)
    private Long groupId;

    /**
     * 用户id
     */
    //@NotNull
    @Min(0)
    @ApiModelProperty(value = "用户id", required = true)
    private Long userId;


    @ApiModelProperty(value = "手机号码", required = true)
    private String mobile;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}
