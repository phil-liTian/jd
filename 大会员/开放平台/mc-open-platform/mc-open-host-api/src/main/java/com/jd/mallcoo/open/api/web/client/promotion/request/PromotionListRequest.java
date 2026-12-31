package com.jd.mallcoo.open.api.web.client.promotion.request;

import com.jd.mallcoo.open.api.web.client.promotion.response.UsedForType;
import lombok.Data;

/**
 * 获取促销列表请求
 */
@Data
public class PromotionListRequest {
    private Long mallID;
    private UsedForType usedForType;
    private Long categoryID;
    private Long subCategoryID;
    private Integer sortField;
    private Integer pageIndex;
    private Integer pageSize;
    private Integer state;
}