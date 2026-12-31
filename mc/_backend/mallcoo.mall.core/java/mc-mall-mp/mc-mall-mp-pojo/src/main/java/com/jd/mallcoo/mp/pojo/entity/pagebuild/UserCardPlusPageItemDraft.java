package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * UserCardPlusPageItem草稿
 * 对应C#: UserCardPlusPageItemDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "UserCardPlusPageItemDraft")
public class UserCardPlusPageItemDraft extends UserCardPlusPageItem implements IDraft {
}
