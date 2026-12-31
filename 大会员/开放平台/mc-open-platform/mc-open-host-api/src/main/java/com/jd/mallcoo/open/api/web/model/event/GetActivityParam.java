package com.jd.mallcoo.open.api.web.model.event;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

import javax.validation.constraints.NotNull;

/**
 * 获取活动参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetActivityParam {
    /**
     * 活动ID
     */
    @NotNull(message = "活动ID不能为空")
    @JsonProperty("ActivityID")
    private Long activityID;
}
