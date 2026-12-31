package com.jd.mallcoo.cardvoucher.dto.v1.statistics.param;

import lombok.Data;

import java.io.Serializable;

/**
 * 获取券核销统计列表（分页，支持按照券名称来查询） 入参
 */
@Data
public class GetUseStatisticsListParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必传】
     */
    private Long mallID;

    /**
     * 商户ID【商户账号必传】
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

    /**
     * 券名称查询（支持模糊查询）
     */
    private String name;

    public GetUseStatisticsListParam() {
        this.pageSize = 20;
        this.pageIndex = 1;
    }
}
