package com.jd.mallcoo.mp.common.client.custom.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 商场扩展配置模型
 * 对应 C#: MallExtentionConfigModel
 */
@Data
@Accessors(chain = true)
public class MallExtentionConfigModel {
    
    /** 商场ID */
    private Long mallID;
    
    /** 配置项1 */
    private String configItem1;
    
    /** 配置项2 */
    private String configItem2;
    
    /** 扩展配置JSON */
    private String extConfigJson;
}