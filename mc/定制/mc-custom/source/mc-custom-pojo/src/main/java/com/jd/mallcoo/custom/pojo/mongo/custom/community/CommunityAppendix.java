package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-16
 */
@Document(collection = "CommunityAppendix")
public class CommunityAppendix extends BaseIDEntity {
    /**
     * 数据ID
     * 一个唯一的id
     */
    @Field(value = "DataId")
    private String dataId;
    /**
     *检测ID
     */
    @Field(value = "TaskId")
    private String taskId;
    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private long userId;
    /**
     * 0:标题
     * 1:文本
     * 2:图片
     * 3:视频
     */
    @Field(value = "Type")
    private int type;
    /**
     * 内容
     * 文本的时候是内容
     * 图片的时候是图片链接
     * 视频的时候是视频链接
     */
    @Field(value = "Content")
    private String content;
    /**
     * 文章ID
     */
    @Field(value = "ArticleId")
    private long articleId;

    /**
     * 塘ID
     */
    @Field(value = "CircleId")
    private long circleId;
    /**
     * 频道
     */
    @Field(value = "ChannelId")
    private long channelId;
    /**
     * 标签ID
     */
    @Field(value = "TagId")
    private long tagId;

    /**
     * 帖子时间
     */
    @Field(value = "ArticleTime")
    private LocalDateTime articleTime;
    /**
     * 检测结果
     */
    @Field(value = "ScanResult")
    private List<ScanItem> scanResult;
    /**
     *状态
     * 1：正常
     * -1：冻结
     * -2：删除
     * -3：编辑删除
     */
    @Field(value = "Status")
    private int status;

    /**
     * 检测厕详情
     */
    public static class ScanItem {
        /**
         * 检测场景，和调用请求中的场景对应
         */
        @Field(value = "Scene")
        private String scene;
        /**
         * 检测结果的分类，与具体的scene对应。取值范围参考scene 和 label说明
         */
        @Field(value = "Label")
        private String label;
        /**
         * 结果为该分类的概率，取值范围为0.00-100.00。值越高，表示越有可能属于该分类subLabel
         */
        @Field(value = "Score")
        private Float score;
        /**
         * 建议用户执行的操作，取值范围pass：文本正常，无需进行其余操作，或者未识别出目标对象review：检测结果不确定，需要进行人工审核，或识别出目标对象block：图片违规，建议执行进一步操作（如直接删除或做限制处理）
         */
        @Field(value = "Suggestion")
        private String suggestion;
        /**
         * 命中该风险的上下文信息。具体结构描述见hintWordsInfo
         */
        @Field(value = "HintWordsInfos")
        private List<HintWordsInfo> hintWordsInfos;

        public String getScene() {
            return scene;
        }

        public void setScene(String scene) {
            this.scene = scene;
        }

        public String getLabel() {
            return label;
        }

        public void setLabel(String label) {
            this.label = label;
        }

        public Float getScore() {
            return score;
        }

        public void setScore(Float score) {
            this.score = score;
        }

        public String getSuggestion() {
            return suggestion;
        }

        public void setSuggestion(String suggestion) {
            this.suggestion = suggestion;
        }

        public List<HintWordsInfo> getHintWordsInfos() {
            return hintWordsInfos;
        }

        public void setHintWordsInfos(List<HintWordsInfo> hintWordsInfos) {
            this.hintWordsInfos = hintWordsInfos;
        }
    }

    public static class HintWordsInfo {
        /**
         * 检测文本命中的风险内容上下文内容。如果命中了您自定义的风险文本库，则会返回命中的文本内容（关键词或相似文本）
         */
        @Field(value = "Context")
        private String context;
        /**
         * 命中自定义词库时，才有本字段。取值为创建词库时填写的词库名称
         */
        @Field(value = "LibName")
        private String libName;
        /**
         * 命中您自定义文本库时，才会返回该字段，取值为创建风险文本库后系统返回的文本库code
         */
        @Field(value = "LibCode")
        private String libCode;

        public String getContext() {
            return context;
        }

        public void setContext(String context) {
            this.context = context;
        }

        public String getLibName() {
            return libName;
        }

        public void setLibName(String libName) {
            this.libName = libName;
        }

        public String getLibCode() {
            return libCode;
        }

        public void setLibCode(String libCode) {
            this.libCode = libCode;
        }
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getDataId() {
        return dataId;
    }

    public void setDataId(String dataId) {
        this.dataId = dataId;
    }

    public List<ScanItem> getScanResult() {
        return scanResult;
    }

    public void setScanResult(List<ScanItem> scanResult) {
        this.scanResult = scanResult;
    }

    public LocalDateTime getArticleTime() {
        return articleTime;
    }

    public void setArticleTime(LocalDateTime articleTime) {
        this.articleTime = articleTime;
    }

    public long getChannelId() {
        return channelId;
    }

    public void setChannelId(long channelId) {
        this.channelId = channelId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public long getArticleId() {
        return articleId;
    }

    public void setArticleId(long articleId) {
        this.articleId = articleId;
    }

    public long getCircleId() {
        return circleId;
    }

    public void setCircleId(long circleId) {
        this.circleId = circleId;
    }

    public long getTagId() {
        return tagId;
    }

    public void setTagId(long tagId) {
        this.tagId = tagId;
    }

    public String getTaskId() {
        return taskId;
    }

    public void setTaskId(String taskId) {
        this.taskId = taskId;
    }
}
