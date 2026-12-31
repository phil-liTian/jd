package com.jd.mallcoo.mp.pojo.entity.bi;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 商场信息
 *
 * @author mallcoo
 */
@Data
@EqualsAndHashCode(callSuper = false)
public class BiMall {

    /**
     * ID
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * Name
     */
    @Field("Name")
    private String name;
}
