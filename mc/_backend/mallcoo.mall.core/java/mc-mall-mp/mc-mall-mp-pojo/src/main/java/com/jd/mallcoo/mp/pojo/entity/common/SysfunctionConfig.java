package com.jd.mallcoo.mp.pojo.entity.common;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.ArrayList;
import java.util.List;

/**
 * mp后台页面管理配置
 */
@Data
@Document(collection = "SysfunctionConfig")
public class SysfunctionConfig {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * function 名称
     */
    @Field("Name")
    private String name;

    /**
     * function Code
     */
    @Field("Code")
    private String code;

    /**
     * 子集
     */
    @Field("Nodes")
    private List<SysFunctionNode> nodes = new ArrayList<>();

    /**
     * 排序
     */
    @Field("Sort")
    private Long sort;

    public SysfunctionConfig() {
        this.nodes = new ArrayList<>();
    }
}

