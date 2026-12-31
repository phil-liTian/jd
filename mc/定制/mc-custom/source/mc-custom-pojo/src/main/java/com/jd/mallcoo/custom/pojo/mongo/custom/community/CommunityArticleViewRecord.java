package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2022-09-26
 */
public class CommunityArticleViewRecord extends BaseIDEntity {

    /**
     * 文章ID
     */
    @Field(value = "ArticleId")
    private long articleId;
    /**i
     * 用户ID
     */
    @Field(value = "UserId")
    private  long userId;

    /**
     * 塘ID
     */
    @Field(value = "CircleId")
    private long circleId;
    /**
     * 标签ID
     */
    @Field(value = "TagId")
    private  long tagId;

    public long getArticleId() {
        return articleId;
    }

    public void setArticleId(long articleId) {
        this.articleId = articleId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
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
}
