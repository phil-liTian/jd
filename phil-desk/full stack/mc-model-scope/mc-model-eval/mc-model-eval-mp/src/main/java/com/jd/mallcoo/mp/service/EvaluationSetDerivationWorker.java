package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.enums.BaselineDerivationTypeEnum;
import com.jd.mallcoo.common.enums.CommonEnum;
import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategyRegistry;
import com.jd.mallcoo.mp.repository.EvaluationSetItemRepository;
import com.jd.mallcoo.mp.repository.EvaluationSetRepository;
import com.jd.mallcoo.mp.repository.EvaluationTaskRepository;
import com.jd.mallcoo.mp.repository.EvaluationTaskSampleRepository;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSet;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSetItem;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTaskSample;
import com.jd.mallcoo.pojo.mongo.eval.FieldValue;
import jakarta.annotation.Resource;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** 异步、顺序地把评估任务结果固化为不可变的新评测集。 */
@Service
public class EvaluationSetDerivationWorker {
    private static final Logger logger = LoggerFactory.getLogger(EvaluationSetDerivationWorker.class);
    private static final int BATCH_SIZE = 500;

    @Resource
    private EvaluationTaskRepository taskRepository;
    @Resource
    private EvaluationTaskSampleRepository taskSampleRepository;
    @Resource
    private EvaluationSetRepository setRepository;
    @Resource
    private EvaluationSetItemRepository setItemRepository;
    @Resource
    private EvaluationStrategyRegistry strategyRegistry;

    public void execute(Long taskId, Long targetSetId, BaselineDerivationTypeEnum derivationType) {
        var task = taskRepository.getActiveById(taskId);
        if (task == null || task.getReport() == null) {
            throw new IllegalStateException("评估任务尚未生成报告");
        }
        var targetSet = setRepository.getActiveById(targetSetId);
        if (targetSet == null || !taskId.equals(targetSet.getSourceTaskId())) {
            throw new IllegalStateException("迭代评测集不存在");
        }
        var evaluationType = CommonEnum.getEnum(
                task.getTaskConfig().getEvaluationType(), EvaluationTypeEnum.class);
        var strategy = strategyRegistry.get(evaluationType);
        long processedCount = 0L;
        Long lastId = null;
        var samples = taskSampleRepository.getBatch(taskId, lastId, BATCH_SIZE, false, true);
        while (!samples.isEmpty()) {
            var sourceItems = getSourceItems(samples);
            var derivedItems = new ArrayList<EvaluationSetItem>(samples.size());
            for (EvaluationTaskSample sample : samples) {
                var sourceItem = sourceItems.get(sample.getSetItemId());
                if (sourceItem == null) {
                    throw new IllegalStateException("原评测集样本不存在");
                }
                var baseline = resolveBaseline(sourceItem, sample, derivationType);
                strategy.validateGroundTruth(baseline);
                derivedItems.add(buildItem(targetSet, sourceItem.getImageUrl(), baseline));
            }
            setItemRepository.insertBatch(derivedItems);
            processedCount += derivedItems.size();
            lastId = samples.get(samples.size() - 1).getId();
            samples = taskSampleRepository.getBatch(taskId, lastId, BATCH_SIZE, false, true);
        }
        if (targetSet.getSampleCount() == null || processedCount != targetSet.getSampleCount()) {
            throw new IllegalStateException("迭代评测集样本数量不一致");
        }
        setRepository.completeImport(targetSetId, processedCount);
        logger.info("评测集迭代完成 taskId={}, targetSetId={}, sampleCount={}",
                taskId, targetSetId, processedCount);
    }

    private Map<Long, EvaluationSetItem> getSourceItems(List<EvaluationTaskSample> samples) {
        var itemIds = new ArrayList<Long>(samples.size());
        for (EvaluationTaskSample sample : samples) {
            itemIds.add(sample.getSetItemId());
        }
        Map<Long, EvaluationSetItem> result = new HashMap<>();
        for (EvaluationSetItem item : setItemRepository.getByIds(itemIds)) {
            result.put(item.getId(), item);
        }
        return result;
    }

    private List<FieldValue> resolveBaseline(EvaluationSetItem sourceItem,
                                             EvaluationTaskSample sample,
                                             BaselineDerivationTypeEnum derivationType) {
        if (derivationType != BaselineDerivationTypeEnum.CANDIDATE_ONLY
                && sample.getGroundTruthValues() != null) {
            return copyValues(sample.getGroundTruthValues());
        }
        if (derivationType == BaselineDerivationTypeEnum.ORIGINAL_WITH_GROUND_TRUTH) {
            return copyValues(sourceItem.getBaselineValues());
        }
        if (sample.getCandidateValues() == null) {
            throw new IllegalStateException("候选推理结果缺失，无法生成迭代基线");
        }
        return copyValues(sample.getCandidateValues());
    }

    private List<FieldValue> copyValues(List<FieldValue> values) {
        if (values == null) {
            return null;
        }
        var copies = new ArrayList<FieldValue>(values.size());
        for (FieldValue value : values) {
            var copy = new FieldValue();
            copy.setCode(value.getCode());
            copy.setValue(value.getValue());
            copies.add(copy);
        }
        return copies;
    }

    private EvaluationSetItem buildItem(EvaluationSet targetSet, String imageUrl,
                                        List<FieldValue> baseline) {
        var item = new EvaluationSetItem();
        item.setSetId(targetSet.getId());
        item.setImageUrl(imageUrl);
        item.setBaselineValues(baseline);
        item.setCreatorId(targetSet.getCreatorId());
        item.setCreator(targetSet.getCreator());
        item.setUpdatorId(targetSet.getUpdatorId());
        item.setUpdator(targetSet.getUpdator());
        return item;
    }
}
