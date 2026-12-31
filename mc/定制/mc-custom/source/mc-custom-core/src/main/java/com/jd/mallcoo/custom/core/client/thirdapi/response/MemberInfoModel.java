package com.jd.mallcoo.custom.core.client.thirdapi.response;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;

public class MemberInfoModel {
    //
    // 摘要:
    //     UID
    public long UID;

    //
    // 摘要:
    //     会员编号
    public String CardNo;

    //
    // 摘要:
    //     显示的卡号
    public String DisplayCardNo;

    //
    // 摘要:
    //     会员卡等级
    public String VipGrade;

    //
    // 摘要:
    //     会员卡等级名称 （废弃 屈博不使用这个字段 2017-09-26 zh）
    public String VipGradeName;

    //
    // 摘要:
    //     姓名
    public String UserName;

    //
    // 摘要:
    //     证件号码
    public String IDCard;

    //
    // 摘要:
    //     手机号
    public String Mobile;

    //
    // 摘要:
    //     开卡时间
//    @JsonFormat(pattern = "yyyy-MM-ddTHH:mm:ss")
//    public LocalDateTime ApplyTime;

    //
    // 摘要:
    //     性别 未知|0 男性|1 女性|2
    public int Gender;

    //
    // 摘要:
    //     生日
//    @JsonFormat(pattern = "yyyy-MM-ddTHH:mm:ss")
//    public LocalDateTime Birthday;

    //
    // 摘要:
    //     邮箱
    public String Email;

    //
    // 摘要:
    //     居住地址
    public String Address;

    //
    // 摘要:
    //     可用积分
    public double Bonus;

    //
    // 摘要:
    //     车牌号
    public String CarNo;

    //
    // 摘要:
    //     CRM会员卡密码
    public String Password;

    //
    // 摘要:
    //     状态
    public boolean IsEnable;

    //
    // 摘要:
    //     累计消费金额
    public double SaleAmount;

    //
    // 摘要:
    //     升级余额
    public double UpGradeCondition;

    //
    // 摘要:
    //     会员卡余额
    public double Balance;

    //
    // 摘要:
    //     渠道
    public String Channel;

    //
    // 摘要:
    //     其他 json
    public String Other;
}
