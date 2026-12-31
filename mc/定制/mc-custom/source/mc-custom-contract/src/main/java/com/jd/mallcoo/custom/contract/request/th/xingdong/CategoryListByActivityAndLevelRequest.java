package com.jd.mallcoo.custom.contract.request.th.xingdong;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.data.mongodb.core.aggregation.ArrayOperators;

import javax.validation.constraints.NotNull;

/**
 * @author liuxiaoqing45
 * @date 2026-01-14
 * 根据活动ID和等级ID获取分类列表请求
 */
@ApiModel(description = "根据活动ID和等级ID获取分类列表请求")
public class CategoryListByActivityAndLevelRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "活动ID", required = true)
    @NotNull(message = "活动ID不能为空")
    private Long activityId;

    @ApiModelProperty(value = "等级ID", required = true)
    @NotNull(message = "等级ID不能为空")
    private Integer level;

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }

    public Integer getLevel() {
        return level;
    }

    public void setLevel(Integer level) {
        this.level = level;
    }
}