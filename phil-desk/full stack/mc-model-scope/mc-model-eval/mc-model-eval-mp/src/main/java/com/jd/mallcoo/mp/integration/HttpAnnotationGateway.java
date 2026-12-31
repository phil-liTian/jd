package com.jd.mallcoo.mp.integration;

import com.jd.mallcoo.common.enums.CommonEnum;
import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.common.utils.ResultVOUtil;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategyRegistry;
import com.jd.mallcoo.mp.client.LabelAnnotationApi;
import com.jd.mallcoo.mp.client.dto.LabelFieldValueRequest;
import com.jd.mallcoo.mp.client.dto.LabelItemCreateRequest;
import com.jd.mallcoo.mp.client.dto.LabelStrategyConfigRequest;
import com.jd.mallcoo.mp.client.dto.LabelTaskCreateRequest;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTask;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTaskSample;
import com.jd.mallcoo.pojo.mongo.eval.FieldValue;
import jakarta.annotation.Resource;
import org.springframework.stereotype.Component;
import org.springframework.web.context.request.RequestContextHolder;
import org.springframework.web.context.request.ServletRequestAttributes;
import org.springframework.web.util.WebUtils;

import java.util.ArrayList;
import java.util.List;

/** 评估系统到标注系统同步创建接口的 HTTP 适配器。 */
@Component
public class HttpAnnotationGateway implements AnnotationGateway {
    private static final String SESSION_COOKIE_NAME = "mp_session";

    @Resource
    private LabelAnnotationApi labelAnnotationApi;
    @Resource
    private EvaluationStrategyRegistry strategyRegistry;

    @Override
    public Long createTask(EvaluationTask task, List<EvaluationTaskSample> samples) {
        var type = CommonEnum.getEnum(task.getTaskConfig().getEvaluationType(), EvaluationTypeEnum.class);
        var strategy = strategyRegistry.get(type);
        var request = new LabelTaskCreateRequest();
        request.setRequestId(String.join(":", "model-eval", String.valueOf(task.getId())));
        request.setSourceSystem("model-eval");
        request.setSourceTaskId(task.getId());
        request.setName("评估任务 " + task.getId() + " 人工标注");
        request.setDescription("模型评估人工真值标注");
        request.setStrategyCode(strategy.annotationStrategyCode());
        var fieldCodes = task.getFieldCodeList() == null || task.getFieldCodeList().isEmpty()
                ? strategy.annotationFieldCodes() : task.getFieldCodeList();
        request.setStrategyConfig(buildStrategyConfig(fieldCodes));
        request.setCallbackRequired(true);
        request.setItems(buildItems(samples));
        var taskId = ResultVOUtil.getData(labelAnnotationApi.create(
                currentSessionCookie(), request));
        if (taskId == null) {
            throw new IllegalStateException("标注系统未返回任务 ID");
        }
        return taskId;
    }

    private String currentSessionCookie() {
        var attributes = (ServletRequestAttributes) RequestContextHolder.currentRequestAttributes();
        var cookie = WebUtils.getCookie(attributes.getRequest(), SESSION_COOKIE_NAME);
        if (cookie == null) {
            throw new IllegalStateException("当前请求缺少 mp_session Cookie");
        }
        return SESSION_COOKIE_NAME + "=" + cookie.getValue();
    }

    private LabelStrategyConfigRequest buildStrategyConfig(List<Integer> fieldCodes) {
        var config = new LabelStrategyConfigRequest();
        config.setFieldCodes(fieldCodes);
        return config;
    }

    private List<LabelItemCreateRequest> buildItems(List<EvaluationTaskSample> samples) {
        var result = new ArrayList<LabelItemCreateRequest>(samples.size());
        for (EvaluationTaskSample sample : samples) {
            var item = new LabelItemCreateRequest();
            item.setSourceItemId(sample.getSetItemId());
            item.setImageUrl(sample.getImageUrl());
            item.setSourceValues(toFieldValues(sample.getCandidateValues()));
            result.add(item);
        }
        return result;
    }

    private List<LabelFieldValueRequest> toFieldValues(List<FieldValue> values) {
        if (values == null) {
            return null;
        }
        var result = new ArrayList<LabelFieldValueRequest>(values.size());
        for (FieldValue value : values) {
            var request = new LabelFieldValueRequest();
            request.setCode(value.getCode());
            request.setValue(value.getValue());
            result.add(request);
        }
        return result;
    }
}
