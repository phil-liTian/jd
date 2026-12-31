package com.jd.mallcoo.mp.common.client.taobaoproxy.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取授权信息请求
 * 对应 C#: RequestModel
 */
@Data
@Accessors(chain = true)
public class GetAuthInfoRequest {
    
    /** 商场ID */
    private Long mallID;
}