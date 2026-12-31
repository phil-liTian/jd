package com.jd.mallcoo.mall.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/29 10:43
 */
@Data
@Document(collection = "ProjectGroup")
public class ProjectGroup {
    /**
     * 主键
     */
    @Id
    @AutoIncKey(db = DBConsts.SP_MALL, sequenceTable = "_Sequence")
    private long id;

    /**
     * 名称
     */
    @Field("Name")
    private String name;
}
