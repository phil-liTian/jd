package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-09-23
 */
public class ArticlePageRequest extends BasePageRequest {
    /**
     * 帖子ID
     */
    @JsonProperty(value = "ArticleNo")
    private String articleNo;

    /**
     * 帖标题
     */
    @JsonProperty(value = "Title")
    private String title;
    /**
     * 塘名称
     */
    @JsonProperty(value = "CircleName")
    private String circleName;

    /**
     * 标签ID
     */
    @ApiModelProperty(value = "TagId", name = "标签ID")
    @JsonProperty("TagId")
    private Long tagId;
    /**
     * 编辑起始时间
     */
    @ApiModelProperty(value = "起始操作时间", name = "UpdateArticleTimeStart")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty("UpdateArticleTimeStart")
    private LocalDateTime updateArticleTimeStart;
    /**
     * 编辑结束时间
     */
    @ApiModelProperty(value = "起始操作时间", name = "UpdateArticleTimeEnd")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty("UpdateArticleTimeEnd")
    private LocalDateTime updateArticleTimeEnd;

    /**
     * 起始操作时间
     */
    @ApiModelProperty(value = "起始操作时间", name = "CreateTimeStart")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty("CreateTimeStart")
    private LocalDateTime createTimeStart;

    /**
     * 截止操作时间
     */
    @ApiModelProperty(value = "截止操作时间", name = "CreateTimeEnd")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty("CreateTimeEnd")
    private LocalDateTime createTimeEnd;

    /**
     * 起始操作时间
     */
    @ApiModelProperty(value = "起始操作时间", name = "UpdateTimeStart")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty("UpdateTimeStart")
    private LocalDateTime updateTimeStart;

    /**
     * 截止操作时间
     */
    @ApiModelProperty(value = "截止操作时间", name = "UpdateTimeEnd")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty("UpdateTimeEnd")
    private LocalDateTime updateTimeEnd;

    /**
     * 状态
     * 1.正常：
     * 1.人工审核状态为”审核通过“
     * 2.自动审核状态为“正常”或“风险”，人工审核状态为“未审核”
     * 2.置顶：
     * 塘主对状态为“正常”的帖成功执行“置顶”操作
     * -1.冻结:
     * 人工审核状态为“待审核”
     * -2.删除:
     * 1.被执行”删除“操作（操作“删除”帖或“删除”塘）
     * 2.人工审核状态为“不通过”
     */
    @JsonProperty(value = "Status")
    private Integer status;
    /**
     * 自动审核
     * 1.正常
     * 文本、图片自动审核结果均为正常
     * 2.风险
     * 文本或图片自动审核结果含风险
     * 3.人工
     * 帖内容含视频，各类型自动审核结果明细见帖详情
     */
    @JsonProperty(value = "AutoReviewStatus")
    private Integer autoReviewStatus;
    /**
     * 0:未审核
     * 自动审核状态为“正常”或“风险，且未经人工审核操作
     * 1:待审核
     * 自动审核状态为”人工“，且未经人工审核操作
     * 2.审核通过
     * 人工审核操作通过
     * 3.审核驳回
     * 人工审核操作驳回
     */
    @JsonProperty(value = "ManualReviewStatus")
    private Integer manualReviewStatus;

    public LocalDateTime getUpdateArticleTimeEnd() {
        return updateArticleTimeEnd;
    }

    public void setUpdateArticleTimeEnd(LocalDateTime updateArticleTimeEnd) {
        this.updateArticleTimeEnd = updateArticleTimeEnd;
    }

    public LocalDateTime getUpdateArticleTimeStart() {
        return updateArticleTimeStart;
    }

    public void setUpdateArticleTimeStart(LocalDateTime updateArticleTimeStart) {
        this.updateArticleTimeStart = updateArticleTimeStart;
    }

    public String getArticleNo() {
        return articleNo;
    }

    public void setArticleNo(String articleNo) {
        this.articleNo = articleNo;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getCircleName() {
        return circleName;
    }

    public void setCircleName(String circleName) {
        this.circleName = circleName;
    }

    public Long getTagId() {
        return tagId;
    }

    public void setTagId(Long tagId) {
        this.tagId = tagId;
    }

    public LocalDateTime getCreateTimeStart() {
        return createTimeStart;
    }

    public void setCreateTimeStart(LocalDateTime createTimeStart) {
        this.createTimeStart = createTimeStart;
    }

    public LocalDateTime getCreateTimeEnd() {
        return createTimeEnd;
    }

    public void setCreateTimeEnd(LocalDateTime createTimeEnd) {
        this.createTimeEnd = createTimeEnd;
    }

    public LocalDateTime getUpdateTimeStart() {
        return updateTimeStart;
    }

    public void setUpdateTimeStart(LocalDateTime updateTimeStart) {
        this.updateTimeStart = updateTimeStart;
    }

    public LocalDateTime getUpdateTimeEnd() {
        return updateTimeEnd;
    }

    public void setUpdateTimeEnd(LocalDateTime updateTimeEnd) {
        this.updateTimeEnd = updateTimeEnd;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getAutoReviewStatus() {
        return autoReviewStatus;
    }

    public void setAutoReviewStatus(Integer autoReviewStatus) {
        this.autoReviewStatus = autoReviewStatus;
    }

    public Integer getManualReviewStatus() {
        return manualReviewStatus;
    }

    public void setManualReviewStatus(Integer manualReviewStatus) {
        this.manualReviewStatus = manualReviewStatus;
    }
}
