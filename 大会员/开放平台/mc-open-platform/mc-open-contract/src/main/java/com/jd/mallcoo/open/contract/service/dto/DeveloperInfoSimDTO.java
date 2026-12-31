package com.jd.mallcoo.open.contract.service.dto;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author zhangzhiheng19
 */
public class DeveloperInfoSimDTO {

    /**
     * 开发者id
     */
    @ApiModelProperty("开发者id")
    private long id;

    /**
     * 第三方名称
     */
    @ApiModelProperty("第三方名称")
    private String name;

    /**
     * 第三方简介
     */
    @ApiModelProperty("第三方简介")
    private String desc;

    /**
     * 对接人手机号码
     */
    @ApiModelProperty("对接人手机号码")
    private String phoneNumber;

    /**
     * 对接人真实姓名
     */
    @ApiModelProperty("对接人真实姓名")
    private String realName;

    /**
     * 邮箱
     */
    @ApiModelProperty("邮箱")
    private String email;

    /**
     * 状态 1-启用 0-冻结
     */
    @ApiModelProperty("状态 1-启用 0-冻结")
    private int state;

    /**
     * 记录创建者用户名
     */
    @ApiModelProperty("记录创建者用户名")
    private String creator;

    /**
     * 记录创建时间
     */
    @ApiModelProperty("记录创建时间")
    private LocalDateTime createTime;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getPhoneNumber() {
        return phoneNumber;
    }

    public void setPhoneNumber(String phoneNumber) {
        this.phoneNumber = phoneNumber;
    }

    public String getRealName() {
        return realName;
    }

    public void setRealName(String realName) {
        this.realName = realName;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public int getState() {
        return state;
    }

    public void setState(int state) {
        this.state = state;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

}
