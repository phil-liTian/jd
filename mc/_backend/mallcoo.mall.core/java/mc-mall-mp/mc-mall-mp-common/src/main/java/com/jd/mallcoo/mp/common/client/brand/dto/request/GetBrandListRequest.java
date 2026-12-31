package com.jd.mallcoo.mp.common.client.brand.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取品牌列表请求
 * 对应 C#: GetBrandPageListRequest
 */
@Data
@Accessors(chain = true)
public class GetBrandListRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** 页码 */
    private Integer pageIndex;
    
    /** 每页大小 */
    private Integer pageSize;
    
    /** 品牌名称（关键字） */
    private String brandName;
}