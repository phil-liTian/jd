package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.enums.AnnotationSampleStatusEnum;
import com.jd.mallcoo.common.enums.InferenceStatusEnum;
import com.jd.mallcoo.mp.repository.EvaluationSetItemRepository;
import com.jd.mallcoo.mp.repository.EvaluationTaskSampleRepository;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTaskSample;
import com.jd.mallcoo.mp.utils.AuthRepUtil;
import jakarta.annotation.Resource;
import org.springframework.stereotype.Service;

import java.util.ArrayList;

/** 在 mp 侧按评测集样本初始化待推理队列。 */
@Service
public class InferenceQueueInitializer {
    private static final int BATCH_SIZE = 500;

    @Resource
    private EvaluationSetItemRepository setItemRepository;
    @Resource
    private EvaluationTaskSampleRepository taskSampleRepository;

    /** 幂等补齐尚未对 Hangfire 可见的任务样本，并返回当前队列总数。 */
    public long initialize(Long taskId, Long setId) {
        Long lastId = null;
        var setItems = setItemRepository.getBatch(setId, lastId, BATCH_SIZE);
        while (!setItems.isEmpty()) {
            var itemIds = new ArrayList<Long>(setItems.size());
            for (var item : setItems) {
                itemIds.add(item.getId());
            }
            var existingIds = taskSampleRepository.getExistingSetItemIds(taskId, itemIds);
            var samples = new ArrayList<EvaluationTaskSample>(setItems.size() - existingIds.size());
            for (var item : setItems) {
                if (existingIds.contains(item.getId())) {
                    continue;
                }
                var sample = AuthRepUtil.initializeCreate(EvaluationTaskSample::new);
                sample.setTaskId(taskId);
                sample.setSetItemId(item.getId());
                sample.setImageUrl(item.getImageUrl());
                sample.setInferenceStatus(InferenceStatusEnum.INITIALIZING.getCode());
                sample.setInferenceRetryCount(0);
                sample.setAnnotationStatus(AnnotationSampleStatusEnum.NOT_REQUIRED.getCode());
                samples.add(sample);
            }
            if (!samples.isEmpty()) {
                taskSampleRepository.insertBatch(samples);
            }
            lastId = setItems.get(setItems.size() - 1).getId();
            setItems = setItemRepository.getBatch(setId, lastId, BATCH_SIZE);
        }
        return taskSampleRepository.countByTask(taskId);
    }

    /** 队列完整后统一开放给 Hangfire 领取。 */
    public long activate(Long taskId) {
        return taskSampleRepository.activateInitialized(taskId);
    }
}
