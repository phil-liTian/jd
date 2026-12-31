package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfo;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-15
 */
@Document(collection = "CommunityDraftCircle")
public class CommunityDraftCircle extends BaseIDEntity {
    //region 塘主信息
    @Field(value = "UserId")
    private long userId;
    /**
     * 头像
     */
    @Field("Avatar")
    private String avatar;
    /**
     * 昵称
     */
    @Field(value = "NickName")
    private String nickName;
    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;
    //endregion
    /**
     * 圈子编号
     */
    @Field(value = "CircleNo")
    private String circleNo;
    /**
     * 类型
     * 1：个人塘
     * 2：商家塘
     * 3：商家分塘
     */
    @Field(value = "Type")
    private Integer type;
    /**
     * 审核类型
     * 1：创建申请
     * 2：变更申请
     */
    @Field(value = "ApplyType")
    private Integer applyType;
    /**
     * 名称
     */
    @Field(value = "Name")
    private String name;
    /**
     * 简介
     */
    @Field(value = "BriefIntro")
    private String briefIntro;
    /**
     * 商户信息
     */
    @Field(value = "ShopInfo")
    private ShopInfo shopInfo;
    /**
     * 商户资料
     */
    @Field(value = "ShopData")
    private String shopData;
    /**
     * 是否展示商家信息
     */
    @Field(value = "HasShowShopInfo")
    private boolean hasShowShopInfo;
    /**
     * 标签信息
     */
    @Field(value = "TagInfo")
    private CommunityTagInfo tagInfo;
    /**
     * 背景图
     */
    @Field(value = "Background")
    private String background;

    /**
     * 审核状态
     * -3：驳回
     * -2:已撤销
     * -1:审核不通过
     * 0:待审核
     * 1:审核通过
     */
    @Field(value = "AuditStatus")
    private Integer auditStatus;
    /**
     * 申请信息
     */
    @Field(value = "AuditInfo")
    private OperateLog auditInfo;
    /**
     * 备注
     */
    @Field(value = "Remarks")
    private  String remarks;
    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;

    public boolean isHasShowShopInfo() {
        return hasShowShopInfo;
    }

    public void setHasShowShopInfo(boolean hasShowShopInfo) {
        this.hasShowShopInfo = hasShowShopInfo;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCircleNo() {
        return circleNo;
    }

    public void setCircleNo(String circleNo) {
        this.circleNo = circleNo;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Integer getApplyType() {
        return applyType;
    }

    public void setApplyType(Integer applyType) {
        this.applyType = applyType;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getBriefIntro() {
        return briefIntro;
    }

    public void setBriefIntro(String briefIntro) {
        this.briefIntro = briefIntro;
    }

    public ShopInfo getShopInfo() {
        return shopInfo;
    }

    public void setShopInfo(ShopInfo shopInfo) {
        this.shopInfo = shopInfo;
    }

    public String getShopData() {
        return shopData;
    }

    public void setShopData(String shopData) {
        this.shopData = shopData;
    }

    public CommunityTagInfo getTagInfo() {
        return tagInfo;
    }

    public void setTagInfo(CommunityTagInfo tagInfo) {
        this.tagInfo = tagInfo;
    }

    public String getBackground() {
        return background;
    }

    public void setBackground(String background) {
        this.background = background;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public OperateLog getAuditInfo() {
        return auditInfo;
    }

    public void setAuditInfo(OperateLog auditInfo) {
        this.auditInfo = auditInfo;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }
}
