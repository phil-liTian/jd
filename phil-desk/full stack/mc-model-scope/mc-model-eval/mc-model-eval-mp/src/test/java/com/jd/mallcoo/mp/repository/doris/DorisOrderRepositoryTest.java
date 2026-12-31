package com.jd.mallcoo.mp.repository.doris;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.mp.contract.request.ManualEvaluationSetCreateRequest;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.Spy;
import org.mockito.junit.jupiter.MockitoExtension;

import java.util.List;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.mockito.Mockito.when;

/** Doris 订单最终识别结果反序列化测试。 */
@ExtendWith(MockitoExtension.class)
public class DorisOrderRepositoryTest {
    @Mock
    private DorisOrderMapper dorisOrderMapper;
    @Spy
    private ObjectMapper objectMapper = new ObjectMapper();
    @InjectMocks
    private DorisOrderRepository dorisOrderRepository;

    @Test
    public void getManualSampleBatchShouldReadOnlyRequiredReceiptFields() {
        var request = new ManualEvaluationSetCreateRequest();
        var row = new DorisOrderRow();
        row.setOrderId(20L);
        row.setImageUrl("https://example.com/20.jpg");
        row.setReceiptInfoJson("""
                {"shop_info":[{"shop_name":"第一商户","shop_id":1001}],"shop_branch":"第一商场",
                 "amount":19.90,"serial_no":"T001","ignored_field":"ignored"}
                """);
        when(dorisOrderMapper.getManualSampleBatch(
                request, null, BizStatusEnum.NORMAL.getCode(), 1000))
                .thenReturn(List.of(row));

        var result = dorisOrderRepository.getManualSampleBatch(request, null, 1000);

        assertEquals(1, result.size());
        assertEquals("第一商户", result.get(0).getReceiptInfo().getShopInfo().get(0).getShopName());
        assertEquals("第一商场", result.get(0).getReceiptInfo().getShopBranch());
        assertEquals("19.90", result.get(0).getReceiptInfo().getAmount().toPlainString());
        assertEquals("T001", result.get(0).getReceiptInfo().getSerialNo());
    }
}
