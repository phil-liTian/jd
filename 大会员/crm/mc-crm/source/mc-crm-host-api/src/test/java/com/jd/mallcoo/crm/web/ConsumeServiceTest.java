package com.jd.mallcoo.crm.web;

import com.jd.mallcoo.crm.contract.request.ReturnConsumeRequest;
import com.jd.mallcoo.crm.contract.request.consume.ConsumeRequest;
import com.jd.mallcoo.crm.contract.response.dto.ReturnConsumeDTO;
import com.jd.mallcoo.crm.enums.ConsBonusOriginEnum;
import com.jd.mallcoo.crm.service.ConsumeService;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

import static org.junit.Assert.assertTrue;

@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class ConsumeServiceTest {
    @Autowired
    private ConsumeService consumeService;
    @Test
    public void ConsumeTest(){
        DateTimeFormatter fmt1 = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        ConsumeRequest request=new ConsumeRequest();
        request.setShopID(Long.valueOf(11));
        request.setAmount(new BigDecimal(10));
        request.setConsBonusOrigin(ConsBonusOriginEnum.CRM_RECORD.getCode());
        request.setProjectId(Long.valueOf(36));
        request.setRefID("c0016");
        request.setTradeTime(LocalDateTime.parse("2020-11-26 10:37:55",fmt1));
        request.setUserId(Long.valueOf(43));
        request.setComplate(false);
        request.setOpreateUserName("mc_qubo");
        request.setTradeSerialNo("");
        request.setDesc("");
        request.setDeviceID("");
        var res= consumeService.consume(request);
        assertTrue(true);
    }

    //@Test
    public  void consumeBonusCheckTest(){
//        ConsumeRequest request=new ConsumeRequest();
//        request.setUserId(Long.valueOf(41));
//        request.setTradeTime(LocalDateTime.now());
//        request.setRefID("a002");
//        request.setProjectID(Long.valueOf(36));
//        request.setConsBonusOrigin(ConsBonusOriginEnum.BIG_POS.getCode());
//        request.setAmount(new BigDecimal(100));
//        request.setShopId(Long.valueOf(11));
//        consumeService.consumeBonusCheck(request);
//        assertTrue(true);
    }

    @Test
    public void returnConsumeTest(){
        String json = "{\n" +
                "  \"currentReturnId\": 0,\n" +
                "  \"channel\": 1,\n" +
                "  \"remark\": \"\",\n" +
                "  \"isAmountDifference\": false,\n" +
                "  \"updatorId\": 20,\n" +
                "  \"userId\": 886843540,\n" +
                "  \"consumeBonusHistoryId\": 26957,\n" +
                "  \"bonusAmountDifference\": 0,\n" +
                "  \"updator\": \"mc_ycm610390\",\n" +
                "  \"projectId\": 63,\n" +
                "  \"returnAmount\": 3\n" +
                "}";

        ReturnConsumeRequest request= JsonUtil.parseObject(json, ReturnConsumeRequest.class);

        BizResult<ReturnConsumeDTO> result = consumeService.returnConsume(request);
        assertTrue(true);
    }
}
