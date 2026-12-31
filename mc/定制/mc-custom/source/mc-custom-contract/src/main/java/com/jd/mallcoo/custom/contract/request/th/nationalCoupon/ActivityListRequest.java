package com.jd.mallcoo.custom.contract.request.th.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-08-19
 */
public class ActivityListRequest extends BasePageRequest {

    /**
     * 分类id
     */
    @JsonProperty("CategoryId")
    @ApiModelProperty(value = "分类id",name = "CategoryId")
    private  long categoryId;

    public long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(long categoryId) {
        this.categoryId = categoryId;
    }
}
