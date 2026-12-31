package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;

/**
 * 室内定位坐标
 */
@Data
public class InnerLoc implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * x轴
     */
    @Field("X")
    private Double x;

    /**
     * y轴
     */
    @Field("Y")
    private Double y;

    public InnerLoc() {
    }

    public InnerLoc(Double x, Double y) {
        this.x = x;
        this.y = y;
    }
}
