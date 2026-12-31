package com.jd.mallcoo.mp.common.client.appstore.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 商场插件授权检查请求
 * 对应 C#: MallPluginIsGrantedRequest
 */
@Data
@Accessors(chain = true)
public class MallPluginIsGrantedRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** 序列号 */
    private String serialNo;
}