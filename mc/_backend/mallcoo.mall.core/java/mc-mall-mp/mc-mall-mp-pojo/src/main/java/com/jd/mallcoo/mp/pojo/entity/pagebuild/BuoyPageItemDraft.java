package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * BuoyPageItem草稿
 * 对应C#: BuoyPageItemDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "BuoyPageItemDraft")
public class BuoyPageItemDraft extends BuoyPageItem implements IDraft {
}
