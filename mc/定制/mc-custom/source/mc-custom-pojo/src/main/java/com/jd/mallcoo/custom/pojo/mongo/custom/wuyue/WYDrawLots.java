package com.jd.mallcoo.custom.pojo.mongo.custom.wuyue;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.MemberCardReceiveModel;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 渝北吾悦小程序抽签商品
 */
@Document(collection = "WYDrawLots")
public class WYDrawLots extends BaseMallIdEntity {

    /**
     * 商品编号
     */
    @Field(value = "ItemNo")
    private String itemNo;
    /**
     * 商品标题
     */
    @Field(value = "Title")
    private String title;
    /**
     * 备注
     */
    @Field(value = "Remarks")
    private String remarks;

    /**
     * 展示开始时间
     */
    @Field(value = "ShowStartTime")
    private LocalDateTime showStartTime;
    /**
     * 展示结束时间
     */
    @Field(value = "ShowEndTime")
    private  LocalDateTime showEndTime;
    /**
     * 预约开始时间
     */
    @Field(value = "StartTime")
    private LocalDateTime startTime;
    /**
     * 预约结束时间
     */
    @Field(value = "EndTime")
    private LocalDateTime endTime;

    /**
     * 开奖时间
     */
    @Field(value = "DrawTime")
    private LocalDateTime drawTime;

    /**
     * 是否支持白名单
     */
    @Field(value = "HasWhiteList")
    private Boolean hasWhiteList;

    /**
     * 所需积分
     */
    @Field(value = "Bonus")
    private Double bonus;

    /**
     * 卡级配置,支持卡级
     */
    @Field(value = "MemberCardConfigList")
    private List<Integer> memberCardConfigList;

    /**
     *  权重
     */
    @Field(value = "Rank")
    private int rank;

    /**
     * 商品图
     */
    @Field(value = "Image")
    private String image;

    /**
     * 商品图
     */
    @Field(value = "DetailImage")
    private String detailImage;

    /**
     * 商品介绍
     */
    @Field(value = "Detail")
    private String detail;

    /**
     * 一级规格名
     */
    @Field(value = "OneSpecName")
    private String oneSpecName;

    /**
     * 二级规格名
     */
    @Field(value = "TwoSpecName")
    private String twoSpecName;

    /**
     * 商品规格
     */
    @Field(value = "GoodsSpecModelList")
    private List<GoodsSpecModel> goodsSpecModelList;
    /**
     * 预约商品 总库存
     */
    @Field(value = "StoreCount")
    private Integer storeCount;

//    inventoryCount

    /**
     * 券信息
     */
    @Field(value = "CouponInfo")
    private CouponInfoModel couponInfo;
    /**
     * 小程序分享配置
     */
    @Field(value = "ShareImage")
    private String shareImage;
    @Field(value = "ShareTitle")
    private String shareTitle;
    @Field(value = "ShareContent")
    private String shareContent;

    /**
     * 上架状态 0:下架  1:上架
     */
    @Field(value = "Status")
    private Integer status;

    /**
     * 开奖状态，默认0; 1:已开奖; 2:开奖失败
     */
    @Field(value = "DrawStatus")
    private int drawStatus;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;

    public String getItemNo() {
        return itemNo;
    }

    public void setItemNo(String itemNo) {
        this.itemNo = itemNo;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public LocalDateTime getShowStartTime() {
        return showStartTime;
    }

    public void setShowStartTime(LocalDateTime showStartTime) {
        this.showStartTime = showStartTime;
    }

    public LocalDateTime getShowEndTime() {
        return showEndTime;
    }

    public void setShowEndTime(LocalDateTime showEndTime) {
        this.showEndTime = showEndTime;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public LocalDateTime getDrawTime() {
        return drawTime;
    }

    public void setDrawTime(LocalDateTime drawTime) {
        this.drawTime = drawTime;
    }

    public Boolean getHasWhiteList() {
        return hasWhiteList;
    }

    public void setHasWhiteList(Boolean hasWhiteList) {
        this.hasWhiteList = hasWhiteList;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public List<Integer> getMemberCardConfigList() {
        return memberCardConfigList;
    }

    public void setMemberCardConfigList(List<Integer> memberCardConfigList) {
        this.memberCardConfigList = memberCardConfigList;
    }

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public String getDetailImage() {
        return detailImage;
    }

    public void setDetailImage(String detailImage) {
        this.detailImage = detailImage;
    }

    public String getDetail() {
        return detail;
    }

    public void setDetail(String detail) {
        this.detail = detail;
    }

    public String getOneSpecName() {
        return oneSpecName;
    }

    public void setOneSpecName(String oneSpecName) {
        this.oneSpecName = oneSpecName;
    }

    public String getTwoSpecName() {
        return twoSpecName;
    }

    public void setTwoSpecName(String twoSpecName) {
        this.twoSpecName = twoSpecName;
    }

    public List<GoodsSpecModel> getGoodsSpecModelList() {
        return goodsSpecModelList;
    }

    public void setGoodsSpecModelList(List<GoodsSpecModel> goodsSpecModelList) {
        this.goodsSpecModelList = goodsSpecModelList;
    }

    public Integer getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(Integer storeCount) {
        this.storeCount = storeCount;
    }

    public CouponInfoModel getCouponInfo() {
        return couponInfo;
    }

    public void setCouponInfo(CouponInfoModel couponInfo) {
        this.couponInfo = couponInfo;
    }

    public String getShareImage() {
        return shareImage;
    }

    public void setShareImage(String shareImage) {
        this.shareImage = shareImage;
    }

    public String getShareTitle() {
        return shareTitle;
    }

    public void setShareTitle(String shareTitle) {
        this.shareTitle = shareTitle;
    }

    public String getShareContent() {
        return shareContent;
    }

    public void setShareContent(String shareContent) {
        this.shareContent = shareContent;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public int getDrawStatus() {
        return drawStatus;
    }

    public void setDrawStatus(int drawStatus) {
        this.drawStatus = drawStatus;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }
}
