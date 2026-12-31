package com.jd.mallcoo.custom.contract.dto.yubei;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:20
 */
public class WYDrawLotsDetailResponse {

    @ApiModelProperty(value = "ID")
    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    @ApiModelProperty(value = "标题")
    private String title;

    @ApiModelProperty(value = "预约开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime startTime;

    @ApiModelProperty(value = "预约结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime endTime;

    @ApiModelProperty(value = "预约时间")
    private String timeStr;

    @ApiModelProperty(value = "库存")
    private Integer storeCount;

    @ApiModelProperty(value = "详情头图")
    private String detailImage;

    @ApiModelProperty(value = "所需积分")
    private Double bonus;

    @ApiModelProperty(value = "卡级配置,支持卡级")
    private List<Integer> memberCardConfigList;

    @ApiModelProperty(value = "卡级配置,支持卡级")
    private List<String> memberCardConfigString;

    @ApiModelProperty(value = "商品介绍")
    private String detail;

    @ApiModelProperty(value = "一级规格名")
    private String oneSpecName;

    @ApiModelProperty(value = "二级规格名")
    private String twoSpecName;

    @ApiModelProperty(value = "商品规格")
    private List<GoodsSpecModel> goodsSpecModelList;

    @ApiModelProperty(value = "用户参与记录")
    private List<DrawLotsUserRecordModel> userRecordList;

    @ApiModelProperty(value = "ShareImage")
    private String shareImage;
    @ApiModelProperty(value = "ShareTitle")
    private String shareTitle;
    @ApiModelProperty(value = "ShareContent")
    private String shareContent;

    @ApiModelProperty(value = "签号")
    private String signNo;

    @ApiModelProperty(value = "抽签记录ID")
    private long recordID;

    @ApiModelProperty(value = "状态:1/用户已参与;2/预约未开始;3/用户等级不符;4/用户积分不足;5/已结束;6/未中签;7/中签;")
    private int statusCode;
    private String statusStr;

    @ApiModelProperty(value = "系统时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime systemTime;

    @ApiModelProperty(value = "开奖时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime drawTime;

    @ApiModelProperty(value = "抽签说明")
    private String explain;

    public String getExplain() {
        return explain;
    }

    public void setExplain(String explain) {
        this.explain = explain;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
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

    public String getTimeStr() {
        return timeStr;
    }

    public void setTimeStr(String timeStr) {
        this.timeStr = timeStr;
    }

    public Integer getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(Integer storeCount) {
        this.storeCount = storeCount;
    }

    public String getDetailImage() {
        return detailImage;
    }

    public void setDetailImage(String detailImage) {
        this.detailImage = detailImage;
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

    public List<String> getMemberCardConfigString() {
        return memberCardConfigString;
    }

    public void setMemberCardConfigString(List<String> memberCardConfigString) {
        this.memberCardConfigString = memberCardConfigString;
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

    public List<DrawLotsUserRecordModel> getUserRecordList() {
        return userRecordList;
    }

    public void setUserRecordList(List<DrawLotsUserRecordModel> userRecordList) {
        this.userRecordList = userRecordList;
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

    public String getSignNo() {
        return signNo;
    }

    public void setSignNo(String signNo) {
        this.signNo = signNo;
    }

    public long getRecordID() {
        return recordID;
    }

    public void setRecordID(long recordID) {
        this.recordID = recordID;
    }

    public int getStatusCode() {
        return statusCode;
    }

    public void setStatusCode(int statusCode) {
        this.statusCode = statusCode;
    }

    public String getStatusStr() {
        return statusStr;
    }

    public void setStatusStr(String statusStr) {
        this.statusStr = statusStr;
    }

    public LocalDateTime getDrawTime() {
        return drawTime;
    }

    public void setDrawTime(LocalDateTime drawTime) {
        this.drawTime = drawTime;
    }

    public LocalDateTime getSystemTime() {
        return systemTime;
    }

    public void setSystemTime(LocalDateTime systemTime) {
        this.systemTime = systemTime;
    }
}