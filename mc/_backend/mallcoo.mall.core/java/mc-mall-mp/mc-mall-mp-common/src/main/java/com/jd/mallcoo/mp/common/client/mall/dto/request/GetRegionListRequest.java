package com.jd.mallcoo.mp.common.client.mall.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * GetRegionListRequest
 * 从 C# DTO 生成的 Java DTO
 */
@Data
@Accessors(chain = true)
public class GetRegionListRequest {

    /** ID */
    private Long id;

    /** ParentID */
    private Long parentID;

}