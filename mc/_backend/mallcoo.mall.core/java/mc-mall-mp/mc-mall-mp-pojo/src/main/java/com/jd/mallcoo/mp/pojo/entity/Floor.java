package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;

/**
 * 楼层实体类
 */
@Data
public class Floor implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 楼层编号
     */
    @Field("ID")
    private Integer id;

    /**
     * 楼层
     */
    @Field("Name")
    private String name;

    /**
     * 楼层业态，多个以/分隔
     */
    @Field("Tag")
    private String tag;

    /**
     * 是否有停车场
     */
    @Field("IsHavePark")
    private Boolean isHavePark = false;

    /**
     * 是否有商户
     */
    @Field("IsHaveShop")
    private Boolean isHaveShop = true;

    /**
     * 是否是入口楼层
     */
    @Field("IsEntrance")
    private Boolean isEntrance = false;

    public Floor() {
        this.isHavePark = false;
        this.isHaveShop = true;
        this.isEntrance = false;
    }
}
