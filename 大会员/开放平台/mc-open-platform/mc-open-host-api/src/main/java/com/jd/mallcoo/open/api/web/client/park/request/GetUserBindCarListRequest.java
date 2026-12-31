package com.jd.mallcoo.open.api.web.client.park.request;

import lombok.Data;

/**
 * 获取用户绑定车牌列表请求
 */
@Data
public class GetUserBindCarListRequest {
    private Long mallID;
    private String mobile;
    private String cardNo;
}