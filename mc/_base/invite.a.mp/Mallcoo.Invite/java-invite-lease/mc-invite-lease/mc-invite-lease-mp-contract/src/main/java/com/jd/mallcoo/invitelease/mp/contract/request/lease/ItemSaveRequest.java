package com.jd.mallcoo.invitelease.mp.contract.request.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseMallIdRequest;
import com.jd.mallcoo.invitelease.mp.contract.response.lease.LeaseItemInfoModel;
import com.jd.mallcoo.invitelease.mp.contract.response.lease.MemberCardConfigModel;
import com.jd.mallcoo.invitelease.mp.contract.response.leaseoa.StockAddressModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.util.List;

 /**
  * 物品保存请求
  */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "物品保存请求")
public class ItemSaveRequest extends BaseMallIdRequest {

    /**
     * 物品ID
     */
    @JsonProperty("ID")
    @Schema(description = "物品ID")
    private Long id;

    /**
     * 物品名称
     */
    @JsonProperty("Name")
    @Schema(description = "物品名称")
    private String Name;

    /**
     * 库存
     */
    @JsonProperty("Inventory")
    @Schema(description = "库存")
    private Integer Inventory;

    /**
     * 状态
     */
    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer Status;

    /**
     * 押金金额
     */
    @JsonProperty("Amount")
    @Schema(description = "押金金额")
    private Double Amount;


    /**
     * 不同卡级押金金额
     */
    @JsonProperty("CardLevelAmountList")
    @Schema(description = "不同卡级押金金额")
    private List<LeaseItemInfoModel.CardLevelMoneyModel> CardLevelAmountList;

    /**
     * 租借期限类型
     */
    @JsonProperty("DateLimitType")
    @Schema(description = "租借期限类型")
    private Integer DateLimitType;

    /**
     * 租借天数
     */
    @JsonProperty("LeaseDateLimit")
    @Schema(description = "租借天数")
    private Integer LeaseDateLimit;

    /**
     * 租借时间限制
     */
    @JsonProperty("LeaseTimeLimit")
    @Schema(description = "租借时间限制")
    private String LeaseTimeLimit;

    /**
     * 租借时间限制EF
     */
    @JsonProperty("LeaseTimeLimitEF")
    @Schema(description = "租借时间限制EF")
    private Double LeaseTimeLimitEF;

    /**
     * 服务费
     */
    @JsonProperty("ServiceCharge")
    @Schema(description = "服务费")
    private LeaseItemInfoModel.ServiceChargeModel ServiceCharge;

    /**
     * 超时费用
     */
    @JsonProperty("OverTimeMoney")
    @Schema(description = "超时费用")
    private Double OverTimeMoney;

    /**
     * 库存地址列表
     */
    @JsonProperty("StockAddressList")
    @Schema(description = "库存地址列表")
    private List<StockAddressModel> StockAddressList;

    /**
     * 会员等级列表
     */
    @JsonProperty("MemberCardConfigList")
    @Schema(description = "会员等级列表")
    private List<MemberCardConfigModel> MemberCardConfigList;

    /**
     * 图片
     */
    @JsonProperty("Image")
    @Schema(description = "图片")
    private String Image;

    /**
     * 单人重复租借数
     */
    @JsonProperty("LeaseLimit")
    @Schema(description = "单人重复租借数")
    private Integer LeaseLimit;

    /**
     * 是否开启积分兑换
     */
    @JsonProperty("IsOpenBonusExchange")
    @Schema(description = "是否开启积分兑换")
    private boolean isOpenBonusExchange;

    /**
     * 会员卡样ID
     */
    @JsonProperty("CardTypeID")
    @Schema(description = "会员卡样ID")
    private Long CardTypeID;

    /**
     * 积分兑换比例 1元=100积分默认
     */
    @JsonProperty("BonusExchange")
    @Schema(description = "积分兑换比例 1元=100积分默认")
    private Integer BonusExchange;

    /**
     * 物品租借说明
     */
    @JsonProperty("ItemRemark")
    @Schema(description = "物品租借说明")
    private String ItemRemark;

    /**
     * 是否开启会员专享配置
     */
    @JsonProperty("IsOpenMemberCardConfig")
    @Schema(description = "是否开启会员专享配置")
    private boolean isOpenMemberCardConfig;

    /**
     * 引导升级页地址
     */
    @JsonProperty("UpgradeUrl")
    @Schema(description = "引导升级页地址")
    private String UpgradeUrl;

    /**
     * 是否在列表显示
     */
    @JsonProperty("IsShow")
    @Schema(description = "是否在列表显示")
    private boolean isShow;

    /**
     * 排序权重
     */
    @JsonProperty("Rank")
    @Schema(description = "排序权重")
    private Integer Rank;

    /**
     * 提前关闭预约入口-分钟
     */
    @JsonProperty("LeaseTimeLimitNear")
    @Schema(description = "提前关闭预约入口-分钟")
    private Integer LeaseTimeLimitNear;

    /**
     * 物品报失退货租借机会
     */
    @JsonProperty("IsLossReturned")
    @Schema(description = "物品报失退货租借机会")
    private boolean isLossReturned;

}