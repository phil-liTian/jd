package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-27
 */
@ApiModel
public class CategoryBizStatusUpdateRequest {
    /**
     * 业态id
     */
    @NotNull
    @ApiModelProperty(value = "业态id", required = true)
    private Long id;
    /**
     * 状态
     */
    @NotNull
    @InList(value = {1, 2, 3})
    @ApiModelProperty(value = "状态，1-正常，2-冻结，3-删除", required = true)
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
