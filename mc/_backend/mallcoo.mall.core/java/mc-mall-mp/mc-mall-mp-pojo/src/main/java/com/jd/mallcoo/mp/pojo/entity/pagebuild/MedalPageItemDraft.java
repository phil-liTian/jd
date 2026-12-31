package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * MedalPageItem草稿
 * 对应C#: MedalPageItemDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "MedalPageItemDraft")
public class MedalPageItemDraft extends MedalPageItem implements IDraft {
}
