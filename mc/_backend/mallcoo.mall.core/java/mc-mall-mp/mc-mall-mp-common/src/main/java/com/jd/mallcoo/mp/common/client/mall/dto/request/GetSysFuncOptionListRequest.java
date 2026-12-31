package com.jd.mallcoo.mp.common.client.mall.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取系统功能选项列表请求
 * 对应 C#: GetSysFuncOptionListRequest
 */
@Data
@Accessors(chain = true)
public class GetSysFuncOptionListRequest {
    
    /** 商场ID */
    private Long mallID;
}