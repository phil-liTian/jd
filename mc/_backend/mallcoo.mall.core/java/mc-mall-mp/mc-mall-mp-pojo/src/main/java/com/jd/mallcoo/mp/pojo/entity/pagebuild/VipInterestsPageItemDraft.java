package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * VipInterestsPageItem草稿
 * 对应C#: VipInterestsPageItemDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "VipInterestsPageItemDraft")
public class VipInterestsPageItemDraft extends VipInterestsPageItem implements IDraft {
}
