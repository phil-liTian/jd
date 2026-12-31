package com.jd.mallcoo.open.api.web.client.promotion.request;

import com.jd.mallcoo.open.api.web.client.promotion.response.UsedForType;
import lombok.Data;

/**
 * 获取促销分类列表请求
 */
@Data
public class PromotionCategoryListRequest {
    private Long mallID;
    private UsedForType usedForType;
    private Long parentID;
}