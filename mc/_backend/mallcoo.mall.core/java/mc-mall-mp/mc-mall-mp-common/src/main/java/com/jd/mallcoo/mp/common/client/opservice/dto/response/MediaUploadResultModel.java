package com.jd.mallcoo.mp.common.client.opservice.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 媒体上传结果模型
 * 对应 C#: MediaUploadResultModel
 */
@Data
@Accessors(chain = true)
public class MediaUploadResultModel {
    
    /** 媒体ID */
    private String mediaId;
    
    /** 媒体URL */
    private String url;
}
