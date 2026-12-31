package com.jd.mallcoo.custom.pojo.mongo.custom.shjl;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallNameEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @Autor： ygm
 * @date： 2022/2/21
 * @description：商户激励账号管理实体类
 */
@Document(collection = "SHJLUserManager")
public class SHJLUserManager extends BaseMallNameEntity {

    /**
     * 账号
     */
    @Field(value = "UserId")
    private Long userId;

    /**
     * 姓名
     */
    @Field(value = "UserName")
    private String userName;

    /**
     * 商家ID
     */
    @Field(value = "StoreId")
    private Long storeId;

    /**
     * 商家名称
     */
    @Field(value = "StoreName")
    private String storeName;

    /**
     * 所属角色
     */
    @Field(value = "RoleType")
    private Integer roleType;

    /**
     * 联系方式
     */
    @Field(value = "Phone")
    private String phone;

    /**
     * 用户状态
     */
    @Field(value = "UserStatus")
    private Integer userStatus;

    /**
     * 上次登录时间
     */
    @Field(value = "LastLoginTime")
    private LocalDateTime lastLoginTime;

    /**
     * Openid
     */
    @Field(value = "OpenId")
    private String openid;
    /**
     * Unionid
     */
    @Field(value = "UnionId")
    private String unionid;

    /**
     * 用户头像
     */
    @Field(value = "Avatar")
    private String avatar;

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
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

    public Long getStoreId() {
        return storeId;
    }

    public void setStoreId(Long storeId) {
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

    public String getOpenid() {
        return openid;
    }

    public void setOpenid(String openid) {
        this.openid = openid;
    }

    public String getUnionid() {
        return unionid;
    }

    public void setUnionid(String unionid) {
        this.unionid = unionid;
    }
}
