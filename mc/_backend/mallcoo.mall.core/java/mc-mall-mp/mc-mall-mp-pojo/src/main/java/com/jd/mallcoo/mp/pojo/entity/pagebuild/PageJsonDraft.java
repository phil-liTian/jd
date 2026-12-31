package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * 草稿对应的PageJson数据
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "PageJsonDraft")
public class PageJsonDraft extends PageJson implements IDraft {
}
