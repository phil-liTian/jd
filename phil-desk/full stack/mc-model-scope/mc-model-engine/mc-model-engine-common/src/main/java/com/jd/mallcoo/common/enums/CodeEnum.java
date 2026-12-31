package com.jd.mallcoo.common.enums;

/**
 * 错误码枚举<br/>
 * 系统错误码：[1,1000)<br/>
 * 业务错误码：[1001,5000)<br/>
 *
 * @author mallcoo
 */
public enum CodeEnum implements CommonEnum {
    // 系统错误码
    /**
     * 参数错误
     */
    SUCCESS(1, "成功"),
    FAIL(2, "失败"),
    SYSTEM_PARAM_ERROR(3, "参数错误"),
    BAD_REQUEST(400, "请求参数不正确"),
    METHOD_NOT_ALLOWED(405, "请求方法不正确"),
    // 模型引擎配置域业务错误码 [2101, 2200)
    /** 字段code已存在 */
    MODEL_FIELD_CODE_DUPLICATE(2101, "字段code已存在"),
    /** 字段数据类型非法 */
    MODEL_FIELD_DATA_TYPE_INVALID(2102, "字段数据类型非法"),
    /** 能力域code已存在 */
    MODEL_CAPABILITY_CODE_DUPLICATE(2103, "能力域code已存在"),
    /** 引用字段不存在 */
    MODEL_FIELD_NOT_EXIST(2104, "引用字段不存在"),
    /** 引用版本未上线 */
    MODEL_VERSION_NOT_ONLINE(2105, "引用版本未上线"),
    /** 上线版本不可删除，请先停用 */
    MODEL_VERSION_ONLINE_DELETE_FORBIDDEN(2106, "上线版本不可删除，请先停用"),
    /** 该能力域已有上线模板，请先停用 */
    MODEL_ROUTE_ONLINE_EXISTS(2107, "该能力域已有上线模板，请先停用"),
    /** 字段不属于该能力域 */
    MODEL_ROUTE_FIELD_NOT_IN_CAPABILITY(2108, "字段不属于该能力域"),
    /** 引用路由模板不存在 */
    MODEL_PLAN_ROUTE_NOT_EXIST(2109, "引用路由模板不存在"),
    /** 方案内同一能力域路由重复 */
    MODEL_PLAN_CAPABILITY_DUPLICATE(2110, "方案内同一能力域路由重复"),
    /** 测试方案不可设默认 */
    MODEL_PLAN_TEST_DEFAULT_FORBIDDEN(2111, "测试方案不可设默认"),
    /** 订阅方案未上线 */
    MODEL_SUBSCRIPTION_PLAN_NOT_ONLINE(2112, "订阅方案未上线"),
    /** 无生效订阅 */
    MODEL_SUBSCRIPTION_NO_EFFECTIVE(2113, "无生效订阅"),
    /** 配置实体不存在 */
    MODEL_ENTITY_NOT_EXIST(2114, "配置实体不存在"),
    /** 状态流转非法 */
    MODEL_STATUS_TRANSITION_INVALID(2115, "状态流转非法"),
    /** 能力域不存在或已停用 */
    MODEL_CAPABILITY_NOT_FOUND(2116, "能力域不存在或已停用"),
    /** 该能力域在方案中无路由模板 */
    MODEL_PLAN_ROUTING_EMPTY(2117, "该能力域在方案中无路由模板"),
    /** 模型调用失败（HTTP非200/异常/超时） */
    MODEL_RESPONSE_ERROR(2118, "模型调用失败"),
    /** 模型响应非合法JSON */
    MODEL_RESPONSE_PARSE_ERROR(2119, "模型响应解析失败"),
    /** 识别元数据落库失败 */
    MODEL_METADATA_PERSIST_ERROR(2120, "识别元数据落库失败"),
    /** 限流排队超时 */
    MODEL_RATE_LIMITED(2121, "限流排队超时"),
    /** 幂等识别进行中 */
    MODEL_IDEMPOTENT_INFLIGHT(2122, "识别进行中,请稍后重试"),
    /** 识别策略未找到（capabilityCode 无对应 InferenceStrategy 实现） */
    MODEL_STRATEGY_NOT_FOUND(2123, "识别策略未找到"),
    /** 上线方案不可删除，请先停用 */
    MODEL_PLAN_ONLINE_DELETE_FORBIDDEN(2124, "上线方案不可删除，请先停用"),
    /** 上线路由模板不可删除，请先停用 */
    MODEL_ROUTE_ONLINE_DELETE_FORBIDDEN(2125, "上线路由模板不可删除，请先停用"),
    /** 调用器未找到（apiClientType 无对应 ModelInvoker 实现） */
    MODEL_INVOKER_NOT_FOUND(2126, "调用器未找到"),
    /** 模型版本被路由引用中，不可停用/删除 */
    MODEL_VERSION_IN_USE(2127, "模型版本被路由引用中，不可停用/删除"),
    /** 路由模板被方案引用中，不可停用/删除 */
    MODEL_ROUTE_IN_USE(2128, "路由模板被方案引用中，不可停用/删除"),
    /** 方案被商场订阅引用中，不可停用/删除 */
    MODEL_PLAN_IN_USE(2129, "方案被商场订阅引用中，不可停用/删除"),
    /** 默认方案不可停用/删除 */
    MODEL_PLAN_DEFAULT_PROTECTED(2130, "默认方案不可停用/删除"),
    /** 生效订阅不可删除，请先取消订阅 */
    MODEL_SUBSCRIPTION_EFFECTIVE_DELETE_FORBIDDEN(2131, "生效订阅不可删除，请先取消订阅"),
    /** 能力域被版本/路由引用中，不可停用/删除 */
    MODEL_CAPABILITY_IN_USE(2132, "能力域被版本/路由引用中，不可停用/删除"),
    /** 字段code被路由引用中，不可修改 */
    MODEL_FIELD_CODE_IN_USE(2133, "字段code被路由引用中，不可修改"),
    /** 引用路由模板未上线 */
    MODEL_PLAN_ROUTE_NOT_ONLINE(2134, "引用路由模板未上线"),
    /** 仅 ModelScope 超级管理员可以管理权限 */
    MODEL_SCOPE_SUPER_ADMIN_REQUIRED(2201, "仅超级管理员可以管理权限"),
    /** 当前登录用户信息不完整 */
    MODEL_SCOPE_USER_INVALID(2202, "无法获取当前用户名"),
    ;
    private final Integer code;
    private final String desc;

    CodeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
