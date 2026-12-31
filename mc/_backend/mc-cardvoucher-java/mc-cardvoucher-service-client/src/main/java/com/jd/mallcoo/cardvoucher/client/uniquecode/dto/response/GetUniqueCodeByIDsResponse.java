package com.jd.mallcoo.cardvoucher.client.uniquecode.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;
import java.util.List;

/**
 * 根据ID列表获取唯一码响应
 */
@Data
@Accessors(chain = true)
public class GetUniqueCodeByIDsResponse {
    private List<UniqueCodeItem> list;
    
    @Data
    @Accessors(chain = true)
    public static class UniqueCodeItem {
        private Long id;
        private String code;
        private String category;
    }
}