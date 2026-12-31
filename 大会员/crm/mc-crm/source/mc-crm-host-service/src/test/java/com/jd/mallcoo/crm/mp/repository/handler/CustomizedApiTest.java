package com.jd.mallcoo.crm.mp.repository.handler;

import com.jd.mallcoo.crm.client.CustomizedApi;
import com.jd.mallcoo.crm.client.vo.GetUpgradeRulesDTO;
import com.jd.mallcoo.crm.client.vo.GetUpgradeRulesRequest;
import com.jd.mallcoo.crm.contract.request.GetCardUpConditionRequest;
import com.jd.mallcoo.crm.contract.response.dto.GradeMarginConditionDTO;
import com.jd.mallcoo.crm.rest.ServiceInitializer;
import com.jd.mallcoo.crm.service.MemberUpgradeDowngradeService;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class CustomizedApiTest {

    @Autowired
    private CustomizedApi customizedApi;

    @Autowired
    private MemberUpgradeDowngradeService memberUpgradeDowngradeService;

    @Test
    public void apiTest() {
        GetUpgradeRulesRequest request = new GetUpgradeRulesRequest();
        request.setCalculateTime(LocalDateTime.parse("2021-06-10 11:11:20", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        request.setCardTypeId(11L);
        request.setUserId(121212L);
        request.setProjectId(216L);
        ResultVO<BizResult<GetUpgradeRulesDTO>> upgradeRules = customizedApi.getUpgradeRules("http://openapiext.crm-t.mallcoo.cn/member/GetUpgradeRules", request);
        System.out.println(upgradeRules.code);
    }

    @Test
    public void test1(){
        GetCardUpConditionRequest request = new GetCardUpConditionRequest();
        request.setProjectId(63L);
        request.setUserId(886843247L);

        GradeMarginConditionDTO dto = memberUpgradeDowngradeService.getCardUpCondition(request);
        System.out.println(JsonUtil.serialize(dto));
    }

}
