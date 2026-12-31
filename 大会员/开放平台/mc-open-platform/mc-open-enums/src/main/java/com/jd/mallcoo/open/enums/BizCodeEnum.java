package com.jd.mallcoo.open.enums;

public enum BizCodeEnum {

    //region 基础异常 0-100
    ERROR(-1, "未知异常"),
    SUCCESS(1, "成功"),
    FAIL(0, "失败"),
    PARAMS_ERROR(2, "参数异常"),
    REPEAT_SUBMIT(3, "重复提交数据"),
    DATA_IS_NULL(4, "数据不存在"),
    TIME_OUT(5, "接口超时"),
    SIGN_ERR(6, "验签错误"),
    SUBMIT_DUPLICATE(7, "重复提交"),
    DATA_IS_Exist(8, "数据已存在"),
    //endregion

    //region 后台业务 100-500
    //endregion

    //region 接口业务 500-1000
    //endregion

    // region MP后台异常 20201-20299
    NAME_HAS_EXIST(20201, "名称已存在"),
    CODE_HAS_EXIST(20299, "Code已存在"),
    // endregion
    // region 开放平台异常 30201-30299
    SERVICE_NOT_EXITS(30201,"接口不存在"),
    DATA_FORMAT_NOT_SUPPORT(30202,"暂不支持此格式"),
    DATA_FORMAT_ERROR(30203,"数据解析失败"),
    INNER_URI_NOT_EXISTS(30204,"内部请求地址无效"),
    SERVICE_STATUS_NOT_PUBLISH(30205,"接口状态为待启用，暂时无法访问"),
    SERVICE_DUPLICATE(30206,"符合条件的接口数大于一"),


    DEGRADE_RULE_PROTECT(30207, "系统熔断保护中"),
    SERVICE_STATUS_IS_DOWN(30208,"接口已下线"),
    ILLEGAL_REQUEST_PARAM_ERROR(30209, "非法请求入参"),

    REQUEIRD_PARAM_ERROR(30210, "参数必填"),

    PUBLIC_KEY_ERROR(30212, "公钥错误"),
    PUBLIC_KEY_APP_ID_ERROR(30213, "公钥和应用Id不匹配"),
    PUBLIC_KEY_EXPIRED(30214, "公钥已经过期"),

    API_NOT_EXISTENT(30219, "你请求的接口不存在"),
    BASIC_INFO_IS_NULL(30220, "开发者基础信息为空"),
    METHOD_NOTFOUND(30211,"方法名输入错误"),

    APP_NOT_EXISTENT(30215, "应用不存在或被禁用"),

    APP_NOT_START(30216, "应用未开始"),
    APP_EXPIRED(30217, "应用已经过期"),
    NOT_PERMISSION(30218, "没有权限"),

    TICKET_EXPIRED(30221, "Ticket已经过期"),
    USER_IS_NULL(30222, "用户不存在或者已经冻结"),
    TOKEN_ERROR(30223, "UserToken错误"),
    SIGN_ERROR(30224, "签名字符串错误"),
    GET_MALL_INFO_ERROR(30226, "获取项目信息失败"),
    APP_NOTIFY_RELATION_EMPTY(30227, "暂无应用订阅此通知"),
    API_NOTIFY_NOT_FOUND(30228, "通知业务不存在或状态不正常"),
    CALLBACK_URL_NOT_FOUND(30229, "回调url地址为空"),
    SECRET_KEY_EXPIRED(30230, "密钥已经过期"),
    SECRET_KEY_NOT_FOUND(30231, "未找到相关密钥"),
    APP_TYPE_ROLE_NOT_ASSOCIATED(30232, "应用类型与角色关联数据不存在"),
    GENERATE_SECRET_KEY_ERROR(30233, "生成密钥失败"),
    ENCRYPT_ERROR(30234, "加密失败"),
    DECRYPT_ERROR(30235, "解密失败"),
    NOT_SUPPORT_ENCRYPT_TYPE(30236, "不支持的加密类型"),
    SHOP_NOT_FOUND(30237, "未找到对应商家"),
    //endregion

    DEVELOPER_NOT_EXISTS(30238, "开发者不存在"),
    DEVELOPER_FREEZED(30239, "开发者处于非正常状态"),

    USER_PROJECT_ID_DISAGREE(30240, "当前开发者下的用户已存在于其它集团中"),

    USER_NOT_EXIST_IN_OPEN_PLATFORM(30241, "相关用户数据不存在"),


    ;
    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    BizCodeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static BizCodeEnum getEnum(int code) {
        for (BizCodeEnum e : BizCodeEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }


}
