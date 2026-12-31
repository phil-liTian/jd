package com.jd.mallcoo.mall.pojo;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/23 14:16
 */
@Data
@Document(collection = "Organization")
public class Organization extends EntityBase {

    /**
     * 所属集团
     */
    @Field("GroupID")
    private Long groupId;

    /**
     * 组织编号
     */
    @Field("Code")
    private Long code;

    /**
     * 组织名称
     */
    @Field("Name")
    private String name;

    /**
     * 组织类别：1.集团，2.项目组,3.项目
     */
    @Field("Type")
    private Integer type;

    /**
     * 父级ID
     */
    @Field("ParentID")
    private Long parentId;

    /**
     * 排序值
     */
    @Field("SortNum")
    private Integer sortNum;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 删除状态 1删除，0正常
     */
    @Field("IsDel")
    private int isDel;
}
