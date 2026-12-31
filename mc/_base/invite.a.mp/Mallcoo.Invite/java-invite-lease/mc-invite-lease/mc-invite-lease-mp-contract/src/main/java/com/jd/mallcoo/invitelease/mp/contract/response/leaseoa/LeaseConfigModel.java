package com.jd.mallcoo.invitelease.mp.contract.response.leaseoa;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

 /**
  * 租借配置模型
  */
@Data
@Schema(description = "租借配置模型")
public class LeaseConfigModel {

     @Schema(description = "ID")
     @JsonProperty("ID")
     private Long id;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long MallID;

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
     * 单人租借物品总数 (不限为9999)
     */
    @JsonProperty("LeaseCountLimit")
    @Schema(description = "单人租借物品总数 (不限为9999)")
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
     * 提醒时段
     */
    @JsonProperty("ReminderBegin")
    @Schema(description = "提醒时段开始")
    private Integer ReminderBegin;

    /**
     * 提醒时段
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
     * 预约成功提醒文案
     */
    @JsonProperty("SuccessfullyBooked")
    @Schema(description = "预约成功提醒文案")
    private String SuccessfullyBooked;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime CreateTime;

    /**
     * 最后一次修改时间
     */
    @JsonProperty("UpdateTime")
    @Schema(description = "最后一次修改时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime UpdateTime;

    /**
     * 创建人ID
     */
    @JsonProperty("CreatorID")
    @Schema(description = "创建人ID")
    private Long CreatorID;

    /**
     * 创建人
     */
    @JsonProperty("Creator")
    @Schema(description = "创建人")
    private String Creator;

    /**
     * 修改人ID
     */
    @JsonProperty("UpdatorID")
    @Schema(description = "修改人ID")
    private Long UpdatorID;

    /**
     * 修改人
     */
    @JsonProperty("Updator")
    @Schema(description = "修改人")
    private String Updator;

    /**
     * 2.0 新增: 是否开启必读
     */
    @JsonProperty("IsOpenProtocol")
    @Schema(description = "2.0 新增: 是否开启必读")
    private boolean isOpenProtocol;

    /**
     * 2.0 新增: 物品租借协议
     */
    @JsonProperty("LeaseProtocol")
    @Schema(description = "2.0 新增: 物品租借协议")
    private String LeaseProtocol;

    /**
     * 2.0 新增: 租借物品领取地点
     */
    @JsonProperty("AddressList")
    @Schema(description = "2.0 新增: 租借物品领取地点")
    private List<StockAddressModel> AddressList;

    /**
     * 2.0 新增: 积分兑换现金比例 1元=100积分默认
     */
    @JsonProperty("BonusExchange")
    @Schema(description = "2.0 新增: 积分兑换现金比例 1元=100积分默认")
    private Integer BonusExchange;

    /**
     * 2.0 新增: 归还和领取是否同一点
     */
    @JsonProperty("IsSameAddress")
    @Schema(description = "2.0 新增: 归还和领取是否同一点")
    private boolean isSameAddress;
}
