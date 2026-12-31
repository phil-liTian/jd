package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 集团商场（仅用于项目版）
 */
@Data
@Document(collection = "GroupMall")
public class GroupMall implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 集团名称
     */
    @Field("GroupName")
    private String groupName;

    /**
     * 对应App类型
     */
    @Field("AppTypeList")
    private List<Integer> appTypeList;
}