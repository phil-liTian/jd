package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * ArticlePageItem草稿
 * 对应C#: ArticlePageItemDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "ArticlePageItemDraft")
public class ArticlePageItemDraft extends ArticlePageItem implements IDraft {
}
