package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * IndexNavigator草稿
 * 对应C#: IndexNavigatorDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "IndexNavigatorDraft")
public class IndexNavigatorDraft extends IndexNavigator implements IDraft {
}
