package com.jd.mallcoo.cardvoucher.dto.v1.statistics.param;

import lombok.Data;

import java.io.Serializable;

/**
 * 撤销核销记录列表（分页） 入参
 */
@Data
public class GetCancelUseListParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 商户ID
     */
    private Long shopID;

    /**
     * 每页展示条数
     * 默认20
     */
    private Integer pageSize;

    /**
     * 当前页码
     * 默认1
     */
    private Integer pageIndex;

    public GetCancelUseListParam() {
        this.pageSize = 20;
        this.pageIndex = 1;
        this.shopID = 0L;
    }
}
