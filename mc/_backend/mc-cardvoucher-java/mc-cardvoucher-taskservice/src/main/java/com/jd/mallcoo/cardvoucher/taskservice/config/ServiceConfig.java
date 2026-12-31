package com.jd.mallcoo.cardvoucher.taskservice.config;

import lombok.Data;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

/**
 * service层配置信息
 * 对应 C#: ServiceConfig
 */
@Data
@Component
public class ServiceConfig {

    // ========== 发券接口后续流程补全任务 ==========

    @Value("${hangfire.appid.sendcouponfollowuptask:}")
    private String hangfireAppIdSendCouponFollowUpTask;

    @Value("${hangfire.route.sendcouponfollowuptask:}")
    private String hangfireRouteSendCouponFollowUpTask;

    // ========== 核销接口后续流程补全任务 ==========

    @Value("${hangfire.appid.usecouponfollowuptask:}")
    private String hangfireAppIdUseCouponFollowUpTask;

    @Value("${hangfire.route.usecouponfollowuptask:}")
    private String hangfireRouteUseCouponFollowUpTask;

    // ========== 券状态变更通知任务 ==========

    @Value("${hangfire.appid.usestatenotifytask:}")
    private String hangfireAppIdUseStateNotifyTask;

    @Value("${hangfire.route.usestatenotifytask:}")
    private String hangfireRouteUseStateNotifyTask;

    // ========== 消息队列 ==========

    @Value("${rabbitmq.use.routekey:}")
    private String rabbitMqUseRouteKey;

    @Value("${rabbitmq.use.exchange:}")
    private String rabbitMqUseExchange;

    @Value("${rabbitmq.send.exchange:}")
    private String rabbitMqSendExchange;

    @Value("${rabbitmq.send.routekey:}")
    private String rabbitMqSendRouteKey;

    @Value("${rabbitmq.expire.routekey:}")
    private String rabbitMqExpireRouteKey;

    @Value("${rabbitmq.invalid.routekey:}")
    private String rabbitMqInvalidRouteKey;

    @Value("${rabbitmq.usecancel.routekey:}")
    private String rabbitMqUseCancelRouteKey;

    @Value("${rabbitmq.donation.routekey:}")
    private String rabbitMqDonationRouteKey;

    // ========== 消息队列V2 ==========

    @Value("${rabbitmq.send.exchangev2:}")
    private String rabbitMqSendExchangeV2;

    @Value("${rabbitmq.send.routekeyv2:}")
    private String rabbitMqSendRouteKeyV2;

    @Value("${rabbitmq.use.exchangev2:}")
    private String rabbitMqUseExchangeV2;

    @Value("${rabbitmq.expire.routekeyv2:}")
    private String rabbitMqExpireRouteKeyV2;

    // ========== 后台发券 ==========

    @Value("${hangfire.appid.mpsendrequesttask:}")
    private String hangfireAppIdMPSendRequestTask;

    @Value("${hangfire.route.mpsendrequesttask:}")
    private String hangfireRouteMPSendRequestTask;

    @Value("${sensitive_data_export_permission}")
    private String sensitiveDataExportPermission;

    @Value("${standard_edition_siteId}")
    private String mpStandardEditionSiteID;

}
