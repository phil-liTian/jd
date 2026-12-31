package com.jd.mallcoo.mp.pojo.entity.picks;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 已更改到新版页面管理的商场
 */
@Data
@Document(collection = "PageNewEditionMall")
public class PageNewEditionMall implements IAutoIncr<Long> {

    /**
     * ID主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 所属商场ID
     */
    @Field("MallID")
    private Long mallID;
}