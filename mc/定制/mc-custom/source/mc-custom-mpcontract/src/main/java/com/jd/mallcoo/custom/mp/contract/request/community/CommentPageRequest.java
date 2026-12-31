package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class CommentPageRequest extends BasePageRequest {
    /**
     * 帖子ID
     */
    @JsonProperty(value = "ArticleNo")
    private String articleNo;
    /**
     * 帖子ID
     */
    @JsonProperty(value = "ArticleId")
    private Integer articleId;
    /**
     * 状态
     * 0：删除
     * 1:正常
     * 2:置顶
     */
    @JsonProperty(value = "Status")
    private Integer status;
    /**
     * 起始操作时间
     */
    @ApiModelProperty(value = "起始操作时间",name ="CreateTimeStart" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty("CreateTimeStart")
    private LocalDateTime createTimeStart;

    /**
     * 截止操作时间
     */
    @ApiModelProperty(value = "截止操作时间",name ="CreateTimeEnd" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty("CreateTimeEnd")
    private LocalDateTime createTimeEnd;

    public String getArticleNo() {
        return articleNo;
    }

    public void setArticleNo(String articleNo) {
        this.articleNo = articleNo;
    }

    public Integer getArticleId() {
        return articleId;
    }

    public void setArticleId(Integer articleId) {
        this.articleId = articleId;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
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
}
