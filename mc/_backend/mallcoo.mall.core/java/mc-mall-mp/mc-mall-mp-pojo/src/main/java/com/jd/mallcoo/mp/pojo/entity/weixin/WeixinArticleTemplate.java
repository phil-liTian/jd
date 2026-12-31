package com.jd.mallcoo.mp.pojo.entity.weixin;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.BaseCommonEntity;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 微信素材模板
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "WeixinArticleTemplate")
public class WeixinArticleTemplate extends BaseCommonEntity {

    /**
     * 多图文列表
     */
    @Field("ArticleList")
    @JsonProperty("ArticleList")
    private List<WeixinArticle> articleList;

    /**
     * 是否手动新增（posbox业务在项目版中使用）
     */
    @Field("IsMT")
    @JsonProperty("IsMT")
    private Boolean isMT;

    /**
     * 本图文对应的微信图文mediaID，上传图文到微信时返回mediaID，可有于群发图文消息
     * 对于新版接口，此字段是发布成功后的article_id （2022/4/15）
     */
    @Field("WxMediaID")
    @JsonProperty("WxMediaID")
    private String wxMediaID;

    /**
     * 微信新增草稿接口返回的media_id（发布后就没有用了）
     */
    @Field("DraftMediaID")
    @JsonProperty("DraftMediaID")
    private String draftMediaID;

    /**
     * 微信图文素材发布任务的id（微信发布接口返回参数publish_id）
     */
    @Field("PublishID")
    @JsonProperty("PublishID")
    private String publishID;

    /**
     * 微信图文素材发布状态，0:成功, 1:发布中，2:原创失败, 3: 常规失败,
     * 4:平台审核不通过, 5:成功后用户删除所有文章, 6: 成功后系统封禁所有文章。
     * -1 提交失败，这是自定义的初始状态，保存后如果还是-1，则视为发布失败的一种情况。
     */
    @Field("PublishStatus")
    @JsonProperty("PublishStatus")
    private Integer publishStatus;

    /**
     * 设置发布结果时间，一般为收到微信发布结果推送事件后进行处理
     */
    @Field("PublishResultTime")
    @JsonProperty("PublishResultTime")
    private LocalDateTime publishResultTime;

    public WeixinArticleTemplate() {
        this.articleList = new ArrayList<>();
        this.publishStatus = -1;
        setCreateTime(LocalDateTime.now());
        setUpdateTime(LocalDateTime.now());
    }
}
