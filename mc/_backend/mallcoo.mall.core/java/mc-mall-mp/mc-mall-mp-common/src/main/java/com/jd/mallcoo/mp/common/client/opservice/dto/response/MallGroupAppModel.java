package com.jd.mallcoo.mp.common.client.opservice.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 商场组应用模型
 * 对应 C#: MallGroupAppModel
 */
@Data
@Accessors(chain = true)
public class MallGroupAppModel {
    
    /** 应用ID */
    private String appID;
    
    /** 应用名称 */
    private String appName;
    
    /** 应用类型 */
    private Integer appType;
    
    /** 自定义名称 */
    private String customName;
    
    /** 状态 */
    private Integer status;
}
