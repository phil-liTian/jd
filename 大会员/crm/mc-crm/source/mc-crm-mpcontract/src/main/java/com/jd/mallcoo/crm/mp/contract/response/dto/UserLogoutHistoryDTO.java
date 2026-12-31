package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.baomidou.mybatisplus.annotation.TableField;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * 用户注销日志
 *
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
@ApiModel("用户注销日志")
public class UserLogoutHistoryDTO extends DTOBase {

    /**
     * 集团ID from group id
     */
    @ApiModelProperty("集团ID")
    private Long groupId;

    /**
     * 项目ID from project id
     */
    @ApiModelProperty("项目ID")
    private Long projectId;

    /**
     * 用户ID
     */
    @ApiModelProperty("用户ID")
    private Long userId;

    /**
     * 手机号
     */
    @ApiModelProperty("手机号")
    private String mobile;

    /**
     * 注销类型
     */
    @ApiModelProperty("注销类型")
    private Integer logoutType;

    /**
     * 注销方式
     */
    @ApiModelProperty("注销方式")
    private Integer logoutWay;

    /**
     * 备注
     */
    @ApiModelProperty("备注")
    private String remark;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getLogoutType() {
        return logoutType;
    }

    public void setLogoutType(Integer logoutType) {
        this.logoutType = logoutType;
    }

    public Integer getLogoutWay() {
        return logoutWay;
    }

    public void setLogoutWay(Integer logoutWay) {
        this.logoutWay = logoutWay;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
