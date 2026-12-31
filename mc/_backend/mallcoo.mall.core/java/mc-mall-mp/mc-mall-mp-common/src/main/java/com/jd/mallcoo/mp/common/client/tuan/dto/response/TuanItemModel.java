package com.jd.mallcoo.mp.common.client.tuan.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

import java.time.LocalDateTime;

/**
 * 团购项模型
 * 对应 C#: TuanItemModel
 */
@Data
@Accessors(chain = true)
public class TuanItemModel {

    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
     */
    @JsonProperty("CreateID")
    private Long createID;

    /**
     * 创建人
     */
    @JsonProperty("Creator")
    private String creator;

    /**
     * 最后一次修改时间
     */
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @JsonProperty("UpdateID")
    private Long updateID;

    /**
     * 修改人
     */
    @JsonProperty("Updator")
    private String updator;

    /**
     * 团购ID
     */
    @JsonProperty("ID")
    private Long id;

    /**
     * MallID
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 类型
     */
    @JsonProperty("Type")
    private Integer type;

    /**
     * 分类Id
     */
    @JsonProperty("CategoryID")
    private Long categoryID;

    /**
     * 市场价
     */
    @JsonProperty("MarketPrice")
    private Double marketPrice;

    /**
     * 团购价
     */
    @JsonProperty("Price")
    private Double price;

    /**
     * 拼团价
     */
    @JsonProperty("GroupPrice")
    private Double groupPrice;

    /**
     * 拼主价
     */
    @JsonProperty("GroupMasterPrice")
    private Double groupMasterPrice;

    /**
     * 库存
     */
    @JsonProperty("Stock")
    private Integer stock;

    /**
     * 有效开始时间
     */
    @JsonProperty("BeginTime")
    private LocalDateTime beginTime;

    /**
     * 有效结束时间
     */
    @JsonProperty("EndTime")
    private LocalDateTime endTime;

    /**
     * 展示开始时间
     */
    @JsonProperty("ShowBeginTime")
    private LocalDateTime showBeginTime;

    /**
     * 展示结束时间
     */
    @JsonProperty("ShowEndTime")
    private LocalDateTime showEndTime;

    /**
     * 排序权重
     */
    @JsonProperty("Weight")
    private Integer weight;

    /**
     * 状态
     */
    @JsonProperty("Status")
    private Integer status;

    /**
     * 上下架状态[1|上架，0|下架]
     */
    @JsonProperty("ShelfStatus")
    private Integer shelfStatus;

    /**
     * 大图
     */
    @JsonProperty("BigImage")
    private String bigImage;

    /**
     * 小图
     */
    @JsonProperty("SmallImage")
    private String smallImage;

    /**
     * 是否在列表展示
     */
    @JsonProperty("Showable")
    private Boolean showable;

    /**
     * 是否支持退款
     */
    @JsonProperty("Refundable")
    private Boolean refundable;

    /**
     * 已购买人数
     */
    @JsonProperty("Saled")
    private Integer saled;

    /**
     * 限购
     */
    @JsonProperty("BuyLimit")
    private Integer buyLimit;

    /**
     * 起购数量
     */
    @JsonProperty("BuyMinLimit")
    private Integer buyMinLimit;

    /**
     * 需要会员卡才可购买
     */
    @JsonProperty("NeedMallCard")
    private Boolean needMallCard;

    /**
     * 团购详情
     */
    @JsonProperty("TuanDetail")
    private String tuanDetail;

    /**
     * 团购须知
     */
    @JsonProperty("TuanReadme")
    private String tuanReadme;

    /**
     * 团购购买等级
     */
    @JsonProperty("MallCardIDs")
    private Long[] mallCardIDs;

    /**
     * 团购URL
     */
    @JsonProperty("TuanUrl")
    private String tuanUrl;

    /**
     * 是否支持动态抵扣积分
     */
    @JsonProperty("AllowDynamicDeduct")
    private Boolean allowDynamicDeduct;

    /**
     * 是否支持积分抵扣
     */
    @JsonProperty("AllowScoreDeduct")
    private Boolean allowScoreDeduct;

    /**
     * 最多使用积分
     */
    @JsonProperty("MaxDeductScore")
    private Long maxDeductScore;

    /**
     * 最小抵现积分
     */
    @JsonProperty("MinDeductScore")
    private Long minDeductScore;

    /**
     * 团购价需支付金额
     */
    @JsonProperty("TuanPayAmount")
    private Double tuanPayAmount;

    /**
     * 拼团价需支付金额
     */
    @JsonProperty("GroupPayAmount")
    private Double groupPayAmount;

    /**
     * 团购价需支付积分
     */
    @JsonProperty("TuanPayScore")
    private Long tuanPayScore;

    /**
     * 拼团价需支付积分
     */
    @JsonProperty("GroupPayScore")
    private Long groupPayScore;

    /**
     * 拼主价需支付金额
     */
    @JsonProperty("GroupMasterPayAmount")
    private Double groupMasterPayAmount;

    /**
     * 拼主价需支付积分
     */
    @JsonProperty("GroupMasterPayScore")
    private Long groupMasterPayScore;

    /**
     * 是否兼容全积分支付，用于兼容老版本积分支付
     */
    @JsonProperty("CompatFullScore")
    private Boolean compatFullScore;
}
