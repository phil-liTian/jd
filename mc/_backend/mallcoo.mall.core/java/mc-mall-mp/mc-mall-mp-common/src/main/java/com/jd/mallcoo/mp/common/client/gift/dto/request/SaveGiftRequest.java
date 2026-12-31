package com.jd.mallcoo.mp.common.client.gift.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

import java.math.BigDecimal;

/**
 * 保存礼品请求
 */
@Data
@Accessors(chain = true)
public class SaveGiftRequest {
    
    /** 礼品ID（新增时为null） */
    private Long id;
    
    /** 商场ID */
    private Long mallID;
    
    /** 礼品名称 */
    private String name;
    
    /** 分类ID */
    private Long categoryID;
    
    /** 库存数量 */
    private Integer stockCount;
    
    /** 支付方式 */
    private Integer payType;
    
    /** 所需积分 */
    private BigDecimal bonus;
    
    /** 所需现金 */
    private BigDecimal payMoney;
    
    /** 物流方式 */
    private Integer expressType;
    
    /** 状态 */
    private Integer status;
    
    /** 创建人ID */
    private Long creatorID;
    
    /** 创建人名称 */
    private String creator;
}
