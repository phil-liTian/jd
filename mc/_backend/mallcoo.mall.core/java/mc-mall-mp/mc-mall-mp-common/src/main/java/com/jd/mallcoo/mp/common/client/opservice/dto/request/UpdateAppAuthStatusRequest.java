package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 更新应用授权状态请求
 * 对应 C#: UpdateAppAuthStatusRequest
 */
@Data
@Accessors(chain = true)
public class UpdateAppAuthStatusRequest {
    
    /** 授权ID */
    private Long id;
    
    /** 授权应用ID */
    @JsonProperty("AuthAppID")
    private String authAppID;
    
    /** 状态 */
    private Integer status;
    
    /** 更新人ID */
    @JsonProperty("UpdatorID")
    private Long updatorID;
    
    /** 更新人名称 */
    @JsonProperty("Updator")
    private String updator;
}
