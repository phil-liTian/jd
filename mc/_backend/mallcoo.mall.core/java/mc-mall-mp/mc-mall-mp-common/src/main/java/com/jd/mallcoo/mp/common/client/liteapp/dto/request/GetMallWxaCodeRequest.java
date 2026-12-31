package com.jd.mallcoo.mp.common.client.liteapp.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取商场小程序码请求
 * 对应 C#: GetMallWxMiniAppWxaCodeRequest
 */
@Data
@Accessors(chain = true)
public class GetMallWxaCodeRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** 页面路径 */
    private String path;
    
    /** 宽度 */
    private Integer width;
}