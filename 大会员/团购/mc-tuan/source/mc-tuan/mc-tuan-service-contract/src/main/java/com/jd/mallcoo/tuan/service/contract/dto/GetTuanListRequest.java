package com.jd.mallcoo.tuan.service.contract.dto;

import lombok.Data;

import java.time.LocalDateTime;

@Data
public class GetTuanListRequest {
    /**
     * 商城ID
     */
    private long mallId;

    /**
     * 开始时间
     */
    private String beginTime;

    /**
     * 结束时间
     */
    private String endTime;

    /**
     * 展示开始时间
     */
    private String showBeginTime;

    /**
     * 展示结束时间
     */
    private String showEndTime;

    /**
     * 关键词
     */
    private String keyword;

    /**
     * 商品ID
     */
    private Long id;

    /**
     * 商品分类
     */
    private Long category;

    /**
     * 商品类型
     */
    private Integer type;

    /**
     * 是否启用分润
     */
    private Boolean enableShareProfit;

    private int pageIndex = 1;
    private int pageSize = 10;
}
