package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.BasePageItem;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * RowHtml组件
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "RowHtml")
public class RowHtml extends BasePageItem {

    /**
     * 页面ID
     */
    @Field("PageID")
    @JsonProperty("PageID")
    private Long pageId;

    /**
     * 行ID
     */
    @Field("rowID")
    @JsonProperty("rowID")
    private Long rowId;

    /**
     * HTML代码
     */
    @Field("HtmlCode")
    @JsonProperty("HtmlCode")
    private String htmlCode;
}
