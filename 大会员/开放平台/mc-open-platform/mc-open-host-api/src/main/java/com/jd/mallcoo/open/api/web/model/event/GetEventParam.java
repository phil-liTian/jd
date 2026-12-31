package com.jd.mallcoo.open.api.web.model.event;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

import javax.validation.constraints.NotNull;

/**
 * 获取活动优惠参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetEventParam {
    /**
     * ID
     */
    @NotNull(message = "ID不能为空")
    @JsonProperty("ID")
    private Long id;
}
