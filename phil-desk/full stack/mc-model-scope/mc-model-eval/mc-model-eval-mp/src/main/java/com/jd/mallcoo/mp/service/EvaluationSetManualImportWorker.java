package com.jd.mallcoo.mp.service;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.CommonEnum;
import com.jd.mallcoo.common.enums.FieldTypeEnum;
import com.jd.mallcoo.mp.contract.request.EvaluationSetItemImportRequest;
import com.jd.mallcoo.mp.contract.request.FieldValueRequest;
import com.jd.mallcoo.mp.contract.request.ManualEvaluationSetCreateRequest;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategyRegistry;
import com.jd.mallcoo.mp.exception.EvaluationSetImportException;
import com.jd.mallcoo.mp.objmapping.EvaluationSetMapping;
import com.jd.mallcoo.mp.repository.EvaluationSetItemRepository;
import com.jd.mallcoo.mp.repository.EvaluationSetRepository;
import com.jd.mallcoo.mp.repository.doris.DorisOrderRepository;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSetItem;
import com.jd.mallcoo.pojo.mongo.eval.FieldValue;
import com.jd.mallcoo.pojo.mysql.photobonus.biz.DorisOrderSample;
import com.jd.mallcoo.pojo.mysql.photobonus.biz.ReceiptInfo;
import com.jd.mallcoo.pojo.mysql.photobonus.biz.ShopInfo;
import jakarta.annotation.Resource;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

/** 从 Doris 最终人工识别结果导入评测集。 */
@Service
public class EvaluationSetManualImportWorker {
    private static final Logger logger = LoggerFactory.getLogger(EvaluationSetManualImportWorker.class);
    private static final int BATCH_SIZE = 1000;
    private static final int MAX_SAMPLE_COUNT = 200000;

    @Resource
    private DorisOrderRepository dorisOrderRepository;
    @Resource
    private EvaluationSetRepository setRepository;
    @Resource
    private EvaluationSetItemRepository itemRepository;
    @Resource
    private EvaluationStrategyRegistry strategyRegistry;

    /** 按订单 ID 倒序读取，直到达到抽样数量或候选订单耗尽。 */
    public void execute(Long setId, ManualEvaluationSetCreateRequest sourceRequest) {
        try {
            validateTargetCount(sourceRequest.getSampleCount());
            long importedCount = 0L;
            Long lastId = null;
            var orderBatch = fetchOrderBatch(sourceRequest, lastId);
            while (!orderBatch.isEmpty() && importedCount < sourceRequest.getSampleCount()) {
                var importItems = convertItems(orderBatch, sourceRequest.getFieldCodeList());
                var remaining = sourceRequest.getSampleCount() - (int) importedCount;
                if (importItems.size() > remaining) {
                    importItems = new ArrayList<>(importItems.subList(0, remaining));
                }
                if (!importItems.isEmpty()) {
                    processBatch(setId, importItems, sourceRequest);
                    importedCount += importItems.size();
                }
                lastId = orderBatch.get(orderBatch.size() - 1).getOrderId();
                orderBatch = importedCount < sourceRequest.getSampleCount()
                        ? fetchOrderBatch(sourceRequest, lastId)
                        : List.of();
            }
            if (importedCount == 0L) {
                throw new IllegalStateException("未找到符合条件且包含所选人工识别字段的订单样本");
            }
            setRepository.completeImport(setId, importedCount);
        } catch (RuntimeException exception) {
            cleanupInsertedItems(setId, exception);
            throw exception;
        }
    }

    private void validateTargetCount(Integer targetCount) {
        if (targetCount == null || targetCount <= 0 || targetCount > MAX_SAMPLE_COUNT) {
            throw new IllegalArgumentException("线上人工识别抽样数量必须在1到200000之间");
        }
    }

    private List<DorisOrderSample> fetchOrderBatch(
            ManualEvaluationSetCreateRequest request, Long lastId) {
        return dorisOrderRepository.getManualSampleBatch(request, lastId, BATCH_SIZE);
    }

    private List<EvaluationSetItemImportRequest> convertItems(
            List<DorisOrderSample> samples, List<Integer> selectedCodes) {
        var result = new ArrayList<EvaluationSetItemImportRequest>(samples.size());
        for (DorisOrderSample sample : samples) {
            if (StrUtil.isBlank(sample.getImageUrl()) || sample.getReceiptInfo() == null) {
                continue;
            }
            var values = buildFieldValues(sample.getReceiptInfo(), selectedCodes);
            if (values.isEmpty()) {
                continue;
            }
            var item = new EvaluationSetItemImportRequest();
            item.setImageUrl(sample.getImageUrl());
            item.setBaselineValues(values);
            result.add(item);
        }
        return result;
    }

    private List<FieldValueRequest> buildFieldValues(
            ReceiptInfo receiptInfo, List<Integer> selectedCodes) {
        var result = new ArrayList<FieldValueRequest>();
        for (Integer code : selectedCodes) {
            var fieldType = CommonEnum.getEnum(code, FieldTypeEnum.class);
            var value = getReceiptValue(receiptInfo, fieldType);
            if (value == null) {
                continue;
            }
            var fieldValue = new FieldValueRequest();
            fieldValue.setCode(code);
            fieldValue.setValue(value);
            result.add(fieldValue);
        }
        return result;
    }

    private String getReceiptValue(ReceiptInfo receiptInfo, FieldTypeEnum fieldType) {
        return switch (fieldType) {
            case MERCHANT_NAME -> firstShopName(receiptInfo.getShopInfo());
            case MALL_NAME -> receiptInfo.getShopBranch();
            case TRANSACTION_ID -> receiptInfo.getSerialNo();
            case PAYMENT_METHOD -> receiptInfo.getPayment();
            case PAYABLE_AMOUNT -> receiptInfo.getDueAmount();
            case ACTUAL_PAYMENT_AMOUNT -> receiptInfo.getAmount() == null
                    ? null : receiptInfo.getAmount().toPlainString();
            case TRANSACTION_DATE -> receiptInfo.getTradeDateOnly();
            case TRANSACTION_TIME -> receiptInfo.getTradeTimeOnly();
            default -> null;
        };
    }

    private String firstShopName(List<ShopInfo> shopInfoList) {
        if (shopInfoList == null || shopInfoList.isEmpty() || shopInfoList.get(0) == null) {
            return null;
        }
        return shopInfoList.get(0).getShopName();
    }

    private void processBatch(Long setId, List<EvaluationSetItemImportRequest> importItems,
                              ManualEvaluationSetCreateRequest sourceRequest) {
        var strategy = strategyRegistry.get(sourceRequest.getEvaluationType());
        var items = new ArrayList<EvaluationSetItem>(importItems.size());
        for (EvaluationSetItemImportRequest request : importItems) {
            var values = new ArrayList<FieldValue>();
            for (FieldValueRequest value : request.getBaselineValues()) {
                values.add(EvaluationSetMapping.INSTANCE.toFieldValue(value));
            }
            try {
                strategy.validateGroundTruth(values);
            } catch (IllegalArgumentException exception) {
                throw new EvaluationSetImportException(CodeEnum.FIELD_VALUES_INVALID,
                        CodeEnum.FIELD_VALUES_INVALID.getDesc(), exception);
            }
            items.add(com.jd.mallcoo.mp.utils.AuthRepUtil.initializeCreate(
                    () -> EvaluationSetMapping.INSTANCE.toItemEntity(request, setId)));
        }
        itemRepository.insertBatch(items);
    }

    private void cleanupInsertedItems(Long setId, Throwable cause) {
        try {
            itemRepository.deleteBySetId(setId);
        } catch (RuntimeException cleanupException) {
            cause.addSuppressed(cleanupException);
            logger.error("清理线上人工识别评测集样本失败 setId={}", setId, cleanupException);
        }
    }
}
