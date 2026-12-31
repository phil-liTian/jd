package com.jd.paas.custom.mp.contract.request.experience;

import com.jd.paas.custom.common.utils.ICustomValidate;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * 体验口令操作请求
 */
@ApiModel("体验口令操作请求")
public class ExperiencePasswordOperationRequest implements ICustomValidate {

    @NotNull(message = "口令ID不能为空")
    @ApiModelProperty(value = "口令ID", required = true)
    private Long id;

    @NotNull(message = "发布状态不能为空")
    @ApiModelProperty(value = "发布状态：1-禁用，2-启用，-1-删除", required = true)
    private Integer publishStatus;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    

    public Integer getPublishStatus() {
        return publishStatus;
    }

    public void setPublishStatus(Integer publishStatus) {
        this.publishStatus = publishStatus;
    }
    @Override
    public String validate() {
        return null;
    }
}