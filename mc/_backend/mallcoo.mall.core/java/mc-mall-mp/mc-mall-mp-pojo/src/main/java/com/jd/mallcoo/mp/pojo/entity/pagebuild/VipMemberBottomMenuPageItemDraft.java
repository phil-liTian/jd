package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * VipMemberBottomMenuPageItem草稿
 * 对应C#: VipMemberBottomMenuPageItemDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "VipMemberBottomMenuPageItemDraft")
public class VipMemberBottomMenuPageItemDraft extends VipMemberBottomMenuPageItem implements IDraft {
}
