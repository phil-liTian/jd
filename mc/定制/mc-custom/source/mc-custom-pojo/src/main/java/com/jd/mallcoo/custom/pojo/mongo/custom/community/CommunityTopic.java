package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-12-01
 */
@Document(collection = "CommunityTopic")
public class CommunityTopic  extends BaseMallIdEntity {
    /**
     * 标签名称
     */
    @Field(value = "Name")
    private String name;
    /**
     * 大标签名称
     */
    @Field(value = "LabelName")
    private String labelName;
    /**
     * 大标签ID
     */
    @Field(value = "LabelId")
    private long labelId;

    /**
     * 状态
     * -1:删除
     * 0：停用
     * 1：正常
     * 2：推荐
     */
    @Field(value = "Status")
    private int status;
    /**
     * 来源
     * 0：c端
     * 1：后台
     */
    @Field(value = "Source")
    private int source;
    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;
    /**
     * 最后一次人工日志
     */
    @Field(value = "ManualLog")
    private OperateLog manualLog;
    //region 帖子的累计点赞量，阅读量，评论量，转发量，收藏量，帖子总数
    /**
     * 评论数
     */
    @Field(value = "CommentCount")
    private long commentCount;
    /**
     * 点赞数
     */
    @Field(value = "LikeCount")
    private long likeCount;
    /**
     *收藏量
     */
    @Field(value = "CollectionCount")
    private int collectionCount;
    /**
     * 分享数量
     */
    @Field(value = "ShareCount")
    private long shareCount;
    /**
     * 阅读量
     */
    @Field(value = "ReadCount")
    private long readCount;
    /**
     * 文章数量
     */
    @Field(value = "ArticleCount")
    private long articleCount;
    //endregion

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

    public long getShareCount() {
        return shareCount;
    }

    public void setShareCount(long shareCount) {
        this.shareCount = shareCount;
    }

    public long getReadCount() {
        return readCount;
    }

    public void setReadCount(long readCount) {
        this.readCount = readCount;
    }

    public long getArticleCount() {
        return articleCount;
    }

    public void setArticleCount(long articleCount) {
        this.articleCount = articleCount;
    }

    public int getSource() {
        return source;
    }

    public void setSource(int source) {
        this.source = source;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }

    public OperateLog getManualLog() {
        return manualLog;
    }

    public void setManualLog(OperateLog manualLog) {
        this.manualLog = manualLog;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getLabelName() {
        return labelName;
    }

    public void setLabelName(String labelName) {
        this.labelName = labelName;
    }

    public long getLabelId() {
        return labelId;
    }

    public void setLabelId(long labelId) {
        this.labelId = labelId;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
