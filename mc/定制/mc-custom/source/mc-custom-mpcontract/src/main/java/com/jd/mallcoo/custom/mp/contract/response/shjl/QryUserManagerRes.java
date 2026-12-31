package com.jd.mallcoo.custom.mp.contract.response.shjl;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @Autor： ygm
 * @date： 2022/2/25
 * @description：
 */
public class QryUserManagerRes extends BaseDto {

    @ApiModelProperty(value = "导出编号")
    @ExcelAttribute(order = 1, headerName = "编号")
    private String idStr;

    /**
     * 账号
     */
    @ApiModelProperty(value = "账号")
    @ExcelAttribute(order = 2, headerName = "账号")
    private Long userId;

    /**
     * 姓名
     */
    @ApiModelProperty(value = "姓名")
    @ExcelAttribute(order = 3, headerName = "姓名")
    private String userName;

    /**
     * 商家ID
     */
    @ApiModelProperty(value = "商家ID")
    private String storeId;

    /**
     * 商家名称
     */
    @ApiModelProperty(value = "商家名称")
    @ExcelAttribute(order = 4, headerName = "所属商家")
    private String storeName;

    /**
     * 所属角色
     */
    @ApiModelProperty(value = "所属角色")
    private Integer roleType;

    /**
     * 所属角色字符串
     */
    @ApiModelProperty(value = "所属角色字符串")
    @ExcelAttribute(order = 5, headerName = "所属角色")
    private String roleTypeStr;

    /**
     * 联系方式
     */
    @ApiModelProperty(value = "联系方式")
    @ExcelAttribute(order = 6, headerName = "联系方式")
    private String phone;

    /**
     * 用户状态
     */
    @ApiModelProperty(value = "用户状态")
    private Integer userStatus;

    /**
     * 用户状态字符串
     */
    @ApiModelProperty(value = "用户状态字符串")
    @ExcelAttribute(order = 9, headerName = "状态")
    private String userStatusStr;

    /**
     * 上次登录时间
     */
    @ApiModelProperty(value = "上次登录时间")
    @ExcelAttribute(order = 8, headerName = "上次登录时间", dateTimeFormatString = DateTimeUtil.DATETIME_FORMAT)
    private LocalDateTime lastLoginTime;

    @ApiModelProperty(value = "创建时间字符串")
    @ExcelAttribute(order = 7, headerName = "创建时间")
    private String createTimeStr;

    public String getIdStr() {
        return idStr;
    }

    public void setIdStr(String idStr) {
        this.idStr = idStr;
    }

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public void setCreateTimeStr(String createTimeStr) {
        this.createTimeStr = createTimeStr;
    }

    public String getRoleTypeStr() {
        return roleTypeStr;
    }

    public void setRoleTypeStr(String roleTypeStr) {
        this.roleTypeStr = roleTypeStr;
    }

    public String getUserStatusStr() {
        return userStatusStr;
    }

    public void setUserStatusStr(String userStatusStr) {
        this.userStatusStr = userStatusStr;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getStoreId() {
        return storeId;
    }

    public void setStoreId(String storeId) {
        this.storeId = storeId;
    }

    public String getStoreName() {
        return storeName;
    }

    public void setStoreName(String storeName) {
        this.storeName = storeName;
    }

    public Integer getRoleType() {
        return roleType;
    }

    public void setRoleType(Integer roleType) {
        this.roleType = roleType;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public Integer getUserStatus() {
        return userStatus;
    }

    public void setUserStatus(Integer userStatus) {
        this.userStatus = userStatus;
    }

    public LocalDateTime getLastLoginTime() {
        return lastLoginTime;
    }

    public void setLastLoginTime(LocalDateTime lastLoginTime) {
        this.lastLoginTime = lastLoginTime;
    }
}
