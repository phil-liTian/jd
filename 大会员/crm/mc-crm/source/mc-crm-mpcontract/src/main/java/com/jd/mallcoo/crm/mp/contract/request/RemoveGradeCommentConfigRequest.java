package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * 移除升降级备注配置
 *
 * @author wangchongfei
 * @date 2023-11-23
 */
@ApiModel
public class RemoveGradeCommentConfigRequest {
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
