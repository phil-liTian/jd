package com.jd.mallcoo.cardvoucher.dto.v1.statistics.param;

import lombok.Data;

import java.io.Serializable;

/**
 * 券发放统计数量（分页，每日/每月 数量统计） 入参
 */
@Data
public class GetCountSendStatisticsListParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商户ID【必传】
     */
    private Long mallID;

    /**
     * 商户ID【商户账号必传】
     */
    private Long shopID;

    /**
     * 券模板ID【必传】
     */
    private Long cvrid;

    /**
     * 展示方式（1：每日发券量，2：每月发券量）
     * 默认为1
     */
    private Integer type;

    /**
     * 每页显示条数
     * 默认20
     */
    private Integer pageSize;

    /**
     * 当前页码（首页请传1）
     * 默认1
     */
    private Integer pageIndex;

    public GetCountSendStatisticsListParam() {
        this.type = 1;
        this.pageSize = 20;
        this.pageIndex = 1;
    }
}
