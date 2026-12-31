package com.jd.mallcoo.task.repository.entity;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;

/** 评估模型调用订单号的分布式序列占位实体。 */
@Document(collection = "model_eval_order_no")
public class EvaluationOrderNoSequence {
    @Id
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
