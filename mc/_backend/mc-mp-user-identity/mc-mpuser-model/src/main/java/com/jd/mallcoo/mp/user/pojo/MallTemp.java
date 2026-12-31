package com.jd.mallcoo.mp.user.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 临时商场
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/13 10:27
 */
@Data
@Document(collection = "MallTemp")
public class MallTemp {

    /**
     * ID
     */
    @Id
    private String id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;
}
