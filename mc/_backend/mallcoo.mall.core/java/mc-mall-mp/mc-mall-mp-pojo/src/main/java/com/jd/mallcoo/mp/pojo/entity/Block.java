package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;
import java.util.List;

/**
 * 街区
 */
@Data
public class Block implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 街区编号
     */
    @Field("ID")
    private Integer id;

    /**
     * 街区名称
     */
    @Field("Name")
    private String name;

    /**
     * 街区描述
     */
    @Field("Description")
    private String description;

    /**
     * 街区中心点
     */
    @Field("CenterLoc")
    private InnerLoc centerLoc;

    /**
     * 楼层列表
     */
    @Field("FloorList")
    private List<Floor> floorList;
}
