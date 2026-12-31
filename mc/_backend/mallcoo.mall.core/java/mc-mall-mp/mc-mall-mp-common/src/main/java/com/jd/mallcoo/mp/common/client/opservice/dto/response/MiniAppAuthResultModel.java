package com.jd.mallcoo.mp.common.client.opservice.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 小程序授权结果模型
 * 对应 C#: MiniAppAuthResultModel
 */
@Data
@Accessors(chain = true)
public class MiniAppAuthResultModel {
    
    /** 授权结果 */
    private Boolean success;
    
    /** 授权信息 */
    private String authInfo;
    
    /** 错误消息 */
    private String errorMsg;
}
