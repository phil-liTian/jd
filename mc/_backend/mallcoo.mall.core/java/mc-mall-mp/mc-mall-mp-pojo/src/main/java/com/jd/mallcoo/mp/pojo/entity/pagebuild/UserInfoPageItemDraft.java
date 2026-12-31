package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * UserInfoPageItem草稿
 * 对应C#: UserInfoPageItemDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "UserInfoPageItemDraft")
public class UserInfoPageItemDraft extends UserInfoPageItem implements IDraft {
}
