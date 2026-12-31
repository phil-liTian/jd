package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * AlipayMemberPageItem草稿
 * 对应C#: AlipayMemberPageItemDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "AlipayMemberPageItemDraft")
public class AlipayMemberPageItemDraft extends AlipayMemberPageItem implements IDraft {
}
