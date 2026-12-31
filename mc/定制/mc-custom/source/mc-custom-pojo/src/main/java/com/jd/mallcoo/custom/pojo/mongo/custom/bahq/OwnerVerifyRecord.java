package com.jd.mallcoo.custom.pojo.mongo.custom.bahq;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Description 宝安华强业主认证记录表
 * @Author qianbingshun.1
 * @Date 2025/10/17 16:12
 **/
@Document(value = "BAHQOwnerVerifyRecord")
public class OwnerVerifyRecord extends BaseMallIdEntity {

    /**
     * 业主姓名
     */
    @Field(value = "OwnerName")
    private String ownerName;

    /**
     * 身份证号
     */
    @Field(value = "OwnerIDNumber")
    private String ownerIDNumber;

    /**
     * 小区名称
     */
    @Field(value = "CommunityName")
    private String communityName;

    /**
     * 小区编码
     */
    @Field(value = "CommunityCode")
    private String communityCode;

    /**
     * 楼栋名称
     */
    @Field(value = "BuildingName")
    private String buildingName;

    /**
     * 楼栋编码
     */
    @Field(value = "BuildingCode")
    private String buildingCode;

    /**
     * 楼层
     */
    @Field(value = "Floor")
    private String floor;

    /**
     * 室号
     */
    @Field(value = "RoomNo")
    private String roomNo;


    /**
     * 附件地址
     */
    @Field(value = "Affixes")
    private List<String> affixes;

    /**
     * 业主 系统用户ID
     */
    @Field(value = "OwnerUid")
    private String ownerUid;

    /**
     * 业主 系统用户名
     */
    @Field(value = "OwnerUsername")
    private String ownerUsername;

    @Field(value = "OwnerPhone")
    private String ownerPhone;

    @Field(value = "OwnerMallCardNo")
    private String ownerMallCardNo;

    /**
     * 认证审核状态 审核状态:0-审核中,1-审核不通过,2-审核通过
     */
    @Field(value = "ReviewStatus")
    private Integer reviewStatus;

    /**
     * 认证审核人ID
     */
    @Field(value = "ReviewerId")
    private Long reviewerId;

    /**
     * 认证审核人姓名
     */
    @Field(value = "ReviewerName")
    private String reviewerName;

    /**
     * 认证审核时间
     */
    @Field(value = "ReviewTime")
    private LocalDateTime reviewTime;

    /**
     * 认证审核备注
     */
    @Field(value = "ReviewDesc")
    private String reviewDesc;

    /**
     * 业主原卡级
     */
    @Field(value = "BeforeCardLevel")
    private Integer beforeCardLevel;

    /**
     * 业主原卡级名称
     */
    @Field(value = "BeforeCardLevelName")
    private String beforeCardLevelName;

    /**
     * 颁发的业主勋章ID
     */
    @Field(value = "MedalId")
    private Long medalId;

    @Field("RemoverID")
    private Long removerId;

    /**
     * 业主删除人
     */
    @Field("Remover")
    private String remover;

    /**
     * 业主删除时间
     */
    @Field("RemoveTime")
    private LocalDateTime removeTime;

    public String getOwnerName() {
        return ownerName;
    }

    public void setOwnerName(String ownerName) {
        this.ownerName = ownerName;
    }

    public String getOwnerIDNumber() {
        return ownerIDNumber;
    }

    public void setOwnerIDNumber(String ownerIDNumber) {
        this.ownerIDNumber = ownerIDNumber;
    }

    public String getCommunityName() {
        return communityName;
    }

    public void setCommunityName(String communityName) {
        this.communityName = communityName;
    }

    public String getCommunityCode() {
        return communityCode;
    }

    public void setCommunityCode(String communityCode) {
        this.communityCode = communityCode;
    }

    public String getBuildingName() {
        return buildingName;
    }

    public void setBuildingName(String buildingName) {
        this.buildingName = buildingName;
    }

    public String getBuildingCode() {
        return buildingCode;
    }

    public void setBuildingCode(String buildingCode) {
        this.buildingCode = buildingCode;
    }

    public String getFloor() {
        return floor;
    }

    public void setFloor(String floor) {
        this.floor = floor;
    }

    public String getRoomNo() {
        return roomNo;
    }

    public void setRoomNo(String roomNo) {
        this.roomNo = roomNo;
    }

    public List<String> getAffixes() {
        return affixes;
    }

    public void setAffixes(List<String> affixes) {
        this.affixes = affixes;
    }

    public String getOwnerUid() {
        return ownerUid;
    }

    public void setOwnerUid(String ownerUid) {
        this.ownerUid = ownerUid;
    }

    public String getOwnerUsername() {
        return ownerUsername;
    }

    public void setOwnerUsername(String ownerUsername) {
        this.ownerUsername = ownerUsername;
    }

    public Integer getReviewStatus() {
        return reviewStatus;
    }

    public void setReviewStatus(Integer reviewStatus) {
        this.reviewStatus = reviewStatus;
    }

    public Long getReviewerId() {
        return reviewerId;
    }

    public void setReviewerId(Long reviewerId) {
        this.reviewerId = reviewerId;
    }

    public String getReviewerName() {
        return reviewerName;
    }

    public void setReviewerName(String reviewerName) {
        this.reviewerName = reviewerName;
    }

    public LocalDateTime getReviewTime() {
        return reviewTime;
    }

    public void setReviewTime(LocalDateTime reviewTime) {
        this.reviewTime = reviewTime;
    }

    public String getReviewDesc() {
        return reviewDesc;
    }

    public void setReviewDesc(String reviewDesc) {
        this.reviewDesc = reviewDesc;
    }

    public String getOwnerPhone() {
        return ownerPhone;
    }

    public void setOwnerPhone(String ownerPhone) {
        this.ownerPhone = ownerPhone;
    }

    public String getOwnerMallCardNo() {
        return ownerMallCardNo;
    }

    public void setOwnerMallCardNo(String ownerMallCardNo) {
        this.ownerMallCardNo = ownerMallCardNo;
    }

    public Integer getBeforeCardLevel() {
        return beforeCardLevel;
    }

    public void setBeforeCardLevel(Integer beforeCardLevel) {
        this.beforeCardLevel = beforeCardLevel;
    }

    public String getBeforeCardLevelName() {
        return beforeCardLevelName;
    }

    public void setBeforeCardLevelName(String beforeCardLevelName) {
        this.beforeCardLevelName = beforeCardLevelName;
    }

    public Long getMedalId() {
        return medalId;
    }

    public void setMedalId(Long medalId) {
        this.medalId = medalId;
    }

    public Long getRemoverId() {
        return removerId;
    }

    public void setRemoverId(Long removerId) {
        this.removerId = removerId;
    }

    public String getRemover() {
        return remover;
    }

    public void setRemover(String remover) {
        this.remover = remover;
    }

    public LocalDateTime getRemoveTime() {
        return removeTime;
    }

    public void setRemoveTime(LocalDateTime removeTime) {
        this.removeTime = removeTime;
    }

}
