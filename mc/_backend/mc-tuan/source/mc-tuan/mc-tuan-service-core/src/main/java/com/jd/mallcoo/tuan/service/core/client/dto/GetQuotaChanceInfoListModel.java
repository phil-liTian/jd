package com.jd.mallcoo.tuan.service.core.client.dto;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

@Data
public class GetQuotaChanceInfoListModel {

    /**
     * 团购ID
     */
    @Schema(description = "团购ID")
    private long Id;

    /**
     * 名称
     */
    @Schema(description = "名称")
    private String name;

    /**
     *
     */
    @Schema(description = "")
    private long mallId;

    /**
     * 活动分类
     */
    @Schema(description = "活动分类")
    private Integer type;

    /**
     * 标签名称
     */
    @Schema(description = "标签名称")
    private String tagName;

    /**
     * 参加活动商品数量
     */
    @Schema(description = "参加活动商品数量")
    private int goodsNumber;

    /**
     * 创建时间
     */
    @Schema(description = "创建时间")
    private LocalDateTime createTime;
}
