package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import java.util.List;

/**
 * @author zzc
 */
@ApiModel(value = "用户注册")
public class RegisterRequest {
    /**
     * 项目Id
     */
    @Min(1)
    @ApiModelProperty(value = "项目Id")
    private long projectId;
    /**
     * 用户密码
     */
    @ApiModelProperty(value = "用户密码")
    private String password;
    /**
     * 手机号
     */
    @NotBlank
    @ApiModelProperty(value = "手机号")
    private String mobile;
    /**
     * 用户信息
     */
    @ApiModelProperty(value = "用户信息")
    private String userInfo;
    /**
     * openid
     */
    @ApiModelProperty(value = "openid")
    private String openId;
    /**
     * 平台类型
     */
    @ApiModelProperty(value = "平台类型")
    private int snsType;
    /**
     * 设备类型
     */
    @ApiModelProperty(value = "设备类型")
    private int deviceType;
    /**
     * 应用类型
     */
    @ApiModelProperty(value = "originSystem")
    private long originSystem;

    @ApiModelProperty(value = "开卡来源")
    private Long dataSource;
    /**
     * 会员标签ID
     */
    @ApiModelProperty(value = "会员标签ID")
    private List<Long> tagIdList;

    @ApiModelProperty(value = "会员等级ID（备注：如果填0则使用系统中设置的新会员卡等级）")
    private long memberCardConfigId;
    /**
     * 业务来源ID{开放平台：1}
     */
    @ApiModelProperty(value = "业务来源ID{开放平台：1}")
    private String businessSourceId;

    /**
     * 业务来源自定义数据
     */
    @ApiModelProperty(value = "业务来源自定义数据")
    private String businessSourceData;

    @ApiModelProperty(value = "会员卡号")
    private String cardNo;

    /**
     * 操作人id
     */
    @ApiModelProperty(value = "操作人id")
    private long operateId;

    /**
     * 操作人姓名
     */
    @ApiModelProperty(value = "操作人姓名")
    private String operator;

    public long getProjectId() {
        return projectId;
    }

    public void setProjectId(long projectId) {
        this.projectId = projectId;
    }

    public String getPassword() {
        return password;
    }

    public void setPassword(String password) {
        this.password = password;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getUserInfo() {
        return userInfo;
    }

    public void setUserInfo(String userInfo) {
        this.userInfo = userInfo;
    }

    public String getOpenId() {
        return openId;
    }

    public void setOpenId(String openId) {
        this.openId = openId;
    }

    public int getSnsType() {
        return snsType;
    }

    public void setSnsType(int snsType) {
        this.snsType = snsType;
    }

    public int getDeviceType() {
        return deviceType;
    }

    public void setDeviceType(int deviceType) {
        this.deviceType = deviceType;
    }

    public Long getDataSource() {
        return dataSource;
    }

    public void setDataSource(Long dataSource) {
        this.dataSource = dataSource;
    }

    public List<Long> getTagIdList() {
        return tagIdList;
    }

    public void setTagIdList(List<Long> tagIdList) {
        this.tagIdList = tagIdList;
    }

    public long getMemberCardConfigId() {
        return memberCardConfigId;
    }

    public void setMemberCardConfigId(long memberCardConfigId) {
        this.memberCardConfigId = memberCardConfigId;
    }

    public String getBusinessSourceId() {
        return businessSourceId;
    }

    public void setBusinessSourceId(String businessSourceId) {
        this.businessSourceId = businessSourceId;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public long getOriginSystem() {
        return originSystem;
    }

    public void setOriginSystem(long originSystem) {
        this.originSystem = originSystem;
    }

    public long getOperateId() {
        return operateId;
    }

    public void setOperateId(long operateId) {
        this.operateId = operateId;
    }

    public String getOperator() {
        return operator;
    }

    public void setOperator(String operator) {
        this.operator = operator;
    }
}
