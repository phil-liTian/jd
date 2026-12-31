package com.jd.mallcoo.mp.common.client.meituan.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * AppKey模型
 * 对应 C#: AppKeyModel
 */
@Data
@Accessors(chain = true)
public class AppKeyModel {
    
    /** ID */
    private Long id;
    
    /** 商场ID */
    private Long mallID;
    
    /** 公钥 */
    private String publicKey;
    
    /** 回调会话 */
    private String callbackSession;
    
    /** 刷新会话 */
    private String refreshSession;
    
    /** 会话状态 */
    private Integer sessionStatus;
    
    /** 状态 */
    private Integer status;
    
    /** 剩余刷新次数 */
    private Integer remainRefreshCount;
    
    /** BID */
    private String bid;
    
    /** 是否过期 */
    private Boolean isExpired;
}