package com.jd.mallcoo.custom.contract.dto.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2025/9/4
 */
public class NationalCategoryDto {
    /**
     * 活动名称
     */
    @JsonProperty("Name")
    private String name;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
