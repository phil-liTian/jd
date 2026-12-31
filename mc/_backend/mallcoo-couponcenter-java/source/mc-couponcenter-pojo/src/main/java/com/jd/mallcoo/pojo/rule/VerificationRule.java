package com.jd.mallcoo.pojo.rule;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import com.jd.mallcoo.pojo.entity.JoinMall;
import com.jd.mallcoo.pojo.entity.JoinShop;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 核销规则表
 */
@Document(collection = "VerificationRule")
public class VerificationRule {

    /**
     * 主键
     */
    @AutoIncKey
    @Id
    private long id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 集团ID
     */
    @Field("GroupID")
    private long groupID;

    /**
     * 卡券券模板ID（各券模块自己的ID）
     */
    @Field("PlatformID")
    private long platformID;

    /**
     * 参与商家集合（核销商户）
     */
    @Field("JoinShopList")
    private List<JoinShop> joinShopList;

    /**
     * 参与商场集合（核销商场）
     */
    @Field("JoinMallList")
    private List<JoinMall> joinMallList;

    /**
     * 券平台类别
     * 枚举类型 PlatformType 转换为 int
     */
    @Field("PlatformType")
    private int platformType;

    // Getters and Setters

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public long getGroupID() {
        return this.groupID;
    }

    public void setGroupID(long groupID) {
        this.groupID = groupID;
    }

    public long getPlatformID() {
        return this.platformID;
    }

    public void setPlatformID(long platformID) {
        this.platformID = platformID;
    }

    public List<JoinShop> getJoinShopList() {
        return joinShopList;
    }

    public void setJoinShopList(List<JoinShop> joinShopList) {
        this.joinShopList = joinShopList;
    }

    public List<JoinMall> getJoinMallList() {
        return joinMallList;
    }

    public void setJoinMallList(List<JoinMall> joinMallList) {
        this.joinMallList = joinMallList;
    }

    public int getPlatformType() {
        return platformType;
    }

    public void setPlatformType(int platformType) {
        this.platformType = platformType;
    }
}
