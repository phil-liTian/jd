package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Row;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * Row草稿
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "RowDraft")
public class RowDraft extends Row implements IDraft {
}
