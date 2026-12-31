package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 文章页面组件
 * 对应C#: ArticlePageItem
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "ArticlePageItem")
public class ArticlePageItem extends BasePageItem {

    public ArticlePageItem() {
        setPageAsse(PageAsse.Article.getCode());
    }

    /**
     * 文章内容
     */
    @Field("Content")
    @JsonProperty("Content")
    private String content;

    /**
     * 发布状态：0未发布，1已发布
     */
    @Field("PublishState")
    @JsonProperty("PublishState")
    private Integer publishState;
}
