package com.jd.mallcoo.crm.contract.response.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.ArrayList;
import java.util.Date;
import java.util.List;

@ApiModel(value = "用户资料")
public class UserInfoDTO {

    /**
     * 用户UID[为0表示未绑定猫酷用户]
     */
    @ApiModelProperty(value = "用户UID[为0表示未绑定猫酷用户]")
    public long userId;
    /**
     * 姓名
     */
    @ApiModelProperty(value = "姓名")
    public String userName;

    /**
     * 性别
     */
    @ApiModelProperty(value = "性别")
    public Integer gender;

    /**
     * 年龄
     */
    @ApiModelProperty(value = "年龄")
    public Integer age;

    /**
     * 生日
     */
    @ApiModelProperty(value = "生日")
    @JsonFormat(pattern = "yyyy-MM-dd", timezone = "GMT+8")
    public Date birthday;

    /**
     * 出生年
     */
    @ApiModelProperty(value = "出生年")
    public Integer birthYear;

    /**
     * 身份证件号码
     */
    @ApiModelProperty(value = "身份证件号码")
    public String idNum;

    /**
     * 邮箱
     */
    @ApiModelProperty(value = "邮箱")
    public String email;

    /**
     * 学历
     */
    @ApiModelProperty(value = "学历")
    public Integer education;

    /**
     * 婚姻状况
     */
    @ApiModelProperty(value = "婚姻状况")
    public Integer marital;

    /**
     * 是否有子女
     */
    @ApiModelProperty(value = "是否有子女")
    public Integer hasChildren;

    /**
     * 子女个数
     */
    @ApiModelProperty(value = "子女个数")
    public Integer childrenCount;

    @ApiModelProperty(value = "省份Id")
    public Long provinceId;

    @ApiModelProperty(value = "省")
    public String province;

    @ApiModelProperty(value = "城市Id")
    public Long cityId;

    @ApiModelProperty(value = "城市")
    public String city;

    @ApiModelProperty(value = "行政区Id")
    public Long districtsId;

    @ApiModelProperty(value = "行政区")
    public String districts;

    /**
     * 详细地址
     */
    public String address;

    /**
     * 职业
     */
    public String business;

    /**
     * 收入
     */
    public Integer income;
    /**
     * 交通工具
     */
    public Integer conveyance;

    /**
     * 微信号
     */
    public String wechat;

    /**
     * 推荐人
     */
    public String reference;

    /**
     * 授权码
     */
    public String inviteCode;

    /**
     * 业余爱好
     */
    public List<Integer> hobbyList;

    /**
     * 第三方卡号
     */
    public String thirdCardNo;

    /**
     * 是否接受邮递
     */
    public Integer isPostal;

    /**
     * 关注信息
     */
    public List<Integer> focusInfoList;

    /**
     * 接收信息方式
     */
    public List<Integer> acceptInfoTypeList;

    /**
     * 购物喜好
     */
    public List<Integer> shoppingInterestList;

    /**
     * 活动喜好
     */
    public List<Integer> activeInterestList;

    /**
     * 车牌号
     */
    public String carNo;


    /**
     * 备注1
     */
    public String remark1;

    /**
     * 备注2
     */
    public String remark2;

    /**
     * 备注3
     */
    public String remark3;

    /**
     * 备注4
     */
    public String remark4;

    /**
     * 备注5
     */
    public String remark5;

    /**
     * 备注6
     */
    public String remark6;

    /**
     * 备注7
     */
    public String remark7;

    /**
     * 备注8
     */
    public String remark8;

    /**
     * 备注9
     */
    public String remark9;

    /**
     * 备注10
     */
    public String remark10;

    /**
     * 备注11
     */
    public String remark11;

    /**
     * 备注12
     */
    public String remark12;

    /**
     * 备注13
     */
    public String remark13;

    /**
     * 备注14
     */
    public String remark14;

    /**
     * 备注15
     */
    public String remark15;

    /**
     * 备注16
     */
    public String remark16;

    /**
     * 备注17
     */
    public String remark17;

    /**
     * 备注18
     */
    public String remark18;

    /**
     * 备注19
     */
    public String remark19;

    /**
     * 备注20
     */
    public String remark20;

    /**
     * 集团ID
     */
    public long groupId;

    /**
     * 集团名称
     */
    public String groupName;

    /**
     * 自增主键
     */
    public long id;

    /**
     * 子女生日1
     */
    @JsonFormat(pattern = "yyyy-MM-dd", timezone = "GMT+8")
    public Date childBirthday1;

    /**
     * 子女生日2
     */
    @JsonFormat(pattern = "yyyy-MM-dd", timezone = "GMT+8")
    public Date childBirthday2;

    /**
     * 子女生日2
     */
    @JsonFormat(pattern = "yyyy-MM-dd", timezone = "GMT+8")
    public Date childBirthday3;

    /**
     * 证件类型
     */
    public Integer credentialsType;

    /**
     * 证件号
     */
    public String credentials;

    public UserInfoDTO() {
        this.hobbyList = new ArrayList<>();
        this.focusInfoList = new ArrayList<>();
        this.acceptInfoTypeList = new ArrayList<>();
        this.shoppingInterestList = new ArrayList<>();
        this.activeInterestList = new ArrayList<>();
    }

}
