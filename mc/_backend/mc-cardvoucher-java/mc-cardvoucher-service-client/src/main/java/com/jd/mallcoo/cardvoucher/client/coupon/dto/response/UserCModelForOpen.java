package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;

import java.time.LocalDateTime;
import java.util.Date;
import java.util.List;

/**
 * 用户开放平台模型
 */
@Data
public class UserCModelForOpen {

    /**
     * 用户ID
     */
    private Long UID;

    /**
     * 昵称
     */
    private String NickName;

    /**
     * 头像
     */
    private String Avatar;

    /**
     * 手机号
     * 特殊逻辑：如果mobile以"Phone"开头，则返回空字符串
     */
    private String mobile;

    public String getMobile() {
        if (mobile != null && mobile.startsWith("Phone")) {
            return "";
        }
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    /**
     * 微信openid
     */
    private String WXOPenID;

    /**
     * 异步开卡状态 (枚举类型: SyncState)
     */
    private Integer SyncState;

    /**
     * 会员卡号
     */
    private String CardNo;

    /**
     * mallcoo 会员ID
     */
    private Long CardID;

    /**
     * 第三方会员ID
     */
    private String ThirdCardID;

    private Long CardTypeID;

    /**
     * 会员卡名称
     */
    private String CardTitle;

    /**
     * 会员积分（第三方CRM非实时）
     */
    private Double Bonus;

    /**
     * 用户注册时间
     */
    private LocalDateTime UserCreateTime;

    /**
     * 会员卡开卡时间
     */
    private LocalDateTime MallCardApplyTime;

    /**
     * sns平台是否绑定
     */
    private Boolean IsMallCardSNSBind;

    /**
     * 姓名
     */
    private String UserName;

    /**
     * 性别 (枚举类型: GenderType)
     */
    private Integer Gender;

    /**
     * 年龄
     */
    private Integer Age;

    /**
     * 生日
     */
    private LocalDateTime Birthday;

    /**
     * 身份证件号码
     */
    private String IDNum;

    /**
     * 邮箱
     */
    private String Email;

    /**
     * 学历 (枚举类型: Education)
     */
    private String Education;

    /**
     * 婚姻状况 (枚举类型: Marital)
     */
    private String Marital;

    /**
     * 是否有子女 (枚举类型: HasChildren)
     */
    private String HasChildren;

    /**
     * 子女个数
     */
    private Integer ChildrenCount;

    /**
     * 省ID
     */
    private Long ProvinceID;

    /**
     * 省
     */
    private String Province;

    /**
     * 市ID
     */
    private Long CityID;

    /**
     * 市
     */
    private String City;

    /**
     * 区ID
     */
    private Long DistrictsID;

    /**
     * 区
     */
    private String Districts;

    /**
     * 省市区域{"ProvinceID":1,"CityID":2,"DistrictsID":3,"Province":"省","City":"市","Districts":"区"}
     */
    private Object ProvincialAreas;

    /**
     * 详细地址
     */
    private String Address;

    /**
     * 职业
     */
    private String Business;

    /**
     * 收入 (枚举类型: Income)
     */
    private Integer Income;

    /**
     * 交通工具 (枚举类型: Conveyance)
     */
    private Integer Conveyance;

    /**
     * 微信号
     */
    private String Wechat;

    /**
     * 推荐人
     */
    private String Reference;

    /**
     * 授权码
     */
    private String InviteCode;

    /**
     * 业余爱好 (列表类型: Hobby)
     */
    private List<String> HobbyList;

    /**
     * 第三方卡号
     */
    private String ThirdCardNo;

    /**
     * 是否接受邮递
     */
    private Boolean IsPostal;


    /**
     * 车牌号
     */
    private String CarNO;

    /**
     * 证件类型 (枚举类型: CredentialsType)
     */
    private Integer CredentialsType;

    /**
     * 证件号
     */
    private String Credentials;

    /**
     * 子女生日1
     */
    private LocalDateTime ChildrenBirthday1;

    /**
     * 子女生日2
     */
    private LocalDateTime ChildrenBirthday2;

    /**
     * 子女生日3
     */
    private LocalDateTime ChildrenBirthday3;

    /**
     * 备用字段1
     */
    private Object Remark1;

    /**
     * 备用字段2
     */
    private Object Remark2;

    /**
     * 备用字段3
     */
    private Object Remark3;

    /**
     * 备用字段4
     */
    private Object Remark4;

    /**
     * 备用字段5
     */
    private Object Remark5;

    /**
     * 备用字段6
     */
    private Object Remark6;

    /**
     * 备用字段7
     */
    private Object Remark7;

    /**
     * 备用字段8
     */
    private Object Remark8;

    /**
     * 备用字段9
     */
    private Object Remark9;

    /**
     * 备用字段10
     */
    private Object Remark10;

    /**
     * 备用字段11
     */
    private Object Remark11;

    /**
     * 备用字段12
     */
    private Object Remark12;

    /**
     * 备用字段13
     */
    private Object Remark13;

    /**
     * 备用字段14
     */
    private Object Remark14;

    /**
     * 备用字段15
     */
    private Object Remark15;

    /**
     * 备用字段16
     */
    private Object Remark16;

    /**
     * 备用字段17
     */
    private Object Remark17;

    /**
     * 备用字段18
     */
    private Object Remark18;

    /**
     * 备用字段19
     */
    private Object Remark19;

    /**
     * 备用字段20
     */
    private Object Remark20;

    /**
     * 业务来源ID{开放平台：1}
     */
    private Integer BusinessSourceID;

    /**
     * 业务来源自定义数据
     */
    private String BusinessSourceData;

    /**
     * 卡代码
     */
    private String CardCode;

    /**
     * 微信AppID
     */
    private String AppID;

}