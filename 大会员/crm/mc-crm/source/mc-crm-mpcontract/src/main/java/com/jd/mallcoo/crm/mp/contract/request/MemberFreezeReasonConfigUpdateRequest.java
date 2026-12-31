package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2021-12-02
 */
@ApiModel
public class MemberFreezeReasonConfigUpdateRequest {
    /**
     * 会员冻结原因主键
     */
    @NotNull
    @ApiModelProperty(value = "会员冻结原因主键", required = true)
    private Long id;

    /**
     * 会员冻结原因
     */
    @NotBlank
    @Length(max = 15)
    @ApiModelProperty(value = "会员冻结原因，限长15个字符", required = true)
    private String reason;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }
}
