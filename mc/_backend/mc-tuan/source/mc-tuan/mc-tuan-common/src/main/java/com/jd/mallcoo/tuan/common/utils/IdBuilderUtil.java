package com.jd.mallcoo.tuan.common.utils;

import org.springframework.util.StringUtils;

import java.time.Instant;
import java.util.concurrent.atomic.AtomicInteger;

public class IdBuilderUtil {
    private static final AtomicInteger orderCounter = new AtomicInteger(0);
    private static final AtomicInteger refundOrderCounter = new AtomicInteger(0);
    // 团购分账订单计数器
    private static final AtomicInteger shareOrderCounter = new AtomicInteger(0);
    // 团购完结分账单计数器
    private static final AtomicInteger finishShareOrderCounter = new AtomicInteger(0);

    private static final String orderIdFormat;
    private static final String refundOrderIdFormat;
    // 团购分账订单格式
    private static final String shareOrderIdFormat;
    // 团购完结分账单格式
    private static final String finishShareOrderIdFormat;

    static {
        int runId = ProcessHelper.getRunId();
        String runIdLabel = String.format("%02d", Math.abs(runId % 100));
        orderIdFormat = "TG0%s%04d" + runIdLabel + "%03d";
        refundOrderIdFormat = "TG1%s%04d" + runIdLabel + "%03d";
        shareOrderIdFormat = "TGSO%s%04d" + runIdLabel + "%03d";
        finishShareOrderIdFormat = "TGFSO%s%04d" + runIdLabel + "%03d";
    }

    /**
     * 生成支付单号
     * Id格式:
     * {团购前缀}{支付单/退款单/...}{时间戳}{用户Id后4位}{进程运行Id后2位}{自增数3位}
     * 示例:
     * TG01473735754122823002
     * 团购前缀:TG
     * 支付单:0
     * 时间戳:1473735754   2016/9/13 11:2:34
     * 进程运行Id后2位:23
     * 用户Id后4位:1228
     * 自增数3位:002
     */
    public static String createOrderId(long userId) {
        int counter = orderCounter.incrementAndGet();
        return String.format(orderIdFormat, getTimestampString(), userId % 10000, counter % 1000);
    }

    public static String createTuanShareOrderId(long userId) {
        int counter = shareOrderCounter.incrementAndGet();
        return String.format(shareOrderIdFormat, getTimestampString(), userId % 10000, counter % 1000);
    }

    public static String createRefundOrderId(String id, long userId) {
        if (StringUtils.hasText(id)) {
            return id;
        }
        int counter = refundOrderCounter.incrementAndGet();
        return String.format(refundOrderIdFormat, getTimestampString(), userId % 10000, counter % 1000);
    }

    public static long getOrderLongId(String orderId) {
        return Long.parseLong(orderId.substring(3));
    }

    private static String getTimestampString() {
        return String.valueOf(Instant.now().getEpochSecond());
    }

    public static String createTuanFinishShareOrderId(long userId) {
        int counter = finishShareOrderCounter.incrementAndGet();
        return String.format(finishShareOrderIdFormat, getTimestampString(), userId % 10000, counter % 1000);
    }
}