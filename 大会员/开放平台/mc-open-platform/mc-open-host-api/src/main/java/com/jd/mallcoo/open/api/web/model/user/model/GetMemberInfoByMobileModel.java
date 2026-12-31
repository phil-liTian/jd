package com.jd.mallcoo.open.api.web.model.user.model;

import lombok.Data;
import java.util.Date;
import java.util.List;

/**
 * 通过手机号获取会员详情模型
 */
@Data
public class GetMemberInfoByMobileModel implements MemberInfoFields {
    /**
     * 开放平台用户ID
     */
    private String openUserID;
    /**
     * 昵称
     */
    private String nickName;
    /**
     * 头像
     */
    private String avatar;
    /**
     * 手机号
     */
    private String mobile;
    /**
     * 国际区号
     */
    private String internationalMobileCode;
    /**
     * 微信OpenID
     */
    private String wxOpenID;
    /**
     * 会员卡号
     */
    private String mallCardNo;
    /**
     * 会员卡名称
     */
    private String mallCardName;
    /**
     * 第三方会员ID
     */
    private String thirdPartyCardID;
    /**
     * 第三方会员卡号
     */
    private String thirdPartyCardNo;
    /**
     * 积分
     */
    private Double score;
    /**
     * 会员卡类型ID
     */
    private Long mallCardTypeID;
    /**
     * 用户名
     */
    private String userName;
    /**
     * 性别
     */
    private Integer gender;
    /**
     * 年龄
     */
    private Integer age;
    /**
     * 生日
     */
    private String birthday;
    /**
     * 用户创建时间
     */
    private Date userCreateTime;
    /**
     * 会员卡申请时间
     */
    private Date mallCardApplyTime;
    /**
     * 来源商场ID
     */
    private Long sourceMallID;
    /**
     * 身份证件号码
     */
    private String idNum;
    /**
     * 邮箱
     */
    private String email;
    /**
     * 学历
     */
    private Integer education;
    /**
     * 婚姻状况
     */
    private Integer marital;
    /**
     * 是否有子女
     */
    private Integer hasChildren;
    /**
     * 子女个数
     */
    private Integer childrenCount;
    /**
     * 省市区
     */
    private String provincialAreas;
    /**
     * 详细地址
     */
    private String address;
    /**
     * 职业
     */
    private String business;
    /**
     * 收入
     */
    private Integer income;
    /**
     * 交通工具
     */
    private Integer conveyance;
    /**
     * 微信号
     */
    private String wechat;
    /**
     * 推荐人
     */
    private String reference;
    /**
     * 业余爱好
     */
    private List<Integer> hobbyList;
    /**
     * 第三方卡号
     */
    private String thirdCardNo;
    /**
     * 是否接受邮递
     */
    private Boolean isPostal;
    /**
     * 关注信息
     */
    private List<Integer> focusInfoList;
    /**
     * 接收信息方式
     */
    private List<Integer> acceptInfoTypeList;
    /**
     * 购物喜好
     */
    private List<Integer> shoppingInterestList;
    /**
     * 活动喜好
     */
    private List<Integer> activeInterestList;
    /**
     * 车牌号
     */
    private String carNO;
    /**
     * 邀请码
     */
    private String inviteCode;
    /**
     * 备用字段1
     */
    private String remark1;
    /**
     * 备用字段2
     */
    private String remark2;
    /**
     * 备用字段3
     */
    private String remark3;
    /**
     * 备用字段4
     */
    private String remark4;
    /**
     * 备用字段5
     */
    private String remark5;
    /**
     * 备用字段6
     */
    private String remark6;
    /**
     * 备用字段7
     */
    private String remark7;
    /**
     * 备用字段8
     */
    private String remark8;
    /**
     * 备用字段9
     */
    private String remark9;
    /**
     * 备用字段10
     */
    private String remark10;
    /**
     * 备用字段11
     */
    private String remark11;
    /**
     * 备用字段12
     */
    private String remark12;
    /**
     * 备用字段13
     */
    private String remark13;
    /**
     * 备用字段14
     */
    private String remark14;
    /**
     * 备用字段15
     */
    private String remark15;
    /**
     * 备用字段16
     */
    private String remark16;
    /**
     * 备用字段17
     */
    private String remark17;
    /**
     * 备用字段18
     */
    private String remark18;
    /**
     * 备用字段19
     */
    private String remark19;
    /**
     * 备用字段20
     */
    private String remark20;
}
