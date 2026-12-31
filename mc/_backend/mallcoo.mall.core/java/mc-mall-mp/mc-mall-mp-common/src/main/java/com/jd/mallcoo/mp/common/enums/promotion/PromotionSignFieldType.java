package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 报名字段类型
 */
public enum PromotionSignFieldType implements CommonEnum {
    UserName(0, "姓名"),
    Gender(1, "性别"),
    Mobile(2, "手机号"),
    Email(3, "邮箱"),
    SignUpReason(4, "报名理由"),
    CompanionCount(5, "同行人数"),
    InviteCode(6, "邀请码"),
    Reference(7, "推荐人"),
    IDNum(8, "身份证"),
    Age(9, "年龄"),
    Birthday(10, "生日"),
    Education(11, "学历"),
    Business(12, "职业"),
    Constellation(13, "星座"),
    ActiveInterest(14, "活动喜好"),
    FocusInfo(15, "关注信息"),
    Hobby(16, "业余爱好"),
    ShoppingInterest(17, "购物喜好"),
    Income(18, "收入"),
    Marital(19, "婚姻状况"),
    HasChildren(20, "是否有子女"),
    ChildrenCount(21, "子女个数"),
    Province(22, "省市区"),
    FamilyMemberCount(23, "家庭成员个数"),
    Address(24, "详细地址"),
    AcceptInfoType(25, "接收信息方式"),
    IsPostal(26, "是否接受邮递"),
    Conveyance(27, "交通工具"),
    CarNO(28, "车牌号"),
    Wechat(29, "微信号"),
    ThirdCardNo(30, "第三方卡号"),
    Message(31, "留言");
    
    private final int code;
    private final String desc;
    
    PromotionSignFieldType(int code, String desc) {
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
