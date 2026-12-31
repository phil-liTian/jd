package com.jd.mallcoo.custom.mp.contract.request.yubei;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.response.huiju.CouponInformationModel;
import com.jd.mallcoo.custom.mp.contract.response.yubei.DrawLotsGoodsSpecModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class SaveDrawLotsInfoRequest extends IdRequest {

    @ApiModelProperty(value = "商品编号")
    private String itemNo;

    @ApiModelProperty(value = "商品标题")
    private String title;

    @ApiModelProperty(value = "备注")
    private String remarks;

    @ApiModelProperty(value = "展示开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime showStartTime;

    @ApiModelProperty(value = "展示结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private  LocalDateTime showEndTime;

    @ApiModelProperty(value = "预约开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;

    @ApiModelProperty(value = "预约结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;

    @ApiModelProperty(value = "开奖时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime drawTime;

    @ApiModelProperty(value = "是否支持白名单")
    private Boolean hasWhiteList;

    @ApiModelProperty(value = "所需积分")
    private Double bonus;

    @ApiModelProperty(value = "级配置,支持卡级")
    private List<Integer> memberCardConfigList;

    @ApiModelProperty(value = "权重")
    private int rank;

    @ApiModelProperty(value = "商品图")
    private String image;

    @ApiModelProperty(value = "商品详情头图")
    private String detailImage;

    @ApiModelProperty(value = "商品介绍")
    private String detail;

    @ApiModelProperty(value = "一级规格名")
    private String oneSpecName;

    @ApiModelProperty(value = "二级规格名")
    private String twoSpecName;

    @ApiModelProperty(value = "商品规格")
    private List<DrawLotsGoodsSpecModel> goodsSpecModelList;

    @ApiModelProperty(value = "预约商品 总库存")
    private Integer storeCount;

//    inventoryCount

    @ApiModelProperty(value = "券信息")
    private CouponInformationModel couponInfo;
    /**
     * 小程序分享配置
     */
    @ApiModelProperty(value = "ShareImage")
    private String shareImage;
    @ApiModelProperty(value = "ShareTitle")
    private String shareTitle;
    @ApiModelProperty(value = "ShareContent")
    private String shareContent;

//    @ApiModelProperty(value = "上架状态 0:下架  1:上架")
//    private int status;

    /// <summary>
    /// 更新券数量
    /// 添加为正数
    /// 减少为负数
    /// </summary>
    @ApiModelProperty(value = "更新券数量")
    private Integer updatePutInCount;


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

    public List<DrawLotsGoodsSpecModel> getGoodsSpecModelList() {
        return goodsSpecModelList;
    }

    public void setGoodsSpecModelList(List<DrawLotsGoodsSpecModel> goodsSpecModelList) {
        this.goodsSpecModelList = goodsSpecModelList;
    }

    public Integer getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(Integer storeCount) {
        this.storeCount = storeCount;
    }

    public CouponInformationModel getCouponInfo() {
        return couponInfo;
    }

    public void setCouponInfo(CouponInformationModel couponInfo) {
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

//    public int getStatus() {
//        return status;
//    }
//
//    public void setStatus(int status) {
//        this.status = status;
//    }


    public Integer getUpdatePutInCount() {
        return updatePutInCount;
    }

    public void setUpdatePutInCount(Integer updatePutInCount) {
        this.updatePutInCount = updatePutInCount;
    }
}
