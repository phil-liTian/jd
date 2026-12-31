package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * ShopGoodsPageItem草稿
 * 对应C#: ShopGoodsPageItemDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "ShopGoodsPageItemDraft")
public class ShopGoodsPageItemDraft extends ShopGoodsPageItem implements IDraft {
}
