package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * WeChatAdPageItem草稿
 * 对应C#: WeChatAdPageItemDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "WeChatAdPageItemDraft")
public class WeChatAdPageItemDraft extends WeChatAdPageItem implements IDraft {
}
