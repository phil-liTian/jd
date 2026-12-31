package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * SeckillPageItem草稿
 * 对应C#: SeckillPageItemDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "SeckillPageItemDraft")
public class SeckillPageItemDraft extends SeckillPageItem implements IDraft {
}
