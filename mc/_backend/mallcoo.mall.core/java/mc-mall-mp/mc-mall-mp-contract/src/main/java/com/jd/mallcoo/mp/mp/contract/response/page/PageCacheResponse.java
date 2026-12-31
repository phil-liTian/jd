package com.jd.mallcoo.mp.mp.contract.response.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 页面缓存响应DTO
 * 对应 getPageCache, getPageJsonCache 返回
 */
@Data
@Schema(description = "页面缓存响应")
public class PageCacheResponse {
    
    @Schema(description = "缓存是否有效")
    private Boolean cacheValid;
    
    @Schema(description = "缓存数据")
    private String cacheData;
    
    @Schema(description = "缓存时间戳")
    private Long cacheTimestamp;
    
    @Schema(description = "缓存版本")
    private String cacheVersion;
    
    @Schema(description = "是否强制刷新")
    private Boolean forceRefresh;
}
