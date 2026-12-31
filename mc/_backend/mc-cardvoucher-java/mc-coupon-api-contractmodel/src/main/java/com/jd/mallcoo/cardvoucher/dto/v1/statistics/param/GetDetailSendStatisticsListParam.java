package com.jd.mallcoo.cardvoucher.dto.v1.statistics.param;

import lombok.Data;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * 券发放统计明细（分页，每日发放明细） 入参
 */
@Data
public class GetDetailSendStatisticsListParam implements Serializable {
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
     * 券模板ID【必传】
     */
    private Long cvrid;

    /**
     * 每页展示条数
     * 默认20
     */
    private Integer pageSize;

    /**
     * 页码
     */
    private Integer pageIndex;

    /**
     * 发放开始日期
     * 有值查此日期范围的，与结束日期配套
     */
    private LocalDateTime startTime;

    /**
     * 发券结束日期
     * 有值查此日期范围的，与开始日期配套
     */
    private LocalDateTime endTime;

    public GetDetailSendStatisticsListParam() {
        this.pageSize = 20;
        this.pageIndex = 1;
    }
}
