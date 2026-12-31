package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * TuanSeckillPageItem草稿
 * 对应C#: TuanSeckillPageItemDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "TuanSeckillPageItemDraft")
public class TuanSeckillPageItemDraft extends TuanSeckillPageItem implements IDraft {
}
