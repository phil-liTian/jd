package com.jd.mallcoo.open.api.web.model.shop.v1;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;

/**
 * 优惠模型
 * Shop Promotion Model
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class SPModel {

    /**
     * 优惠ID
     */
    private Long promotionID;

    /**
     * 名称
     */
    private String name;

    /**
     * 头图
     */
    private String photo;

    /**
     * 优惠开始时间
     */
    private Date startTime;

    /**
     * 优惠结束时间
     */
    private Date endTime;
}
