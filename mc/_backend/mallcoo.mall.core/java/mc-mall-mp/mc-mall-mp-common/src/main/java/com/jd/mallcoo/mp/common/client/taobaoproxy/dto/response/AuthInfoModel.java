package com.jd.mallcoo.mp.common.client.taobaoproxy.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 授权信息模型
 * 对应 C#: TaobaoAuthInfo
 */
@Data
@Accessors(chain = true)
public class AuthInfoModel {
    
    /** ID */
    private Long id;
    
    /** 商场ID */
    private Long mallID;
    
    /** 授权状态 */
    private Integer authStatus;
    
    /** 授权时间 */
    private String authTime;
    
    /** 是否已授权 */
    private Boolean isAuthorized;
    
    /** 淘宝用户昵称 */
    private String taobaoUserNick;
}