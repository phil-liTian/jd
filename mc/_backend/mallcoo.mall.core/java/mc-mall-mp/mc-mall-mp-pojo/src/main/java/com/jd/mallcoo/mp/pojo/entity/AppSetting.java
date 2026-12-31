package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IEntity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * APP配置表（项目版）
 * 对应 .NET: Mc.Mall.GeneralEntity.AppSetting
 */
@Data
@Document(collection = "AppSetting")
public class AppSetting implements IEntity<String> {

    /**
     * 产品版本（1：标准版；2项目版）
     */
    @Field("Product_Ver")
    private Integer productVer;

    /**
     * _id
     */
    @Id
    private String id;

    /**
     * 唯一标示ID 与ProjectType值相等
     */
    @Field("ProjectType")
    private Integer projectType;

    /**
     * 集团商场名称
     */
    @Field("Name")
    private String name;

    /**
     * 关联商场/商家ID列表
     */
    @Field("IDList")
    private List<Long> idList;

    /**
     * 默认构造函数
     */
    public AppSetting() {
        this.idList = new java.util.ArrayList<>();
        this.productVer = 2; // 项目版
    }
}
