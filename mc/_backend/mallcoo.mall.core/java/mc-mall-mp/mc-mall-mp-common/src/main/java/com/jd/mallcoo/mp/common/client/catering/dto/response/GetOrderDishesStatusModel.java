package com.jd.mallcoo.mp.common.client.catering.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 点菜状态模型
 * 对应 C#: GetOrderDishesStatusModel
 */
@Data
@Accessors(chain = true)
public class GetOrderDishesStatusModel {
    
    /** 店铺状态列表 */
    private List<ShopOrderStatus> shopStatusList;
    
    /**
     * 店铺订单状态
     */
    @Data
    @Accessors(chain = true)
    public static class ShopOrderStatus {
        
        /** 店铺ID */
        private Long shopID;
        
        /** 是否可以点菜 */
        private Boolean canOrder;
        
        /** 状态描述 */
        private String statusDesc;
    }
}