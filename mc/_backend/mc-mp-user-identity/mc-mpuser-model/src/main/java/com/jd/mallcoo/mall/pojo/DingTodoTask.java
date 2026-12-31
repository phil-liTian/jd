package com.jd.mallcoo.mall.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "DingTodoTask")
public class DingTodoTask extends EntityBase{


    @Field("DingTodoId")
    private String dingTodoId;

    @Field("IsDone")
    private  Boolean isDone;

    @Field("MallId")
    private Long mallId;

    @Field("UnionId")
    private String unionId;

    public DingTodoTask() {
        super();
        isDone = false;
    }
}