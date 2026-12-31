package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2021-12-02
 */
@ApiModel
public class MemberFreezeReasonConfigUpdateBizStatusRequest {
    /**
     * 主键
     */
    @NotNull
    @ApiModelProperty(value = "主键", required = true)
    private Long id;

    /**
     * 逻辑状态 1:正常|2:冻结|3:删除
     */
    @InList({1, 2, 3})
    @NotNull
    @ApiModelProperty(value = "逻辑状态 1:正常|2:冻结|3:删除", required = true)
    private Integer bizStatus;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }
}
