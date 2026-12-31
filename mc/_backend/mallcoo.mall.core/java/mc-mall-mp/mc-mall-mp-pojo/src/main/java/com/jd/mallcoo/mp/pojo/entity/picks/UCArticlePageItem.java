package com.jd.mallcoo.mp.pojo.entity.picks;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.BasePageItem;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 富文本组件
 */
@Data
public class UCArticlePageItem extends UCBasePageItem {

    /**
     * 富文本内容
     */
    @Field("Content")
    private String content;
}