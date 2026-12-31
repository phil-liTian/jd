package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 上传永久素材请求
 * 对应 C#: UploadForeverMediaRequest
 */
@Data
@Accessors(chain = true)
public class UploadForeverMediaRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** 媒体类型 */
    private String type;
    
    /** 文件内容(Base64) */
    private String media;
    
    /** 文件名 */
    private String fileName;

    private String fileUrl;
    
    /** 标题 */
    private String title;
    
    /** 描述 */
    private String introduction;
}
