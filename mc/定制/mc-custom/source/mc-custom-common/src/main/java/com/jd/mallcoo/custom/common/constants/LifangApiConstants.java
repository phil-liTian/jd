package com.jd.mallcoo.custom.common.constants;

/**
 * 立方系统API常量
 *
 * @author mallcoo
 */
public class LifangApiConstants {

    /**
     * 1.22 虚拟车牌通知接口路径
     */
    public static final String API_VEHICLE_NOTIFY = "/api/lifang/v1.22/vehicle/notify";

    /**
     * 1.4 虚拟车牌查费接口路径
     */
    public static final String API_VEHICLE_FEE = "/api/lifang/v1.4/vehicle/fee";

    /**
     * 缴费通知接口路径
     */
    public static final String API_PAYMENT_NOTIFY = "/api/lifang/payment/notify";

    /**
     * 接口响应成功状态码
     */
    public static final int RESPONSE_CODE_SUCCESS = 200;

    /**
     * 接口响应失败状态码
     */
    public static final int RESPONSE_CODE_FAILED = 500;

    /**
     * 重试类型：入场同步
     */
    public static final String RETRY_TYPE_ENTRY_SYNC = "ENTRY_SYNC";

    /**
     * 重试类型：缴费通知
     */
    public static final String RETRY_TYPE_PAYMENT_NOTIFY = "PAYMENT_NOTIFY";

    /**
     * 重试类型：费用查询
     */
    public static final String RETRY_TYPE_FEE_QUERY = "FEE_QUERY";

    private LifangApiConstants() {
        // 私有构造函数，防止实例化
    }
}