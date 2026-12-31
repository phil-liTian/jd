package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 升降级备注配置item
 */
@ApiModel(value = "升降级备注配置item")
public class GradeCommentConfigItemDTO {
    /**
     * 主键
     */
    @ApiModelProperty(value = "id")
    private Long id;

    /**
     * 备注内容
     */
    @ApiModelProperty(value = "清零详情")
    private String comment;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getComment() {
        return comment;
    }

    public void setComment(String comment) {
        this.comment = comment;
    }
}
