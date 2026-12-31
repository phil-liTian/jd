package com.jd.mallcoo.mp.repository.doris;

import cn.hutool.core.util.StrUtil;
import com.fasterxml.jackson.core.JsonProcessingException;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.mp.contract.request.ManualEvaluationSetCreateRequest;
import com.jd.mallcoo.pojo.mysql.photobonus.biz.DorisOrderSample;
import com.jd.mallcoo.pojo.mysql.photobonus.biz.ReceiptInfo;
import jakarta.annotation.Resource;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/** Doris 订单查询及最终识别结果反序列化。 */
@Repository
public class DorisOrderRepository {
    private static final Logger logger = LoggerFactory.getLogger(DorisOrderRepository.class);

    @Resource
    private DorisOrderMapper dorisOrderMapper;
    @Resource
    private ObjectMapper objectMapper;

    /** 按订单 ID 倒序游标读取；每个订单只返回 ID 最小的第一条明细。 */
    public List<DorisOrderSample> getManualSampleBatch(
            ManualEvaluationSetCreateRequest request, Long lastId, int limit) {
        var rows = dorisOrderMapper.getManualSampleBatch(
                request, lastId, BizStatusEnum.NORMAL.getCode(), limit);
        var result = new ArrayList<DorisOrderSample>(rows.size());
        for (DorisOrderRow row : rows) {
            var receiptInfo = parseReceiptInfo(row);
            var sample = new DorisOrderSample();
            sample.setOrderId(row.getOrderId());
            sample.setImageUrl(row.getImageUrl());
            sample.setReceiptInfo(receiptInfo);
            result.add(sample);
        }
        return result;
    }

    private ReceiptInfo parseReceiptInfo(DorisOrderRow row) {
        if (StrUtil.isBlank(row.getReceiptInfoJson())) {
            return null;
        }
        try {
            return objectMapper.readValue(row.getReceiptInfoJson(), ReceiptInfo.class);
        } catch (JsonProcessingException exception) {
            logger.warn("解析 Doris 订单最终识别结果失败 orderId={}", row.getOrderId(), exception);
            return null;
        }
    }
}
