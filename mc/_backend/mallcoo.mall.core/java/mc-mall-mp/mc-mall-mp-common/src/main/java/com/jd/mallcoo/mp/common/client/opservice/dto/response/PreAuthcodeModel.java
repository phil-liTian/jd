package com.jd.mallcoo.mp.common.client.opservice.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 预授权码模型
 * 对应 C#: PreAuthcodeModel
 */
@Data
@Accessors(chain = true)
public class PreAuthcodeModel {
    
    /** 开放平台应用ID */
    private String openAppID;
    
    /** 预授权码 */
    private String preAuthCode;
    
    /** 过期时间 */
    private Integer expiresIn;
}
