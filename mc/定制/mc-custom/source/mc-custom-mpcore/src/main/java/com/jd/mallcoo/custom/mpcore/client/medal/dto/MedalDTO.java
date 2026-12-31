package com.jd.mallcoo.custom.mpcore.client.medal.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-07-04
 */
public class MedalDTO {
    /**
     * 勋章Id
     */
    private long id;
    /**
     * 勋章名称
     */
    private String name;

    /**
     * 商场ID
     */
    private long mallID;

    /**
     * 商场名称
     */
    private String mallName;

    /**
     * 0单张，1多张
     */
    private  int photoType;

    /**
     * photoType=0单张勋章图片用户（勋章未点亮，图片显示灰色；用户勋章点亮后），photoType=1（此字段代表勋章点亮图片）
     */
    private String photo;

    /**
     * photoType=1，次字段代表未点亮的勋章图片
     */
    private String greyPhoto;

    /**
     * 展示类型 1|短期、2|长期
     */
    private int showType;

    /**
     * 展示开始时间
     */
    @JsonFormat(shape = JsonFormat.Shape.STRING, pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime showStartTime;

    /**
     * 展示结束时间
     */
    @JsonFormat(shape = JsonFormat.Shape.STRING, pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime showEndTime;

    /**
     * 说明
     */
    private String desc;

    /**
     * 权重
     */
    private Integer rank;

    /**
     * 备注
     */
    private String remark;

    /**
     * 关联任务ID
     */
    private long missionID;

    /**
     * 状态0禁用，1启用
     */
    private Integer status;

    /**
     * 勋章有效有时间
     */
    private Integer expireDay;

    /**
     * 过期计算规则
     */
    private Integer expireRule;

    private Long classifyID;

    private boolean showAcquireNum;

    private int conditionType;

    private String missionOperation;

    private Long initAcquireNum;
    /**
     * 是否分享
     */
    @JsonProperty("isShare")
    private boolean isShare;

    /**
     * 分享海报图片
     */
    private String shareBanner;

    /**
     * 勋章描述详情图片
     */
    private String medalDescImg;
    /**
     * 任务ID集合
     */
    private List<Long> missionIDs;

    /**
     * 勋章类型：0-标准勋章 1-升降级勋章
     */
    private int type;

    /**
     * 是否显示勋章获得时间
     * false：不显示 true：显示
     */
    private boolean showAcquireTime;

    /**
     * 升降级级别 1，2，3，4，5
     */
    private Integer level;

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

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public int getPhotoType() {
        return photoType;
    }

    public void setPhotoType(int photoType) {
        this.photoType = photoType;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public String getGreyPhoto() {
        return greyPhoto;
    }

    public void setGreyPhoto(String greyPhoto) {
        this.greyPhoto = greyPhoto;
    }

    public int getShowType() {
        return showType;
    }

    public void setShowType(int showType) {
        this.showType = showType;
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

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public long getMissionID() {
        return missionID;
    }

    public void setMissionID(long missionID) {
        this.missionID = missionID;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getExpireDay() {
        return expireDay;
    }

    public void setExpireDay(Integer expireDay) {
        this.expireDay = expireDay;
    }

    public Integer getExpireRule() {
        return expireRule;
    }

    public void setExpireRule(Integer expireRule) {
        this.expireRule = expireRule;
    }

    public Long getClassifyID() {
        return classifyID;
    }

    public void setClassifyID(Long classifyID) {
        this.classifyID = classifyID;
    }

    public boolean isShowAcquireNum() {
        return showAcquireNum;
    }

    public void setShowAcquireNum(boolean showAcquireNum) {
        this.showAcquireNum = showAcquireNum;
    }

    public int getConditionType() {
        return conditionType;
    }

    public void setConditionType(int conditionType) {
        this.conditionType = conditionType;
    }

    public String getMissionOperation() {
        return missionOperation;
    }

    public void setMissionOperation(String missionOperation) {
        this.missionOperation = missionOperation;
    }

    public Long getInitAcquireNum() {
        return initAcquireNum;
    }

    public void setInitAcquireNum(Long initAcquireNum) {
        this.initAcquireNum = initAcquireNum;
    }

    public boolean isShare() {
        return isShare;
    }

    public void setShare(boolean share) {
        isShare = share;
    }

    public String getShareBanner() {
        return shareBanner;
    }

    public void setShareBanner(String shareBanner) {
        this.shareBanner = shareBanner;
    }

    public String getMedalDescImg() {
        return medalDescImg;
    }

    public void setMedalDescImg(String medalDescImg) {
        this.medalDescImg = medalDescImg;
    }

    public List<Long> getMissionIDs() {
        return missionIDs;
    }

    public void setMissionIDs(List<Long> missionIDs) {
        this.missionIDs = missionIDs;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public boolean isShowAcquireTime() {
        return showAcquireTime;
    }

    public void setShowAcquireTime(boolean showAcquireTime) {
        this.showAcquireTime = showAcquireTime;
    }

    public Integer getLevel() {
        return level;
    }

    public void setLevel(Integer level) {
        this.level = level;
    }
}
