package com.jd.mallcoo.custom.pojo.mongo.custom.jibao;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "JBUserWeChatStep")
public class JBUserWeChatStep extends JBTaskCompletion {
    /**
     * 步数
     */
    @Field("Steps")
    private Long steps;
    public Long getSteps() {
        return steps;
    }

    public void setSteps(Long steps) {
        this.steps = steps;
    }
}
