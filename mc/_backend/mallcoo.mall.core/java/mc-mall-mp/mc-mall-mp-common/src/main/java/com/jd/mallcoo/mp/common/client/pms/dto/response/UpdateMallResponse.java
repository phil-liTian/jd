package com.jd.mallcoo.mp.common.client.pms.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 更新商场响应
 * 对应 C#: UpdateMallResponse
 */
@Data
@Accessors(chain = true)
public class UpdateMallResponse {
    
    /** 是否成功 */
    private Boolean success;
    
    /** 消息 */
    private String message;
}