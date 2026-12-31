package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * MerchantPageItem草稿
 * 对应C#: MerchantPageItemDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "MerchantPageItemDraft")
public class MerchantPageItemDraft extends MerchantPageItem implements IDraft {
}
