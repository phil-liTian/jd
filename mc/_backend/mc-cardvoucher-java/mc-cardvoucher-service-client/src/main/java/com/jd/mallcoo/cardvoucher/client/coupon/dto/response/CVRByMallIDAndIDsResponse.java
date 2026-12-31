package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;
import java.util.List;

/**
 * 根据商场ID和ID列表获取响应
 */
@Data
@Accessors(chain = true)
public class CVRByMallIDAndIDsResponse {
    private List<CVRItem> list;
    
    @Data
    @Accessors(chain = true)
    public static class CVRItem {
        private Long id;
        private String vCode;
        private String couponName;
    }
}