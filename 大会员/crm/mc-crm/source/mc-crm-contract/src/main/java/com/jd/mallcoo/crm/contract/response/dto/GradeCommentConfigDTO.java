package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.Date;
import java.util.List;


/**
 * 升降级备注配置Response'
 */
@ApiModel(value = "升降级备注配置Response")
public class GradeCommentConfigDTO {

    /**
     * 是否开启升降级备注配置：0:否|1:是
     */
    @ApiModelProperty(value = "是否开启升降级备注配置：0:否|1:是")
    private Integer isOpenGradeComment;

    /**
     * 备注集合
     */
    @ApiModelProperty(value = "备注集合")
    private List<GradeCommentConfigItemDTO> gradeCommentConfigItemDTOS;

    public Integer getIsOpenGradeComment() {
        return isOpenGradeComment;
    }

    public void setIsOpenGradeComment(Integer isOpenGradeComment) {
        this.isOpenGradeComment = isOpenGradeComment;
    }

    public List<GradeCommentConfigItemDTO> getGradeCommentConfigItemDTOS() {
        return gradeCommentConfigItemDTOS;
    }

    public void setGradeCommentConfigItemDTOS(List<GradeCommentConfigItemDTO> gradeCommentConfigItemDTOS) {
        this.gradeCommentConfigItemDTOS = gradeCommentConfigItemDTOS;
    }
}
