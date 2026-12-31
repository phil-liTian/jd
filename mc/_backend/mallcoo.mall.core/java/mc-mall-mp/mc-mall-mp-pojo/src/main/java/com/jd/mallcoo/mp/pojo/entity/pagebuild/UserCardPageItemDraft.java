package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * UserCardPageItem草稿
 * 对应C#: UserCardPageItemDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "UserCardPageItemDraft")
public class UserCardPageItemDraft extends UserCardPageItem implements IDraft {
}
