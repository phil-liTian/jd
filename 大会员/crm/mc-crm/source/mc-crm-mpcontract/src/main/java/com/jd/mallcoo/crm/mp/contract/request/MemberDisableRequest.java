package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 会员冻结参数
 *
 * @author YUANCHENGMAN
 * @date 2020-09-10
 */
@ApiModel("会员冻结参数")
public class MemberDisableRequest {
    /**
     * 会员id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "会员id", required = true)
    private Long id;
    /**
     * 备注
     */
    @Length(max = 150)
    @ApiModelProperty(value = "备注，不超过150个字符")
    private String remark;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
