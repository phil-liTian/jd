package com.jd.mallcoo.custom.pojo.mongo.base;

import com.jd.mallcoo.auto.annotation.AutoRepository;
import com.jd.mallcoo.auto.entity.LongEntity;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;
@Document(value = "CustomRequests")
@AutoRepository
public class CustomRequests extends LongEntity {
    @Id
    @AutoIncKey(db = DBConsts.SP_CUSTOMV2, sequenceTable = "_Sequence")
    private Long id;
    @Field("Path")
    private String path;
    @Field("Count")
    private Long count;
    @Field("Day")
    private String day;

    public String getPath() {
        return path;
    }

    public void setPath(String path) {
        this.path = path;
    }

    public Long getCount() {
        return count;
    }

    public void setCount(Long count) {
        this.count = count;
    }

    public String getDay() {
        return day;
    }

    public void setDay(String day) {
        this.day = day;
    }

    @Override
    public Long getId() {
        return id;
    }

    @Override
    public void setId(Long id) {
        this.id = id;
    }
}
