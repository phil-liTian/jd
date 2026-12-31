package com.jd.mallcoo.mp.integration;

import com.jd.mallcoo.pojo.mongo.eval.EvaluationTask;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTaskSample;

import java.util.List;

/** 外部标注系统适配边界，具体协议由部署方实现。 */
public interface AnnotationGateway {
    /** 创建并派发一次标注工单，返回外部工单 ID。 */
    Long createTask(EvaluationTask task, List<EvaluationTaskSample> samples);
}
