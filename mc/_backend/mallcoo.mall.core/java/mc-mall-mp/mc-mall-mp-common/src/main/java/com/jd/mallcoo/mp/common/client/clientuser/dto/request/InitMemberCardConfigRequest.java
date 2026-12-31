package com.jd.mallcoo.mp.common.client.clientuser.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 初始化会员卡配置请求
 * 对应 C#: MemberCardConfigInitRequest
 */
@Data
@Accessors(chain = true)
public class InitMemberCardConfigRequest {
    
    /** 商场ID */
    private Long mallID;
}