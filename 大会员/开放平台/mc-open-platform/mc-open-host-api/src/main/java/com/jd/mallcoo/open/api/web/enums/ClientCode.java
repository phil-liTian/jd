package com.jd.mallcoo.open.api.web.enums;

import lombok.AllArgsConstructor;
import lombok.Getter;

/**
 * 接口客户端代码
 */
@Getter
@AllArgsConstructor
public enum ClientCode {

    // 公用
    OVERTIME(-2, "接口超时"),
    ERROR(-1, "未知异常"),
    FAIL(0, "失败"),
    SUCCESS(1, "成功"),
    PARAMS_ERROR(2, "参数异常"),
    REPEAT_SUBMIT(3, "重复提交数据"),
    MESSAGE_IS_NOT_FULL(4, "请填写完整信息"),
    CONFIG_IS_ERROR(5, "配置错误"),
    DATA_IS_NULL(6, "暂无数据"),
    BASIC_INFO_IS_NULL(7, "开发者基础信息为空"),

    // 抽奖(11-19)
    LOTTERY_PARAM_ERROR(11, "当前传入参数有误，请再次尝试"),
    NOT_THIS_CHANCE_TYPE(18, "当前抽奖类型不存在"),

    // 商家错误码（20-30）
    SHOP_DATA_IS_NULL(20, "商家不存在或已冻结"),
    SHOP_IS_NULL(21, "商家不存在"),
    SHOP_IS_FREEZED(22, "商家已冻结"),

    // 商场(40-50)
    MALL_NAME_IS_EXIST(40, "商场名称已存在"),

    // 消费积分（2101-2150）
    CONSUME_HAS_BONUS(2101, "消费记录已经积分"),

    // 接口平台异常(3001 - 4000)
    NOT_PERMISSION(30001, "没有权限"),
    PUBLIC_KEY_ERROR(30002, "公钥错误"),
    TIME_STAMP_ERROR(30003, "时间戳错误"),
    SIGN_ERROR(30004, "签名字符串错误"),
    DEVELOPER_FREEZED(30005, "开发者处于非正常状态"),
    API_NOT_EXISTENT(30006, "你请求的接口不存在"),
    TICKET_EXPIRED(30007, "Ticket已经过期"),
    DATA_ERROR(30008, "数据异常"),
    TOKEN_EXPIRED(30009, "UserToken已经过期"),
    PUBLIC_KEY_EXPIRED(30010, "公钥已经过期"),
    APP_NOT_EXISTENT(30011, "应用不存在或被禁用"),
    APP_NOT_START(30012, "应用未开始"),
    APP_EXPIRED(30013, "应用已经过期"),
    TOKEN_ERROR(30014, "UserToken错误"),
    REPEAT_SUBMIT_TO_SUCCESS(30015, "之前已经提交过相同的数据，并且执行结果为成功"),
    NOT_MEMBER(30016, "未开通线上会员卡或已冻结"),
    USER_IS_NULL(30017, "用户不存在或者已经冻结"),
    USER_IN_THE_UPGRADE(30018, "会员卡开卡中"),
    USER_UPGRADE_FAIL(30019, "会员卡开卡失败，请走人工流程进行开卡操作"),
    REPEAT_V_CODE(30020, "本次提交的数据中有重复的VCode"),
    REPEAT_TRACE_ID(30021, "本次提交的数据中有重复的TraceID"),
    USER_PHONE_IS_REGISTERED(30022, "该手机号已被注册"),
    MC_SHOP_ID_ERROR(30023, "猫酷商户ID错误"),
    CRM_SHOP_ID_ERROR(30024, "CRM商户ID错误"),
    DEV_SHOP_ID_ERROR(30025, "开发者商户ID错误"),
    TRY_AGAIN_LATER(30026, "请稍后再试"),
    DISABLE_THIRD_PARTY_API(30028, "未开通影院第三方接口服务"),
    USER_IS_NULL_BY_PLATE_NO(30029, "未找到车牌相关用户"),
    CAR_LOCATION_IS_NULL_BY_PLATE_NO(30030, "未找到相关车位信息"),
    PARK_FEE_IS_NULL_BY_PLATE_NO(30031, "未找到相关缴费信息"),
    TRACE_ID_NOT_EMPTY(30032, "追踪ID不能为空"),
    DEVELOPER_NOT_EXISTS(30033, "开发者不存在"),
    USER_PROJECT_ID_DISAGREE(30034, "当前开发者下的用户已存在于其它集团中"),
    CONSUME_SCORE_RECORDS_NOT_EXIST_IN_OPEN_PLATFORM(30035, "相关消费积分数据不存在"),
    USER_NOT_EXIST_IN_OPEN_PLATFORM(30036, "相关用户数据不存在"),
    TRACE_ID_MUST_CONTAIN_APP_ID(30037, "追踪ID必须包含AppID"),

    // 卡券相关异常
    NOT_RECEIVE(615, "券未领取，无法核销"),
    USED(616, "券已经被核销过，无法再次核销"),
    V_CODE_IS_NULL_OR_EXPIRED(624, "验证码不存在或已过期"),
    TIME_IS_YET_TO_COME(626, "不在使用时间范围内"),
    ED_GET_INVENTORY_SHORTAGE(636, "当日领取库存不足"),
    USER_GET_INVENTORY_SHORTAGE(637, "用户领取库存不足"),
    COUPON_RECEIVE(638, "已经领取过"),
    SHOP_CODE_ERROR(661, "商户编号错误"),
    V_CODE_ERROR(664, "券码错误"),
    PICMID_ERROR(673, "投放ID错误"),

    // 退货退积分
    BONUS_NEED_DIFFERENCE(3103, "需要补消费积分差值"),
    CON_BONUS_EXIST_FULL_GIFT(3106, "消费已参与满赠"),

    // 车场
    PARK_NOT_EXIST(1101, "车场不存在"),
    ORDER_NOT_EXIST(1124, "订单不存在"),
    WAIT_PAY_ORDER_EXIST(1129, "存在待支付订单"),
    NEED_CREATE_ORDER_AGAIN(1131, "需要重新下单"),
    CAR_IS_NOT_IN(1152, "车辆未在场内"),
    PARK_ORDER_COMPLETED(1163, "订单已完成"),
    VEHICLE_IS_IN_PAY(1165, "该车辆正在代扣中"),

    // 人脸识别 (9401 - 9600)
    BIND_USER_IS_NULL_FOR_FACE(9401, "没有找到绑定用户"),
    USER_IS_BIND_FOR_FACE(9402, "用户已绑定"),
    FACE_IS_BIND_FOR_FACE(9403, "人脸已绑定"),

    // 其他
    FEATURE_DEPRECATED(9998, "功能已停用"),
    NOT_IMPLEMENTED(9999, "功能未实现");

    private final int code;
    private final String description;

    public static ClientCode fromCode(int code) {
        for (ClientCode clientCode : values()) {
            if (clientCode.getCode() == code) {
                return clientCode;
            }
        }
        return ERROR;
    }
}
