package com.jd.mallcoo.mp.pojo.entity.restaurant;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 票据实体
 */
@Data
@Document(collection = "Ticket")
public class Ticket {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 商户端主键ID
     */
    @Field("ShopTicketID")
    private Long shopTicketID;

    /**
     * 队列ID
     */
    @Field("TicketQueueID")
    private Long ticketQueueID;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 应用类型
     */
    @Field("AppType")
    private Integer appType;

    /**
     * 商户ID
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 商户名称
     */
    @Field("ShopName")
    private String shopName;

    /**
     * 座位类型ID
     */
    @Field("SitInfoID")
    private Long sitInfoID;

    /**
     * 票据类型
     * <p>枚举类型: TicketType</p>
     */
    @Field("TicketType")
    private Integer ticketType;

    /**
     * 票号
     */
    @Field("TicketNum")
    private Integer ticketNum;

    /**
     * 显示号码
     */
    @Field("TicketDisplay")
    private String ticketDisplay;

    /**
     * 领号时间
     */
    @Field("TicketDate")
    private LocalDateTime ticketDate;

    /**
     * 日期毫秒数
     */
    @Field("MillisecondsTime")
    private Long millisecondsTime;

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userID;

    /**
     * 排号平台
     * <p>枚举类型: QueuePlatForm</p>
     */
    @Field("QueuePlatForm")
    private Integer queuePlatForm;

    /**
     * 来源平台用户ID
     */
    @Field("PartyUID")
    private String partyUID;

    /**
     * 来源平台的TicketID
     */
    @Field("PartyTicketID")
    private String partyTicketID;

    /**
     * 来源平台的座位类型
     */
    @Field("PartySitName")
    private String partySitName;

    /**
     * 这个票还需等待数，暂时给第三方用
     */
    @Field("WaitCount")
    private Integer waitCount;

    /**
     * 预计等待时间
     */
    @Field("WaitTime")
    private String waitTime;

    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 用户名
     */
    @Field("UserName")
    private String userName;

    /**
     * 人数
     */
    @Field("PeopleNum")
    private Integer peopleNum;

    /**
     * 提前通知数
     */
    @Field("PreNotifyNum")
    private Integer preNotifyNum;

    /**
     * 票据状态
     * <p>枚举类型: TicketStatus</p>
     */
    @Field("TicketStatus")
    private Integer ticketStatus;

    /**
     * 是否通知
     */
    @Field("IsNotified")
    private Boolean isNotified;

    /**
     * 叫号时间
     */
    @Field("CallingTime")
    private LocalDateTime callingTime;

    /**
     * 状态
     * <p>枚举类型: Status</p>
     */
    @Field("Status")
    private Integer status;

    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 积分信息
     */
    @Field("BonusRecord")
    private BonusRecord bonusRecord;

    /**
     * 取消是否退还积分
     */
    @Field("IsCancelReturnBonus")
    private Boolean isCancelReturnBonus;

    /**
     * 是否是vip排号
     */
    @Field("IsVipQueue")
    private Boolean isVipQueue;

    /**
     * 排号是否成功
     */
    @Field("IsSuccess")
    private Boolean isSuccess;

    /**
     * 订单状态
     * <p>枚举类型: TicketOrderStatus</p>
     */
    @Field("OrderStatus")
    private Integer orderStatus;

    public Ticket() {
        this.status = 1; // Status.Normal
        this.isNotified = false;
        this.ticketStatus = 0; // TicketStatus.Normal
        this.updateTime = LocalDateTime.now();
        this.isSuccess = true;
    }
}
