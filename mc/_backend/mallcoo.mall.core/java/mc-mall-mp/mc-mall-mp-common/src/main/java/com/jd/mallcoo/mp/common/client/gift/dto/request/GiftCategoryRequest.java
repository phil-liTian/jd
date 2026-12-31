package com.jd.mallcoo.mp.common.client.gift.dto.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取礼品分类列表请求
 * 对应 C#: GiftCategoryRequest
 */
@Data
@Accessors(chain = true)
public class GiftCategoryRequest {

    @JsonProperty("mid")
    private Long mallId;

    @JsonProperty("pi")
    private Integer pageIndex = 1;

    @JsonProperty("ps")
    private Integer pageSize = 50;


    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Integer getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(Integer pageIndex) {
        this.pageIndex = pageIndex;
    }

    public Integer getPageSize() {
        return pageSize;
    }

    public void setPageSize(Integer pageSize) {
        this.pageSize = pageSize;
    }
}
