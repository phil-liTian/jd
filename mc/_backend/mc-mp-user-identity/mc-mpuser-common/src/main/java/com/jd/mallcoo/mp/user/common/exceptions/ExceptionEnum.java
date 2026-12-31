package com.jd.mallcoo.mp.user.common.exceptions;

/**
 * 异常枚举，业务异常 code 范围[100,999]
 *
 * @author damon
 * @date 2020-08-21
 */
public enum ExceptionEnum {

    //region 公用Code 【100-200】
    Error(-1, "异常"),

    Repeat(10, "数据重复"),
    /**
     * 参数错误
     */
    PARAM_ERROR(101, "参数错误"),

    MALL_NOT_EXIST(110, "商场不存在"),

    /**
     * 验证码获取次数过多,请十五分钟后重新尝试
     */
    GET_CODE_FREQUENTLY(201, "验证码获取次数过多,请十五分钟后重新尝试"),
    /**
     * 手机号码不匹配
     */
    USER_PHONE_NOT_MATCH(210, "手机号码不匹配"),
    /**
     * 验证码错误
     */
    SMS_CODE_VERIFY_FAILED(203, "验证码错误"),
    /**
     * 验证码不存在或已失效
     */
    SMS_CODE_NOT_FOUND(204, "验证码不存在或已失效"),
    /**
     * 密码修改失败
     */
    MODIFY_PASSWORD_FAILED(108, "密码修改失败"),
    /**
     * 用户已冻结或删除,请联系管理员
     */
    USER_STATUS_EXCEPTION(109, "用户已冻结或删除,请联系管理员"),
    /**
     * 验证码必填
     */
    SMS_CODE_NULL(110, "验证码必填"),
    /**
     * 请60s后再试
     */
    SEND_SMS_CODE_LATER(111, "请60s后再试"),
    /**
     * 验证码发送失败
     */
    SEND_SMS_CODE_FAILED(112, "验证码发送失败"),
    /**
     * 短时间内密码错误次数过多，请稍后再试
     */
    LOGIN_TOO_MANY(113, "短时间内密码错误次数过多，请稍后再试"),
    /**
     * 新密码必须与原密码不一样
     */
    PASSWORD_REPEAT(114, "新密码必须与原密码不一样"),
    /**
     * 修改登录信息失败
     */
    MODIFY_LOGIN_INFO_FAILED(115, "修改登录信息失败"),
    /**
     * 旧密码错误，请重新输入
     */
    OLD_PWD_ERROR(116, "旧密码错误，请重新输入"),
    /**
     * 该用户已被冻结,请联系管理员
     */
    ACCOUNT_FROZEN(117, "该用户已被冻结,请联系管理员"),
    /**
     * 该用户已被删除,请联系管理员
     */
    ACCOUNT_DELETED(118, "该用户已被删除,请联系管理员"),
    /**
     * 用户名或密码错误，请重新输入
     */
    USERNAME_OR_PWD_ERROR(119, "用户名或密码错误，请重新输入"),
    /**
     * 您已绑定动态口令，如需重新绑定请联系商场管理员
     */
    GOOGLE_AUTH_ALREADY_BIND(120, "您已绑定动态口令，如需重新绑定请联系商场管理员！"),
    /**
     * 输入的验证码无效
     */
    GOOGLE_AUTH_CODE_ERROR(121, "输入的验证码无效！"),
    /**
     * 无数据
     */
    NO_ITEM_FOUND(134, "无数据"),

    /**
     * Token无效
     */
    TOKEN_ERROR(135, "Token无效"),

    /**
     * 用户不是超级管理员
     */
    USER_NOT_SUPER_ADMIN(137, "非超级管理员"),

    /**
     * 手机号不存在
     */
    MOBILE_NOT_EXISTS(138, "手机号不存在"),


    /**
     * Token清除失败
     */
    TOKEN_CLEAR_FAILED(140, "Token清除失败"),

    /**
     * 没有权限
     */
    NO_PERMISSION(141, "没有权限"),

    /**
     * 密码无效
     */
    PASSWORD_NOT_EFFECTIVE(142, "密码无效"),

    /**
     * 维保状态异常
     */
    MAINTENANCE_STATUS_CLOSED(144, "维保状态异常"),
    /**
     * 修改供应商失败
     */
    MODIFY_SUPPLIER_FAILED(145, "修改供应商失败"),
    /**
     * 验证码验证次数过多
     */
    SMS_CODE_VERIFY_FREQUENTLY(146, "验证码验证次数过多"),
    /**
     * 密码长度必须不少于8位，不多于32位
     */
    PWD_LENGTH_ERROR(147, "密码长度必须不少于8位，不多于32位"),
    /**
     * 密码不能包含空格
     */
    PWD_SPACE_ERROR(148, "密码不能包含空格"),
    /**
     * 不能使用您的用户名作为密码的全部或一部分
     */
    PWD_NAME_ERROR(149, "不能使用您的用户名作为密码的全部或一部分"),
    /**
     * 密码必须是同时包含大写字母(A-Z)、小写字母(a-z)、数字(0-9)和特殊符号(!@#$%^&*()_-+=<>.?:)等四种字符的组合
     */
    PWD_REGEX_ERROR(150, "密码必须是同时包含大写字母(A-Z)、小写字母(a-z)、数字(0-9)和特殊符号(!@#$%^&*()_-+=<>.?:)等四种字符的组合"),
    /**
     * 密码中不能包含111、123、aaa、abc、qwe等带有明显规律的字符串
     */
    PWD_SUCCESSIVE_ERROR(151, "密码中不能包含111、123、aaa、abc、qwe等带有明显规律的字符串"),
    /**
     * 密码中不能包含mallcoo、mall等有特殊意义的字符串
     */
    PWD_KEY_ERROR(152, "密码中不能包含mallcoo、mall等有特殊意义的字符串"),
    /**
     * 修改密码不能与之前五次密码重复
     */
    PWD_REPEAT5_ERROR(153, "修改密码不能与之前五次密码重复"),
    /**
     * 密码强度弱，有被破解的风险
     */
    PWD_WEAK_ERROR(154, "密码强度弱，有被破解的风险"),
    //endregion

    //region Passport专用Code 【201-500】


    //endregion

    //region PMSN站点专用Code 【501-800】
    /**
     * 用户添加失败
     */
    USER_CREATE_FAILED(501, "用户添加失败"),
    /**
     * 用户更新失败
     */
    MODIFY_USER_INFO_FAILED(502, "用户更新失败"),
    /**
     * 请传入用户ID
     */
    USER_ID_ISNULL(503, "请传入用户ID"),
    /**
     * 请传入正确的用户状态
     */
    STATUS_ERROR(504, "请传入正确的用户状态"),
    /**
     * 请传入用户ID
     */
    UPDATE_PASSWORD_FAILED(505, "请传入正确的用户状态"),
    /**
     * 无权限操作
     */
    NO_OPTION_PERMISSION(506, "无权限操作"),

    /**
     * 当前用户类型请选择组织
     */
    ORG_SELECT_IS_EMPTY(510, "当前用户类型请选择组织"),

    /**
     * 单商场用户不能选择多个商场
     */
    SINGLE_MALL_USER_TYPE_CANNOT_SELECT_MULTIPLE_MALL(511, "单商场用户不能选择多个商场"),
    /**
     * 连锁商户用户不能选择多个商场
     */
    GROUP_SHOP_USER_TYPE_CANNOT_SELECT_MULTIPLE_MALL(512, "连锁商户用户不能选择多个商场"),
    /**
     * 单商家用户不能选择多个商场
     */
    SINGLE_SHOP_USER_TYPE_CANNOT_SELECT_MULTIPLE_MALL(513, "单商家用户不能选择多个商场"),
    /**
     * 单商家用户不能选择多个商户
     */
    SINGLE_SHOP_USER_TYPE_CANNOT_SELECT_MULTIPLE_SHOP(514, "单商家用户不能选择多个商家"),
    /**
     * 单商家用户不能选择多个商户
     */
    GROUP_MALL_USER_TYPE_CANNOT_SELECT_MULTIPLE_GROUP(515, "集团用户只能选择一个集团下的数据"),
    /**
     * 权限不存在
     */
    PERMISSION_NOT_EXIST(520, "权限不存在"),
    /**
     * 权限名称已存在
     */
    PERMISSION_NAME_EXIST(521, "权限名称已存在"),
    /**
     * 角色不存在
     */
    ROLE_NOT_EXIST(530, "角色不存在"),
    /**
     * 角色名已存在
     */
    ROLE_NAME_EXIST(531, "角色名已存在"),
    /**
     * 缺少角色配置
     */
    ROLE_CONFIG_MISSING(532, "角色配置错误"),
    /**
     * 角色版本不存在
     */
    ROLE_VERSION_NOT_EXIST(533, "角色版本不存在"),
    /**
     * 角色版本已是当前版本
     */
    ROLE_VERSION_IS_CURRENT(534, "该版本已是角色当前版本"),
    /**
     * 角色版本冲突
     */
    ROLE_VERSION_CONFLICT(535, "角色已被修改，请刷新后重试"),
    /**
     * 新增集团类角色时，集团id不能为空
     */
    GROUP_ROLE_TYPE_MUST_HAVE_GROUP_ID(540, "新增集团类角色时，集团id不能为空"),
    /**
     * 新增商场类角色时，商场id不能为空
     */
    MALL_ROLE_TYPE_MUST_HAVE_MALL_ID(541, "新增商场类角色时，商场id不能为空"),
    /**
     * 账户名为空
     */
    USER_NAME_IS_NULL(550, "账户名为空"),
    /**
     * 账户名已被使用
     */
    USER_NAME_EXIST(551, "账户名已被使用"),
    /**
     * 账户名不能包含空格
     */
    USER_NAME_SPACE_ERROR(552, "账户名不能包含空格"),
    /**
     * 手机号不能包含空格
     */
    MOBILE_SPACE_ERROR(553, "手机号不能包含空格"),
    /**
     * 用户不存在
     */
    USER_NOT_EXIST(560, "用户不存在"),
    /**
     * 不能把供应商用户更改为其他类型用户
     */
    CANNOT_CHANGE_SUPPLIER_USER_TO_OTHER_USER(570, "不能把供应商用户更改为其他类型用户"),
    /**
     * 不能把其他类型用户更改为供应商用户
     */
    CANNOT_CHANGE_OTHER_USER_TO_SUPPLIER_USER(571, "不能把其他类型用户更改为供应商用户"),

    /**
     * 导出的数据为空
     */
    EXPORT_DATA_ISNULL(580, "导出的数据为空"),
    /**
     * 导出数据过大，请重新选择条件
     */
    EXPORT_DATA_IS_TOO_MANY(581, "导出数据过大，请重新选择条件，最大允许导出1000条"),
    /**
     * 登陆设置已存在
     */
    AUTH_CONFIG_ALREADY_EXISTS(582, "登陆设置已存在"),
    /**
     * 项目分组已存在
     */
    PROJECT_GROUP_ALREADY_EXISTS(583, "项目分组已存在"),
    /**
     * 菜单数据为空
     */
    MENU_DATA_IS_NULL(590, "菜单数据为空"),
    /**
     * 菜单数据异常
     */
    MENU_DATA_IS_ERROR(591, "菜单数据异常"),
// endregion

    //region AuthAPI专用Code【801-1000】

    //endregion


    /**
     * 无意义，用作枚举值结尾
     */
    NULL_CODE(9999, "无意义，用作结尾");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    ExceptionEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static ExceptionEnum getEnum(int code) {
        for (ExceptionEnum e : ExceptionEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}
