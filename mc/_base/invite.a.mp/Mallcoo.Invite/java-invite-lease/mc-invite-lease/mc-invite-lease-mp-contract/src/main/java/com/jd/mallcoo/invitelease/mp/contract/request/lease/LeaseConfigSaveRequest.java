package com.jd.mallcoo.invitelease.mp.contract.request.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseMallIdRequest;
import com.jd.mallcoo.invitelease.mp.contract.response.leaseoa.StockAddressModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.util.List;

 /**
  * 租借配置保存请求
  */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "租借配置保存请求")
public class LeaseConfigSaveRequest extends BaseMallIdRequest {

    /**
     * 商场名称
     */
    @JsonProperty("MallName")
    @Schema(description = "商场名称")
    private String MallName;

    /**
     * 仅预约
     */
    @JsonProperty("IsOnlyReservation")
    @Schema(description = "仅预约")
    private boolean isOnlyReservation;

    /**
     * 单人租借物品总数
     */
    @JsonProperty("LeaseCountLimit")
    @Schema(description = "单人租借物品总数")
    private Integer LeaseCountLimit;

    /**
     * 提货期限(小时)
     */
    @JsonProperty("DeliveryDeadline")
    @Schema(description = "提货期限(小时)")
    private Double DeliveryDeadline;

    /**
     * 租借物品库存提醒
     */
    @JsonProperty("IsInventoryReminder")
    @Schema(description = "租借物品库存提醒")
    private boolean isInventoryReminder;

    /**
     * 低库存数
     */
    @JsonProperty("InventoryLowNum")
    @Schema(description = "低库存数")
    private Integer InventoryLowNum;

    /**
     * 提醒联系人
     */
    @JsonProperty("ReminderMobiles")
    @Schema(description = "提醒联系人")
    private String ReminderMobiles;

    /**
     * 提醒时段开始
     */
    @JsonProperty("ReminderBegin")
    @Schema(description = "提醒时段开始")
    private Integer ReminderBegin;

    /**
     * 提醒时段结束
     */
    @JsonProperty("ReminderEnd")
    @Schema(description = "提醒时段结束")
    private Integer ReminderEnd;

    /**
     * 领取地点
     */
    @JsonProperty("Address")
    @Schema(description = "领取地点")
    private String Address;

    /**
     * 是否同地点归还
     */
    @JsonProperty("IsSameAddress")
    @Schema(description = "是否同地点归还")
    private boolean isSameAddress;

    /**
     * 地址列表
     */
    @JsonProperty("AddressList")
    @Schema(description = "地址列表")
    private List<StockAddressModel> AddressList;

    /**
     * 租借须知
     */
    @JsonProperty("Info")
    @Schema(description = "租借须知")
    private String Info;

    /**
     * 逾期提示信息
     */
    @JsonProperty("OverdueInfo")
    @Schema(description = "逾期提示信息")
    private String OverdueInfo;

    /**
     * 是否开启必读
     */
    @JsonProperty("IsOpenProtocol")
    @Schema(description = "是否开启必读")
    private boolean isOpenProtocol;

    /**
     * 物品租借协议
     */
    @JsonProperty("LeaseProtocol")
    @Schema(description = "物品租借协议")
    private String LeaseProtocol;

    /**
     * 积分兑换现金比例 1元=100积分默认
     */
    @JsonProperty("BonusExchange")
    @Schema(description = "积分兑换现金比例 1元=100积分默认")
    private Integer BonusExchange;
}