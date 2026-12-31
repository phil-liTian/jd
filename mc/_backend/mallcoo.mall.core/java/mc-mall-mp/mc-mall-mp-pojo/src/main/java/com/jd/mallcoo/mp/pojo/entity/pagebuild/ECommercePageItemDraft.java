package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * ECommercePageItem草稿
 * 对应C#: ECommercePageItemDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "ECommercePageItemDraft")
public class ECommercePageItemDraft extends ECommercePageItem implements IDraft {
}
