package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 升降级条件
 *
 * @author YUANCHENGMAN
 * @date 2020-09-03
 */
@ApiModel("升降级条件")
public class GradeChangeAvailableConditionDTO {
    /**
     * 条件名称
     */
    @ApiModelProperty(value = "条件名称")
    private String name;

    /**
     * 条件值
     */
    @ApiModelProperty(value = "条件值")
    private Integer value;

    /**
     * 子条件
     */
    @ApiModelProperty(value = "子条件")
    private List<GradeChangeAvailableConditionDTO> children;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getValue() {
        return value;
    }

    public void setValue(Integer value) {
        this.value = value;
    }

    public List<GradeChangeAvailableConditionDTO> getChildren() {
        return children;
    }

    public void setChildren(List<GradeChangeAvailableConditionDTO> children) {
        this.children = children;
    }
}
