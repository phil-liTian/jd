package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 更新应用授权请求
 * 对应 C#: UpdateAppAuthRequest
 */
@Data
@Accessors(chain = true)
public class UpdateAppAuthRequest {
    
    /** 授权ID */
    private Long id;
    
    /** 应用类型列表 */
    @JsonProperty("AppTypes")
    private List<Integer> appTypes;
    
    /** 支付宝公钥 */
    @JsonProperty("AlipayPublickKey")
    private String alipayPublicKey;
    
    /** 更新人ID */
    @JsonProperty("UpdatorID")
    private Long updatorID;
    
    /** 更新人名称 */
    @JsonProperty("Updator")
    private String updator;
}
