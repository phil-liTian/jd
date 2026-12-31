package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.mp.contract.request.ManualEvaluationSetCreateRequest;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategy;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategyRegistry;
import com.jd.mallcoo.mp.repository.EvaluationSetItemRepository;
import com.jd.mallcoo.mp.repository.EvaluationSetRepository;
import com.jd.mallcoo.mp.repository.doris.DorisOrderRepository;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSetItem;
import com.jd.mallcoo.pojo.mysql.photobonus.biz.DorisOrderSample;
import com.jd.mallcoo.pojo.mysql.photobonus.biz.ReceiptInfo;
import com.jd.mallcoo.pojo.mysql.photobonus.biz.ShopInfo;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.ArgumentCaptor;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.mockito.ArgumentMatchers.anyList;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

/** Doris 最终人工识别结果导入测试。 */
@ExtendWith(MockitoExtension.class)
public class EvaluationSetManualImportWorkerTest {
    @Mock
    private DorisOrderRepository dorisOrderRepository;
    @Mock
    private EvaluationSetRepository setRepository;
    @Mock
    private EvaluationSetItemRepository itemRepository;
    @Mock
    private EvaluationStrategyRegistry strategyRegistry;
    @Mock
    private EvaluationStrategy strategy;
    @InjectMocks
    private EvaluationSetManualImportWorker worker;

    @Test
    public void executeShouldImportOnlySelectedFieldsAndUseFirstShop() {
        var request = request(1);
        var receiptInfo = new ReceiptInfo();
        var firstShop = new ShopInfo();
        firstShop.setShopName("第一商户");
        var secondShop = new ShopInfo();
        secondShop.setShopName("第二商户");
        receiptInfo.setShopInfo(List.of(firstShop, secondShop));
        receiptInfo.setShopBranch("第一商场");
        receiptInfo.setAmount(new BigDecimal("19.90"));
        receiptInfo.setPayment("微信");
        var sample = sample(20L, receiptInfo);
        when(dorisOrderRepository.getManualSampleBatch(request, null, 1000))
                .thenReturn(List.of(sample));
        when(strategyRegistry.get(EvaluationTypeEnum.EXTRACTION)).thenReturn(strategy);

        worker.execute(1001L, request);

        @SuppressWarnings({"rawtypes", "unchecked"})
        ArgumentCaptor<List<EvaluationSetItem>> captor = ArgumentCaptor.forClass((Class) List.class);
        verify(itemRepository).insertBatch(captor.capture());
        var values = captor.getValue().get(0).getBaselineValues();
        assertEquals(List.of(101, 102, 202),
                List.of(values.get(0).getCode(), values.get(1).getCode(), values.get(2).getCode()));
        assertEquals("第一商户", values.get(0).getValue());
        assertEquals("第一商场", values.get(1).getValue());
        assertEquals("19.90", values.get(2).getValue());
        verify(setRepository).completeImport(1001L, 1L);
    }

    @Test
    public void executeShouldSkipNullReceiptInfoAndContinueCursorPaging() {
        var request = request(1);
        var skipped = sample(20L, null);
        var receiptInfo = new ReceiptInfo();
        receiptInfo.setAmount(new BigDecimal("8.00"));
        var imported = sample(10L, receiptInfo);
        when(dorisOrderRepository.getManualSampleBatch(request, null, 1000))
                .thenReturn(List.of(skipped));
        when(dorisOrderRepository.getManualSampleBatch(request, 20L, 1000))
                .thenReturn(List.of(imported));
        when(strategyRegistry.get(EvaluationTypeEnum.EXTRACTION)).thenReturn(strategy);

        worker.execute(1002L, request);

        verify(dorisOrderRepository).getManualSampleBatch(request, 20L, 1000);
        verify(itemRepository).insertBatch(anyList());
        verify(setRepository).completeImport(1002L, 1L);
    }

    private ManualEvaluationSetCreateRequest request(int sampleCount) {
        var request = new ManualEvaluationSetCreateRequest();
        request.setEvaluationType(EvaluationTypeEnum.EXTRACTION);
        request.setFieldCodeList(List.of(101, 102, 202));
        request.setCreateTimeStart(LocalDateTime.of(2026, 8, 1, 0, 0));
        request.setCreateTimeEnd(LocalDateTime.of(2026, 8, 2, 0, 0));
        request.setSampleCount(sampleCount);
        return request;
    }

    private DorisOrderSample sample(Long orderId, ReceiptInfo receiptInfo) {
        var sample = new DorisOrderSample();
        sample.setOrderId(orderId);
        sample.setImageUrl("https://example.com/" + orderId + ".jpg");
        sample.setReceiptInfo(receiptInfo);
        return sample;
    }
}
