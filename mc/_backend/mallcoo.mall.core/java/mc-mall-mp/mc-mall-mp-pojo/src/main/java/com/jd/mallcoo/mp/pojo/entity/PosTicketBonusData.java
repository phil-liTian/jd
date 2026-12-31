package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 拍照积分资料信息
 */
@Data
public class PosTicketBonusData {

    /**
     * 字段名称
     */
    @Field("Name")
    private String name;

    /**
     * 前端显示名称
     */
    @Field("ShowName")
    private String showName;

    /**
     * 是否必填
     */
    @Field("IsRequired")
    private Boolean isRequired;

    /**
     * 是否显示
     */
    @Field("IsShow")
    private Boolean isShow;
}
