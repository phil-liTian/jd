package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取预授权码请求
 * 对应 C#: GetPreAuthcodeRequest
 */
@Data
@Accessors(chain = true)
public class GetPreAuthcodeRequest {
    
    /** 商场ID */
    private Long mallID;
}
