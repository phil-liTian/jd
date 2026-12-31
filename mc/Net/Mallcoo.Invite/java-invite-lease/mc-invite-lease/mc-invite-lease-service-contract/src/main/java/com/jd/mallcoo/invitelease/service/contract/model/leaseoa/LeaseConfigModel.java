package com.jd.mallcoo.invitelease.service.contract.model.leaseoa;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 租借配置模型
 */
@Data
public class LeaseConfigModel {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long MallID;

    /**
     * 商场名称
     */
    @JsonProperty("MallName")
    private String MallName;

    /**
     * 仅预约
     */
    @JsonProperty("IsOnlyReservation")
    private boolean isOnlyReservation;

    /**
     * 单人租借物品总数 (不限为9999)
     */
    @JsonProperty("LeaseCountLimit")
    private Integer LeaseCountLimit;

    /**
     * 提货期限(小时)
     */
    @JsonProperty("DeliveryDeadline")
    private Double DeliveryDeadline;

    /**
     * 租借物品库存提醒
     */
    @JsonProperty("IsInventoryReminder")
    private boolean isInventoryReminder;

    /**
     * 低库存数
     */
    @JsonProperty("InventoryLowNum")
    private Integer InventoryLowNum;

    /**
     * 提醒联系人
     */
    @JsonProperty("ReminderMobiles")
    private String ReminderMobiles;

    /**
     * 提醒时段
     */
    @JsonProperty("ReminderBegin")
    private Integer ReminderBegin;

    /**
     * 提醒时段
     */
    @JsonProperty("ReminderEnd")
    private Integer ReminderEnd;

    /**
     * 领取地点
     */
    @JsonProperty("Address")
    private String Address;

    /**
     * 租借须知
     */
    @JsonProperty("Info")
    private String Info;

    /**
     * 逾期提示信息
     */
    @JsonProperty("OverdueInfo")
    private String OverdueInfo;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    private LocalDateTime CreateTime;

    /**
     * 最后一次修改时间
     */
    @JsonProperty("UpdateTime")
    private LocalDateTime UpdateTime;

    /**
     * 创建人ID
     */
    @JsonProperty("CreatorID")
    private Long CreatorID;

    /**
     * 创建人
     */
    @JsonProperty("Creator")
    private String Creator;

    /**
     * 修改人ID
     */
    @JsonProperty("UpdatorID")
    private Long UpdatorID;

    /**
     * 修改人
     */
    @JsonProperty("Updator")
    private String Updator;

    /**
     * 2.0 新增: 是否开启必读
     */
    @JsonProperty("IsOpenProtocol")
    private boolean isOpenProtocol;

    /**
     * 2.0 新增: 物品租借协议
     */
    @JsonProperty("LeaseProtocol")
    private String LeaseProtocol;

    /**
     * 2.0 新增: 租借物品领取地点
     */
    @JsonProperty("AddressList")
    private List<StockAddressModel> AddressList;

    /**
     * 2.0 新增: 积分兑换现金比例 1元=100积分默认
     */
    @JsonProperty("BonusExchange")
    private Integer BonusExchange;

    /**
     * 2.0 新增: 归还和领取是否同一点
     */
    @JsonProperty("IsSameAddress")
    private boolean isSameAddress;
}
