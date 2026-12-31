package com.jd.mallcoo.mp.common.client.mall.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 获取系统功能资源列表请求
 * 对应 C#: GetSysfunctionResListRequest
 */
@Data
@Accessors(chain = true)
public class GetSysfunctionResListRequest {
    
    /** 资源ID列表 */
    private List<Long> resIDList;
}