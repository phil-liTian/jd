package com.jd.mallcoo.mp.common.client.opservice.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 微信二维码模型
 * 对应 C#: WxQrInfo
 */
@Data
@Accessors(chain = true)
public class WxQrCodeModel {

    private String pqrid;

    /** 二维码ID */
    private Long qrID;
    
    /** 二维码字符串 */
    private String qrString;
    
    /** 过期时间 */
    private Long expireSeconds;
    
    /** 二维码URL */
    private String url;
}
