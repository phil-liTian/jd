package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * GeneralSeckillPageItem草稿
 * 对应C#: GeneralSeckillPageItemDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "GeneralSeckillPageItemDraft")
public class GeneralSeckillPageItemDraft extends GeneralSeckillPageItem implements IDraft {
}
