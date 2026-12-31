package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 获取应用授权列表请求
 * 对应 C#: GetAppAuthListRequest
 */
@Data
@Accessors(chain = true)
public class GetAppAuthListRequest {
    
    /** 商场ID */
    @JsonProperty("MallID")
    private Long mallID;
    
    /** 应用类型列表 */
    @JsonProperty("AppTypes")
    private List<Integer> appTypeList;

    private Integer status;
}
