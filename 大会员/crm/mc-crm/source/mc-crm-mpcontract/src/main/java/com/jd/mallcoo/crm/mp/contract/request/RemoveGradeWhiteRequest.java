package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * 移除降级白名单
 *
 * @author yuanchengman
 * @date 2023-02-13
 */
@ApiModel
public class RemoveGradeWhiteRequest {
    /**
     * 主键
     */
    @NotNull
    @ApiModelProperty(value = "主键")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
