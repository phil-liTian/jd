package com.jd.mallcoo.custom.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class BaseArticleDto {
    @JsonProperty("Id")
    @ApiModelProperty(name = "Id",value = "主键ID")
    private long id;
    //region 塘主信息
    /**
     * 用户Id
     */
    @JsonProperty(value = "UserId")
    @ApiModelProperty(name = "UserId",value = "用户Id")
    private long userId;
    /**
     * 头像
     */
    @JsonProperty("Avatar")
    @ApiModelProperty(name = "Avatar",value = "头像")
    private String avatar;
    /**
     * 昵称
     */
    @JsonProperty(value = "NickName")
    @ApiModelProperty(name = "NickName",value = "昵称")
    private String nickName;
    /**
     * 标题
     */
    @JsonProperty(value = "Title")
    @ApiModelProperty(name = "Title",value = "标题")
    private String title;
    /**
     * 内容
     */
    @JsonProperty(value = "Content")
    @ApiModelProperty(name = "Content",value = "内容")
    private String content;
    /**
     * 图片
     */
    @JsonProperty(value = "Pictures")
    @ApiModelProperty(name = "Pictures",value = "内容")
    private List<String> pictures;
    /**
     * 评论数
     */
    @JsonProperty(value = "CommentCount")
    @ApiModelProperty(name = "CommentCount",value = "评论数")
    private long commentCount;
    /**
     * 点赞数
     */
    @JsonProperty(value = "LikeCount")
    @ApiModelProperty(name = "LikeCount",value = "点赞数")
    private long likeCount;
    /**
     *收藏量
     */
    @JsonProperty(value = "CollectionCount")
    @ApiModelProperty(name = "CollectionCount",value = "收藏量")
    private int collectionCount;
    /**
     * 分享数量
     */
    @JsonProperty(value = "ShareCount")
    @ApiModelProperty(name = "ShareCount",value = "分享数量")
    private long shareCount;
    /**
     * 标签信息
     */
    @JsonIgnore
    @ApiModelProperty(name = "TagInfo",value = "标签信息")
    private CommunityTagInfoDto tagInfo;

    /**
     * 标签ID
     */
    @JsonProperty(value = "TagId")
    @ApiModelProperty(name = "TagId",value = "标签Id")
    private long tagId;
    /**
     * 塘信息
     */
    @JsonIgnore
    @ApiModelProperty(name = "circleInfo",value = "塘信息")
    private CommunityCircleInfoDto circleInfo;
    /**
     * 塘ID
     */
    @JsonProperty(value = "CircleId")
    @ApiModelProperty(name = "CircleId",value = "塘ID")
    private long circleId;
    /**
     * 塘名称
     */
    @JsonProperty(value = "CircleName")
    @ApiModelProperty(name = "CircleName",value = "塘名称")
    private String circleName;

    /**
     * 背景图
     */
    @JsonProperty(value = "CircleBackground")
    @ApiModelProperty(name = "CircleBackground", value = "塘背景图")
    private String circleBackground;

    /**
     * 塘类型
     */
    @JsonProperty(value = "CircleType")
    @ApiModelProperty(name = "CircleType", value = "塘类型（1：个人塘；2：商家塘；3：商家分塘）")
    private Integer circleType;
    //endregion
    //region 判断
    /**
     * 是否当前用户发布
     */
    @JsonProperty(value = "HasPublish")
    @ApiModelProperty(name = "HasPublish",value = "是否当前用户发布")
    private boolean hasPublish;

    /**
     * 当前用户是否收藏
     */
    @JsonProperty(value = "hasCollection")
    @ApiModelProperty(name = "hasCollection",value = "当前用户是否收藏")
    private boolean hasCollection;

    /**
     * 当前用户是否点赞
     */
    @JsonProperty(value = "hasLike")
    @ApiModelProperty(name = "hasLike",value = "当前用户是否点赞")
    private boolean hasLike;


    /**
     * 状态
     * 1.正常：
     *      1.人工审核状态为”审核通过“
     *      2.自动审核状态为“正常”或“风险”，人工审核状态为“未审核”
     * 2.置顶：
     *      塘主对状态为“正常”的帖成功执行“置顶”操作
     * -1.冻结:
     *      人工审核状态为“待审核”
     * 0.删除:
     *      1.被执行”删除“操作（操作“删除”帖或“删除”塘）
     *      2.人工审核状态为“不通过”
     */
    @JsonProperty(value = "Status")
    @ApiModelProperty(name = "Status",value = "1.正常;2.置顶;-1.冻结;0.删除")
    private Integer status;

    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @ApiModelProperty(name = "CreateTime",value = "创建时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime createTime;

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Integer getCircleType() {
        return circleType;
    }

    public void setCircleType(Integer circleType) {
        this.circleType = circleType;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getCircleBackground() {
        return circleBackground;
    }

    public void setCircleBackground(String circleBackground) {
        this.circleBackground = circleBackground;
    }

    public CommunityTagInfoDto getTagInfo() {
        return tagInfo;
    }

    public void setTagId(long tagId) {
        this.tagId = tagId;
    }

    public CommunityCircleInfoDto getCircleInfo() {
        return circleInfo;
    }

    public void setCircleId(long circleId) {
        this.circleId = circleId;
    }

    public void setCircleName(String circleName) {
        this.circleName = circleName;
    }

    public boolean isHasPublish() {
        return hasPublish;
    }

    public void setHasPublish(boolean hasPublish) {
        this.hasPublish = hasPublish;
    }

    public boolean isHasCollection() {
        return hasCollection;
    }

    public void setHasCollection(boolean hasCollection) {
        this.hasCollection = hasCollection;
    }

    public boolean isHasLike() {
        return hasLike;
    }

    public void setHasLike(boolean hasLike) {
        this.hasLike = hasLike;
    }
    //endregion

    public long getShareCount() {
        return shareCount;
    }

    public void setShareCount(long shareCount) {
        this.shareCount = shareCount;
    }

    public void setTagInfo(CommunityTagInfoDto tagInfo) {
        this.tagInfo = tagInfo;
    }

    public long getTagId() {
        if(this.tagInfo!=null){
            return  tagInfo.getId();
        }else{
            return  0;
        }
    }


    public void setCircleInfo(CommunityCircleInfoDto circleInfo) {
        this.circleInfo = circleInfo;
    }

    public long getCircleId() {
        if(this.circleInfo!=null){
            return  circleInfo.getId();
        }else{
            return  0;
        }
    }


    public String getCircleName() {
        if(this.circleInfo!=null){
            return  circleInfo.getName();
        }else{
            return  "";
        }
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

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public List<String> getPictures() {
        return pictures;
    }

    public void setPictures(List<String> pictures) {
        this.pictures = pictures;
    }

    public long getCommentCount() {
        return commentCount;
    }

    public void setCommentCount(long commentCount) {
        this.commentCount = commentCount;
    }

    public long getLikeCount() {
        return likeCount;
    }

    public void setLikeCount(long likeCount) {
        this.likeCount = likeCount;
    }

    public int getCollectionCount() {
        return collectionCount;
    }

    public void setCollectionCount(int collectionCount) {
        this.collectionCount = collectionCount;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }
}
