package com.jd.mallcoo.open.api.web.client.mall.request;

import lombok.Data;

/**
 * 获取商场业态列表V2请求
 */
@Data
public class GetMallCateListV2Request {
    private Long mallID;
    private Integer level;
    private Long parentID;
    private Integer pageIndex;
    private Integer pageSize;
}
