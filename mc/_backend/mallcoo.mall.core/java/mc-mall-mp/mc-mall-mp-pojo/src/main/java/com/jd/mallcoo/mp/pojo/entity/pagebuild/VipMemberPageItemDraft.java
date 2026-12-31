package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * VipMemberPageItem草稿
 * 对应C#: VipMemberPageItemDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "VipMemberPageItemDraft")
public class VipMemberPageItemDraft extends VipMemberPageItem implements IDraft {
}
