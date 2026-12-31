package com.jd.mallcoo.mp.common.client.hui.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取活动分类列表请求
 * 对应 hui-service: Promotion/GetCategoryTypeList 入参
 */
@Data
@Accessors(chain = true)
public class GetCategoryTypeListRequest {

    /** 商场ID */
    private Long MallID;

    /** 父分类ID，根节点为0 */
    private Long ParentID;

    /** 用途类型 1:活动 2:优惠 */
    private Integer UsedForType;
}
