package com.jd.paas.custom.mp.contract.response.dto;

import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/17 16:01
 * @Desc TODO
 */
@Data
public class ShopDto {

    public ShopDto(){}
    public ShopDto(long shopID, String shopName,String shopCode) {
        this.shopID = shopID;
        this.shopName = shopName;
        this.shopCode = shopCode;
    }
    /**
     * 商户ID
      */
    private long shopID ;
    /**
     * 商户名称
      */
    private String shopName ;

    /**
     * 商户编码
     */
    private String shopCode;
}
