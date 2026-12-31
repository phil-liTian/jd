package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * EmptyPageItem草稿
 * 对应C#: EmptyPageItemDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "EmptyPageItemDraft")
public class EmptyPageItemDraft extends EmptyPageItem implements IDraft {
}
