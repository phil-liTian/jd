package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 授权状态模型
 * 对应 C#: Mc.OPService.ContractModel.Ali.AuthStateModel
 */
@Data
@Accessors(chain = true)
public class AuthStateModel {
    
    /** 商场ID */
    @JsonProperty("MallID")
    private Long mallID;
    
    /** 应用类型 */
    @JsonProperty("AppType")
    private Integer appType;
}
