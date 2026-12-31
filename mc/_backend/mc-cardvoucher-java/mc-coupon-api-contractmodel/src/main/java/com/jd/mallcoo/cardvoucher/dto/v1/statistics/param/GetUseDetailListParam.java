package com.jd.mallcoo.cardvoucher.dto.v1.statistics.param;

import lombok.Data;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * 核销明细列表 分页，按核销时间倒叙排列 入参
 */
@Data
public class GetUseDetailListParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必填】
     */
    private Long mallID;

    /**
     * ShopID【商户账号必填】
     */
    private Long shopID;

    /**
     * 券码（精确查询）
     */
    private String vCode;

    /**
     * 券模板ID
     */
    private Long cvrid;

    /**
     * 时间段-开始
     */
    private LocalDateTime startTime;

    /**
     * 时间段-结束
     */
    private LocalDateTime endTime;

    /**
     * 每页展示条数
     * 默认20
     */
    private Integer pageSize;

    /**
     * 页码
     */
    private Integer pageIndex;

    public GetUseDetailListParam() {
        this.pageSize = 20;
        this.pageIndex = 1;
    }
}
