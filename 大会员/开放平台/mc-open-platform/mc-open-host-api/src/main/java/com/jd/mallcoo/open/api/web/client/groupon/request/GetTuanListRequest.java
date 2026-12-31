package com.jd.mallcoo.open.api.web.client.groupon.request;

import lombok.Data;

/**
 * 获取团购列表请求
 */
@Data
public class GetTuanListRequest {
    private Long mallID;
    private Long categoryID;
    private Integer pageIndex;
    private Integer pageSize;
    private String tuanType;  // 团购类型字符串
}