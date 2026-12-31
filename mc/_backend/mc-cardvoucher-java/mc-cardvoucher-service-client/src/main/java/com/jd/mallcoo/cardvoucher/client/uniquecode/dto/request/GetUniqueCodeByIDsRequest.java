package com.jd.mallcoo.cardvoucher.client.uniquecode.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;
import java.util.List;

/**
 * 根据ID列表获取唯一码请求
 */
@Data
@Accessors(chain = true)
public class GetUniqueCodeByIDsRequest {
    private String uCodeType;
    private List<Long> ids;
    private String category;
}