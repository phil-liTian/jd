package com.jd.mallcoo.custom.contract.dto.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.dto.tianhuan.nationalCoupon.NationalCategoryDto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2026-01-14
 * 根据活动ID和等级ID获取分类列表返回结果
 */
public class ActivityCategoryListDto {

    /**
     * 活动ID
     */
    @JsonProperty("ActivityId")
    @ApiModelProperty(value = "活动ID", name = "ActivityId")
    private Long activityId;

    /**
     * 分类列表
     */
    @JsonProperty("CategoryList")
    @ApiModelProperty(value = "分类列表", name = "CategoryList")
    private List<XingdongRightsCategoryDto> categoryList;

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }

    public List<XingdongRightsCategoryDto> getCategoryList() {
        return categoryList;
    }

    public void setCategoryList(List<XingdongRightsCategoryDto> categoryList) {
        this.categoryList = categoryList;
    }
}