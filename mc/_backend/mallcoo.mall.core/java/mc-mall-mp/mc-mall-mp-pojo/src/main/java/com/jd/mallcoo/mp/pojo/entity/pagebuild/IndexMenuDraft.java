package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * IndexMenu草稿
 * 对应C#: IndexMenuDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "IndexMenuDraft")
public class IndexMenuDraft extends IndexMenu implements IDraft {
}
