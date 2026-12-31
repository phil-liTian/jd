package com.jd.mallcoo.invitelease.mp.contract.response.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.common.enums.lease.LeaseDateLimitType;
import com.jd.mallcoo.invitelease.common.enums.lease.LeaseItemModelStatus;
import com.jd.mallcoo.invitelease.mp.contract.response.leaseoa.StockAddressModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.util.List;

 /**
  * 租借物品信息模型
  * 对应 C# LeaseItemModel
  */
@Data
@Schema(description = "租借物品信息模型，对应 C# LeaseItemModel")
public class LeaseItemInfoModel {

    /**
     * 物品ID
     */
    @JsonProperty("ID")
    @Schema(description = "物品ID")
    private Long id;

    /**
     * 该用户借了多少个
     */
    @JsonProperty("count")
    @Schema(description = "该用户借了多少个")
    private Integer count;

    /**
     * 近期时间
     */
    @JsonProperty("NearTime")
    @Schema(description = "近期时间")
    private String nearTime;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 物品名称
     */
    @JsonProperty("Name")
    @Schema(description = "物品名称")
    private String name;

    /**
     * 库存
     */
    @JsonProperty("Inventory")
    @Schema(description = "库存")
    private Integer inventory;

    /**
     * 总投放库存
     */
    @JsonProperty("InventoryCount")
    @Schema(description = "总投放库存")
    private Integer inventoryCount;

    /**
     * 总预约数量-预约成功/取消时更新
     */
    @JsonProperty("ReservationCount")
    @Schema(description = "总预约数量-预约成功/取消时更新")
    private Integer reservationCount;

    /**
     * 是否在列表显示
     */
    @JsonProperty("IsShow")
    @Schema(description = "是否在列表显示")
    private boolean isShow;

    /**
     * 状态
     */
    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    /**
     * 押金金额
     */
    @JsonProperty("Amount")
    @Schema(description = "押金金额")
    private Double amount;

    /**
     * 不同卡级押金金额
     */
    @JsonProperty("CardLevelAmountList")
    @Schema(description = "不同卡级押金金额")
    private List<CardLevelMoneyModel> cardLevelAmountList;

    /**
     * 单人重复租借数
     */
    @JsonProperty("LeaseLimit")
    @Schema(description = "单人重复租借数")
    private Integer leaseLimit;

    /**
     * 租借期限-天
     */
    @JsonProperty("LeaseDateLimit")
    @Schema(description = "租借期限-天")
    private Integer leaseDateLimit;

    /**
     * 租借期限-时间 (C# TimeSpan 格式字符串，如 "6.22:00:00" 或 "22:00:00")
     */
    @JsonProperty("LeaseTimeLimit")
    @Schema(description = "租借期限-时间 (C# TimeSpan 格式字符串)")
    private String leaseTimeLimit;

    /**
     * 提前关闭预约入口-分钟
     */
    @JsonProperty("LeaseTimeLimitNear")
    @Schema(description = "提前关闭预约入口-分钟")
    private Integer leaseTimeLimitNear;

    /**
     * 排序权重
     */
    @JsonProperty("Rank")
    @Schema(description = "排序权重")
    private Integer rank;

    /**
     * 图片
     */
    @JsonProperty("Image")
    @Schema(description = "图片")
    private String image;

    /**
     * 创建人ID
     */
    @JsonProperty("CreatorID")
    @Schema(description = "创建人ID")
    private Long creatorID;

    /**
     * 创建人
     */
    @JsonProperty("Creator")
    @Schema(description = "创建人")
    private String creator;

    /**
     * 修改人ID
     */
    @JsonProperty("UpdatorID")
    @Schema(description = "修改人ID")
    private Long updatorID;

    /**
     * 修改人
     */
    @JsonProperty("Updator")
    @Schema(description = "修改人")
    private String updator;

    /**
     * 物品租借期限类型
     */
    @JsonProperty("DateLimitType")
    @Schema(description = "物品租借期限类型")
    private Integer dateLimitType;

    /**
     * 物品租借期限-有效期的小时数
     */
    @JsonProperty("LeaseTimeLimitEF")
    @Schema(description = "物品租借期限-有效期的小时数")
    private Double leaseTimeLimitEF;

    /**
     * 库存分配
     */
    @JsonProperty("StockAddressList")
    @Schema(description = "库存分配")
    private List<StockAddressModel> stockAddressList;

    /**
     * 积分抵扣现金是否开启
     */
    @JsonProperty("IsOpenBonusExchange")
    @Schema(description = "积分抵扣现金是否开启")
    private boolean isOpenBonusExchange;

    /**
     * 服务费
     */
    @JsonProperty("ServiceCharge")
    @Schema(description = "服务费")
    private ServiceChargeModel serviceCharge;

    /**
     * 元/半小时， 不足半小时不收费
     */
    @JsonProperty("OverTimeMoney")
    @Schema(description = "元/半小时， 不足半小时不收费")
    private BigDecimal overTimeMoney;

    /**
     * 是否开启会员专享
     */
    @JsonProperty("IsOpenMemberCardConfig")
    @Schema(description = "是否开启会员专享")
    private boolean isOpenMemberCardConfig;

    /**
     * 会员专享 卡等级配置
     */
    @JsonProperty("MemberCardConfigList")
    @Schema(description = "会员专享 卡等级配置")
    private List<MemberCardConfigModel> memberCardConfigList;

    /**
     * 租借物品说明
     */
    @JsonProperty("ItemRemark")
    @Schema(description = "租借物品说明")
    private String itemRemark;

    /**
     * 引导升级页地址
     */
    @JsonProperty("UpgradeUrl")
    @Schema(description = "引导升级页地址")
    private String upgradeUrl;

    /**
     * 物品报失退货租借机会
     */
    @JsonProperty("IsLossReturned")
    @Schema(description = "物品报失退货租借机会")
    private boolean isLossReturned;
    /**
     * 会员卡样ID
     */
    @JsonProperty("CardTypeID")
    @Schema(description = "会员卡样ID")
    private Long cardTypeID;

    /**
     * 积分兑换比例 1元=100积分默认
     */
    @JsonProperty("BonusExchange")
    @Schema(description = "积分兑换比例 1元=100积分默认")
    private Integer bonusExchange;

    /**
     * 判断当前会员是否可以专享
     */
    @JsonProperty("IsForVIP")
    @Schema(description = "判断当前会员是否可以专享")
    private boolean isForVIP;

    /**
     * 使用费配置模型
     */
    @Data
    @Schema(description = "使用费配置模型")
    public static class ServiceChargeModel {

        /**
         * 0 按次 元
         * 1 按时长 元/半小时
         */
        @JsonProperty("ServiceType")
        @Schema(description = "0 按次 元 1 按时长 元/半小时")
        private Integer serviceType;

        /**
         * 金额
         */
        @JsonProperty("Money")
        @Schema(description = "金额")
        private BigDecimal money;

        /**
         * 不同卡级服务费
         */
        @JsonProperty("CardLevelMoneyList")
        @Schema(description = "不同卡级服务费")
        private List<CardLevelMoneyModel> cardLevelMoneyList;
    }

    /**
     * 不同卡级押金金额模型
     */
    @Data
    @Schema(description = "不同卡级押金金额模型")
    public static class CardLevelMoneyModel {

        /**
         * 会员卡名称
         */
        @JsonProperty("Title")
        @Schema(description = "会员卡名称")
        private String title;

        /**
         * 会员卡等级[0~10 数字越大等级越高]
         */
        @JsonProperty("CardLevel")
        @Schema(description = "会员卡等级[0~10 数字越大等级越高]")
        private Integer cardLevel;

        /**
         * 会员卡ID
         */
        @JsonProperty("CardID")
        @Schema(description = "会员卡ID")
        private Long cardID;

        /**
         * 金额
         */
        @JsonProperty("Money")
        @Schema(description = "金额")
        private Double money;
    }

    /**
     * 会员卡配置模型
     */
    @Data
    @Schema(description = "会员卡配置模型")
    public static class MemberCardConfigModel {

        /**
         * 主键
         */
        @JsonProperty("ID")
        @Schema(description = "主键")
        private Long ID;

        /**
         * 会员卡名称
         */
        @JsonProperty("Title")
        @Schema(description = "会员卡名称")
        private String title;

        /**
         * 会员卡等级 [0~10 数字越大等级越高]
         */
        @JsonProperty("CardLevel")
        @Schema(description = "会员卡等级 [0~10 数字越大等级越高]")
        private Integer cardLevel;

        /**
         * 第三方卡关联代码
         */
        @JsonProperty("Code")
        @Schema(description = "第三方卡关联代码")
        private String code;

        /**
         * 照片
         */
        @JsonProperty("Photo")
        @Schema(description = "照片")
        private String photo;

        /**
         * 设为新会员等级
         */
        @JsonProperty("IsDefault")
        @Schema(description = "设为新会员等级")
        private boolean isDefault;
    }
}