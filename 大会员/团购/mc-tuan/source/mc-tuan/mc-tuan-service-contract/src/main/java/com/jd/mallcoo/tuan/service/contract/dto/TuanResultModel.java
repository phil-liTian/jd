package com.jd.mallcoo.tuan.service.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;

@Data
public class TuanResultModel {

    /**
     * 团购ID
     */
    @Schema(description = "团购ID")
    @JsonProperty("ID")
    private long ID;

    /**
     * MallID
     */
    @Schema(description = "MallID")
    @JsonProperty("MallId")
    private long mallId;

    /**
     * 名称
     */
    @Schema(description = "名称")
    @JsonProperty("Name")
    private String name;

    /**
     * 类型
     */
    @Schema(description = "类型")
    @JsonProperty("Type")
    private Integer type;

    /**
     * 分类Id
     */
    @Schema(description = "分类Id")
    @JsonProperty("CategoryId")
    private long categoryId;

    /**
     * 市场价
     */
    @Schema(description = "市场价")
    @JsonProperty("MarketPrice")
    private BigDecimal marketPrice;

    /**
     * 团购价
     */
    @Schema(description = "团购价")
    @JsonProperty("Price")
    private BigDecimal price;

    /**
     * 拼团价
     */
    @Schema(description = "拼团价")
    @JsonProperty("GroupPrice")
    private BigDecimal groupPrice;

    /**
     * 拼主价
     */
    @Schema(description = "拼主价")
    @JsonProperty("GroupMasterPrice")
    private BigDecimal groupMasterPrice;

    /**
     * 库存
     */
    @Schema(description = "库存")
    @JsonProperty("Stock")
    private int stock;

    /**
     * 有效开始时间
     */
    @Schema(description = "有效开始时间")
    @JsonProperty("BeginTime")
    private LocalDateTime beginTime;

    /**
     * 有效结束时间
     */
    @Schema(description = "有效结束时间")
    @JsonProperty("EndTime")
    private LocalDateTime endTime;

    /**
     * 展示开始时间
     */
    @Schema(description = "展示开始时间")
    @JsonProperty("ShowBeginTime")
    private LocalDateTime showBeginTime;

    /**
     * 展示结束时间
     */
    @Schema(description = "展示结束时间")
    @JsonProperty("ShowEndTime")
    private LocalDateTime showEndTime;

    /**
     * 排序权重
     */
    @Schema(description = "排序权重")
    @JsonProperty("Weight")
    private int weight;

    /**
     * 状态
     */
    @Schema(description = "状态")
    @JsonProperty("Status")
    private Integer status;

    /**
     * 上下架状态[1|上架，0|下架]
     */
    @Schema(description = "上下架状态[1|上架，0|下架]")
    @JsonProperty("ShelfStatus")
    private Integer shelfStatus;

    /**
     * 大图
     */
    @Schema(description = "大图")
    @JsonProperty("BigImage")
    private String bigImage;

    /**
     * 小图
     */
    @Schema(description = "小图")
    @JsonProperty("SmallImage")
    private String smallImage;

    /**
     * 是否在列表展示
     */
    @Schema(description = "是否在列表展示")
    @JsonProperty("Showable")
    private boolean showable;

    /**
     * 是否支持退款
     */
    @Schema(description = "是否支持退款")
    @JsonProperty("Refundable")
    private boolean refundable;

    /**
     * 已购买人数
     */
    @Schema(description = "已购买人数")
    @JsonProperty("Saled")
    private int saled;

    /**
     * 限购
     */
    @Schema(description = "限购")
    @JsonProperty("BuyLimit")
    private int buyLimit;

    /**
     * 起购数量
     */
    @Schema(description = "起购数量")
    @JsonProperty("BuyMinLimit")
    private int buyMinLimit;

    /**
     * 需要会员卡才可购买
     */
    @Schema(description = "需要会员卡才可购买")
    @JsonProperty("NeedMallCard")
    private boolean needMallCard;

    /**
     * 团购详情
     */
    @Schema(description = "团购详情")
    @JsonProperty("TuanDetail")
    private String tuanDetail;

    /**
     * 团购须知
     */
    @Schema(description = "团购须知")
    @JsonProperty("TuanReadme")
    private String tuanReadme;

    /**
     * 团购购买等级
     */
    @Schema(description = "团购购买等级")
    @JsonProperty("MallCardIDs")
    private long[] mallCardIDs;

    /**
     * 记录创建时间
     */
    @Schema(description = "记录创建时间")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
     */
    @Schema(description = "记录创建人ID")
    @JsonProperty("CreateID")
    private long createID;

    /**
     * 创建人
     */
    @Schema(description = "创建人")
    @JsonProperty("Creator")
    private String creator;

    /**
     * 最后一次修改时间
     */
    @Schema(description = "最后一次修改时间")
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Schema(description = "修改人ID")
    @JsonProperty("UpdateID")
    private long updateID;

    /**
     * 修改人
     */
    @Schema(description = "修改人")
    @JsonProperty("Updator")
    private String updator;

    /**
     * 团购URL
     */
    @Schema(description = "团购URL")
    @JsonProperty("TuanUrl")
    private String tuanUrl;

    /**
     * 是否支持动态抵扣积分
     */
    @Schema(description = "是否支持动态抵扣积分")
    @JsonProperty("IsAllowDynamicDeduct")
    private boolean isAllowDynamicDeduct;

    /**
     * 是否支持积分抵扣
     */
    @Schema(description = "是否支持积分抵扣")
    @JsonProperty("IsAllowScoreDeduct")
    private boolean isAllowScoreDeduct;

    /**
     * 最多使用积分
     */
    @Schema(description = "最多使用积分")
    @JsonProperty("MaxDeductScore")
    private long maxDeductScore;

    /**
     * 最小抵现积分
     */
    @Schema(description = "最小抵现积分")
    @JsonProperty("MinDeductScore")
    private long minDeductScore;

    /**
     * 团购价需支付金额
     */
    @Schema(description = "团购价需支付金额")
    @JsonProperty("TuanPayAmount")
    private BigDecimal tuanPayAmount;

    /**
     * 拼团价需支付金额
     */
    @Schema(description = "拼团价需支付金额")
    @JsonProperty("GroupPayAmount")
    private BigDecimal groupPayAmount;

    /**
     * 团购价需支付积分
     */
    @Schema(description = "团购价需支付积分")
    @JsonProperty("TuanPayScore")
    private long tuanPayScore;

    /**
     * 拼团价需支付积分
     */
    @Schema(description = "拼团价需支付积分")
    @JsonProperty("GroupPayScore")
    private long groupPayScore;

    /**
     * 拼主价需支付金额
     */
    @Schema(description = "拼主价需支付金额")
    @JsonProperty("GroupMasterPayAmount")
    private BigDecimal groupMasterPayAmount;

    /**
     * 拼主价需支付积分
     */
    @Schema(description = "拼主价需支付积分")
    @JsonProperty("GroupMasterPayScore")
    private long groupMasterPayScore;

    /**
     * 是否兼容全积分支付，用于兼容老版本积分支付
     */
    @Schema(description = "是否兼容全积分支付，用于兼容老版本积分支付")
    @JsonProperty("IsCompatFullScore")
    private boolean isCompatFullScore;
}