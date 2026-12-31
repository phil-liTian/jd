package com.jd.mallcoo.mp.common.client.liteapp.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 小程序码模型
 * 对应 C#: WxaCodeResult
 */
@Data
@Accessors(chain = true)
public class WxaCodeModel {
    
    /** 图片Base64数据 */
    @JsonProperty("ImageBASE64Data")
    private String imageBASE64Data;
    
    /** 图片URL */
    private String imageUrl;
    
    /** 缓冲时间（秒） */
    private Integer bufferTime;
}