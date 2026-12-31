package com.jd.mallcoo.mp.common.client.opservice.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 应用类型模型
 * 对应 C#: AliAppTypeModel
 */
@Data
@Accessors(chain = true)
public class AppTypeModel {
    
    /** 应用类型 */
    @JsonProperty("AppType")
    private Integer appType;
    
    /** 应用类型名称 */
    @JsonProperty("TypeName")
    private String typeName;
    
    /** 描述 */
    private String description;
    
    /** 是否单商场 */
    @JsonProperty("IsSingle")
    private Boolean isSingle;
    
    /** 是否支持多商场 */
    @JsonProperty("IsSupportMoreMall")
    private Boolean isSupportMoreMall;
    
    /** 是否冲突其他业务类型 */
    @JsonProperty("IsConflictOtherAppType")
    private Boolean isConflictOtherAppType;
    
    /** 是否需要支付宝PID */
    @JsonProperty("NeedAlipayPID")
    private Boolean needAlipayPID;
}
