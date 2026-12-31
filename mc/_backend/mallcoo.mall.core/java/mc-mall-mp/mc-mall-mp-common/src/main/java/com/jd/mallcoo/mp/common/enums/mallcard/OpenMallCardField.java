package com.jd.mallcoo.mp.common.enums.mallcard;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 开卡字段枚举
 */
public enum OpenMallCardField implements CommonEnum {
    /**
     * 姓名
     */
    UserName(0, "姓名"),
    /**
     * 手机
     */
    Mobile(1, "手机"),
    /**
     * 性别
     */
    Gender(2, "性别"),
    /**
     * 身份证
     */
    IDNum(3, "身份证"),
    /**
     * 生日
     */
    Birthday(4, "生日"),
    /**
     * 地址
     */
    Address(5, "地址"),
    /**
     * 职业
     */
    Business(6, "职业"),
    /**
     * 星云卡号
     */
    XingYUNCardNO(7, "星云卡号"),
    /**
     * 年龄
     */
    Age(8, "年龄"),
    /**
     * 邮箱
     */
    Email(9, "邮箱"),
    /**
     * 学历
     */
    Education(10, "学历"),
    /**
     * 婚姻状况
     */
    Marital(11, "婚姻状况"),
    /**
     * 是否有子女
     */
    HasChildren(12, "是否有子女"),
    /**
     * 子女个数
     */
    ChildrenCount(13, "子女个数"),
    /**
     * 省市区
     */
    Province(14, "省市区"),
    /**
     * 收入
     */
    Income(15, "收入"),
    /**
     * 交通工具
     */
    Conveyance(16, "交通工具"),
    /**
     * 微信号
     */
    Wechat(17, "微信号"),
    /**
     * 推荐人
     */
    Reference(18, "推荐人"),
    /**
     * 邀请码
     */
    InviteCode(19, "邀请码"),
    /**
     * 业余爱好
     */
    Hobby(20, "业余爱好"),
    /**
     * 第三方卡号
     */
    ThirdCardNo(21, "第三方卡号"),
    /**
     * 是否接受邮递
     */
    IsPostal(22, "是否接受邮递"),
    /**
     * 关注信息
     */
    FocusInfo(23, "关注信息"),
    /**
     * 接收信息方式
     */
    AcceptInfoType(24, "接收信息方式"),
    /**
     * 购物喜好
     */
    ShoppingInterest(25, "购物喜好"),
    /**
     * 活动喜好
     */
    ActiveInterest(26, "活动喜好"),
    /**
     * 车牌号
     */
    CarNO(27, "车牌号"),
    /**
     * 备注1
     */
    Remark1(28, "备注1"),
    /**
     * 备注2
     */
    Remark2(29, "备注2"),
    /**
     * 备注3
     */
    Remark3(30, "备注3"),
    /**
     * 备注4
     */
    Remark4(31, "备注4"),
    /**
     * 备注5
     */
    Remark5(32, "备注5"),
    /**
     * 备注6
     */
    Remark6(33, "备注6"),
    /**
     * 备注7
     */
    Remark7(34, "备注7"),
    /**
     * 备注8
     */
    Remark8(35, "备注8"),
    /**
     * 备注9
     */
    Remark9(36, "备注9"),
    /**
     * 备注10
     */
    Remark10(37, "备注10"),
    /**
     * 备注11
     */
    Remark11(38, "备注11"),
    /**
     * 备注12
     */
    Remark12(39, "备注12"),
    /**
     * 备注13
     */
    Remark13(40, "备注13"),
    /**
     * 备注14
     */
    Remark14(41, "备注14"),
    /**
     * 备注15
     */
    Remark15(42, "备注15"),
    /**
     * 备注16
     */
    Remark16(43, "备注16"),
    /**
     * 备注17
     */
    Remark17(44, "备注17"),
    /**
     * 备注18
     */
    Remark18(45, "备注18"),
    /**
     * 备注19
     */
    Remark19(46, "备注19"),
    /**
     * 备注20
     */
    Remark20(47, "备注20"),
    /**
     * 证件
     */
    Credentials(48, "证件"),
    /**
     * 子女生日1
     */
    ChildrenBirthday1(49, "子女生日1"),
    /**
     * 子女生日2
     */
    ChildrenBirthday2(50, "子女生日2"),
    /**
     * 子女生日3
     */
    ChildrenBirthday3(51, "子女生日3");

    private final int code;
    private final String desc;

    OpenMallCardField(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}