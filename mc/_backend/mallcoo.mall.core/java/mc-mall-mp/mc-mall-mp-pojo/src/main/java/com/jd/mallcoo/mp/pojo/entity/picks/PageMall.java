package com.jd.mallcoo.mp.pojo.entity.picks;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 页面管理 需要appid配置得商场记录
 */
@Data
@Document(collection = "PageMall")
public class PageMall implements IAutoIncr<Long> {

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