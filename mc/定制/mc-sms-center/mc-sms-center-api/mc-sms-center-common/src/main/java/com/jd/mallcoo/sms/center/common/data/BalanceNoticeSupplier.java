package com.jd.mallcoo.sms.center.common.data;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-01-24
 *支持余额提醒的供应商
 */
public class BalanceNoticeSupplier {
    /**
     * 通知的供应商
     */
    public static List<String> Supplier = new ArrayList<>(
            Arrays.asList("优讯通", "东方易信", "创蓝", "D平台", "京东短信云","壹通道")
    );
}
