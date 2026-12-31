package com.jd.mallcoo.cardvoucher.client.mall.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取商场信息请求
 */
@Data
@Accessors(chain = true)
public class GetMallInfoRequest {
    private Long mallId;
}