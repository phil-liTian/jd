package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import lombok.Data;

import java.io.Serializable;

/**
 * 查询当前商场可以使用的券列表入参
 */
@Data
public class QueryShopVerifyCouponParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 核销商户ID
     */
    private Long operatorShopID;

    /**
     * 手机号码
     */
    private String mobile;

    /**
     * 验证码
     */
    private String vCode;

    /**
     * 每页展示数量
     */
    private Integer pageSize;

    /**
     * 页码
     */
    private Integer pageIndex;

    public QueryShopVerifyCouponParam() {
        this.pageSize = 10;
        this.pageIndex = 1;
    }
}
