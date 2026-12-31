package com.jd.mallcoo.mp.mp.contract.response.catering;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import com.jd.mallcoo.mp.pojo.entity.restaurant.BonusRecord;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2026/3/24 13:34
 * @Desc TODO
 */
    @Data
    public class TicketItemModel {

        /**
         * 自增主键
         */
        private Long id;

        /**
         * 商户端主键ID
         */
        private Long shopTicketID;

        /**
         * 队列ID
         */
        private Long ticketQueueID;

        /**
         * 商场ID
         */
        private Long mallID;

        /**
         * 应用类型
         */
        private Integer appType;

        /**
         * 商户ID
         */
        private Long shopID;

        /**
         * 商户名称
         */
        private String shopName;

        /**
         * 座位类型ID
         */
        private Long sitInfoID;

        /**
         * 票据类型
         * <p>枚举类型: TicketType</p>
         */
        private Integer ticketType;

        /**
         * 票号
         */
        private Integer ticketNum;

        /**
         * 显示号码
         */
        private String ticketDisplay;

        /**
         * 领号时间
         */
        private LocalDateTime ticketDate;

        /**
         * 日期毫秒数
         */
        private Long millisecondsTime;

        /**
         * 用户ID
         */
        private Long userID;

        /**
         * 排号平台
         * <p>枚举类型: QueuePlatForm</p>
         */
        private Integer queuePlatForm;

        /**
         * 来源平台用户ID
         */
        private String partyUID;

        /**
         * 来源平台的TicketID
         */
        private String partyTicketID;

        /**
         * 来源平台的座位类型
         */
        private String partySitName;

        /**
         * 这个票还需等待数，暂时给第三方用
         */
        private Integer waitCount;

        /**
         * 预计等待时间
         */
        private String waitTime;

        /**
         * 手机号
         */
        private String mobile;

        /**
         * 用户名
         */
        private String userName;

        /**
         * 人数
         */
        private Integer peopleNum;

        /**
         * 提前通知数
         */
        private Integer preNotifyNum;

        /**
         * 票据状态
         * <p>枚举类型: TicketStatus</p>
         */
        private Integer ticketStatus;

        /**
         * 是否通知
         */
        private Boolean isNotified;

        /**
         * 叫号时间
         */
        private LocalDateTime callingTime;

        /**
         * 状态
         * <p>枚举类型: Status</p>
         */
        private Integer status;

        /**
         * 更新时间
         */
        private LocalDateTime updateTime;

        /**
         * 积分信息
         */
        private BonusRecord bonusRecord;

        /**
         * 取消是否退还积分
         */
        private Boolean isCancelReturnBonus;

        /**
         * 是否是vip排号
         */
        private Boolean isVipQueue;

        /**
         * 排号是否成功
         */
        private Boolean isSuccess;

        /**
         * 订单状态
         * <p>枚举类型: TicketOrderStatus</p>
         */
        private Integer orderStatus;

    }
