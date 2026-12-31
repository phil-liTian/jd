package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * FlowPageItem草稿
 * 对应C#: FlowPageItemDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "FlowPageItemDraft")
public class FlowPageItemDraft extends FlowPageItem implements IDraft {

    /**
     * 精选商品分类
     */
    private String shoppingChoiseClassify;
}
