package com.jd.mallcoo.mp.common.client.clientuser.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * GetMallCardRequest
 * 从 C# DTO 生成的 Java DTO
 */
@Data
@Accessors(chain = true)
public class GetMallCardRequest {

    /** MallID */
    private Long MallID;

    /** UserID */
    private Long UserID;

    /** CardNO */
    private String CardNO;

    /** Mobile */
    private String Mobile;

}