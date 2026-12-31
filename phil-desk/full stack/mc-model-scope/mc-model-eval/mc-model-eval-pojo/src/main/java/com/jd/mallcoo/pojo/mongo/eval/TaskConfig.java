package com.jd.mallcoo.pojo.mongo.eval;

import org.springframework.data.mongodb.core.mapping.Field;

import java.util.Map;

/** 创建任务后冻结的配置。 */
public class TaskConfig {
    /** 评估类型编码。 */
    @Field("evaluation_type")
    private Integer evaluationType;
    /** 候选模型 ID。 */
    @Field("candidate_model_id")
    private Long candidateModelId;

    public Integer getEvaluationType() { return evaluationType; }
    public void setEvaluationType(Integer evaluationType) { this.evaluationType = evaluationType; }
    public Long getCandidateModelId() { return candidateModelId; }
    public void setCandidateModelId(Long candidateModelId) { this.candidateModelId = candidateModelId; }
}
