package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 用户冻结参数
 *
 * @author YUANCHENGMAN
 * @date 2020-09-14
 */
@ApiModel("用户冻结参数")
public class UserDisableRequest {
    /**
     * 用户id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "用户id", required = true)
    private Long userId;
    /**
     * 备注
     */
    @Length(max = 150)
    @ApiModelProperty(value = "备注，不超过150个字符")
    private String remark;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
