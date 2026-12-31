package com.jd.mallcoo.custom.common.constants;

/**
 * 无牌车停车系统常量
 *
 * @author mallcoo
 */
public class UnlicensedConstants {

    /**
     * 虚拟车牌前缀
     */
    public static final String VIRTUAL_PLATE_PREFIX = "VIR";

    /**
     * 二维码有效期（毫秒）：24小时
     */
    public static final long QRCODE_EXPIRE_TIME = 24 * 60 * 60 * 1000L;

    /**
     * 最大重试次数
     */
    public static final int MAX_RETRY_COUNT = 3;

    /**
     * 重试间隔（毫秒）
     */
    public static final long[] RETRY_INTERVALS = {1000L, 3000L, 5000L};

    /**
     * 接口超时时间（毫秒）：3秒
     */
    public static final int API_TIMEOUT = 3000;

    /**
     * 操作日志保留时间（天）：180天
     */
    public static final int LOG_RETENTION_DAYS = 180;

    /**
     * 出场超时时间（分钟）：15分钟
     */
    public static final int EXIT_TIMEOUT_MINUTES = 15;

    /**
     * 扫码来源：微信
     */
    public static final String SCAN_SOURCE_WECHAT = "wechat";

    /**
     * 扫码来源：定制页面
     */
    public static final String SCAN_SOURCE_CUSTOM = "custom";

    /**
     * 支付方式：微信支付
     */
    public static final String PAYMENT_METHOD_WECHAT = "wechat";

    /**
     * 支付方式：支付宝
     */
    public static final String PAYMENT_METHOD_ALIPAY = "alipay";

    /**
     * 二维码类型：入场
     */
    public static final String QRCODE_TYPE_ENTRY = "entry";

    /**
     * 二维码类型：出场
     */
    public static final String QRCODE_TYPE_EXIT = "exit";

    /**
     * 通知状态：待通知
     */
    public static final String NOTIFY_STATUS_PENDING = "pending";

    /**
     * 通知状态：通知成功
     */
    public static final String NOTIFY_STATUS_SUCCESS = "success";

    /**
     * 通知状态：通知失败
     */
    public static final String NOTIFY_STATUS_FAILED = "failed";

    private UnlicensedConstants() {
        // 私有构造函数，防止实例化
    }
}