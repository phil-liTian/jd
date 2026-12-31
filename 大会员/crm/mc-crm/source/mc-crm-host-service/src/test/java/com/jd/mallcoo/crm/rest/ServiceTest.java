package com.jd.mallcoo.crm.rest;

import com.jd.mallcoo.crm.business.bonus.center.tactic.ConsumeTac;
import com.jd.mallcoo.crm.contract.request.consume.ConsumeRequest;
import com.jd.mallcoo.crm.contract.response.dto.ConsumeDTO;
import com.jd.mallcoo.crm.domain.BonusRuleSelectedEntity;
import com.jd.mallcoo.crm.openapi.contract.MaxAuditBonusRequest;
import com.jd.mallcoo.crm.pojo.BonusHistoryUser;
import com.jd.mallcoo.crm.repository.BonusHistoryUserRepository;
import com.jd.mallcoo.crm.repository.MemberRepository;
import com.jd.mallcoo.crm.service.BonusService;
import com.jd.mallcoo.crm.service.ConsumeService;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringRunner;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2022-01-19
 */
@RunWith(SpringRunner.class)
@SpringBootTest(classes = ServiceInitializer.class)
public class ServiceTest {
    @Autowired
    private ConsumeService consumeService;
    @Autowired
    private ConsumeTac consumeTac;
    @Autowired
    private MemberRepository memberRepository;
    @Autowired
    private BonusService bonusService;

    @Autowired
    private BonusHistoryUserRepository bonusHistoryUserRepository;

    @Test
    public void test1() {
        String json = "{\"amount\":\"500\",\"deviceId\":\"\",\"memberId\":9271660,\"projectId\":64,\"remark\":\"\",\"shopId\":5342,\"tradeSerialNo\":\"\",\"tradeTime\":\"2022-01-19 14:26:24\",\"userId\":886843779}";
        ConsumeRequest request = JsonUtil.parseObject(json, ConsumeRequest.class);
        BizResult<ConsumeDTO> result = consumeService.consume(request);
    }

    @Test
    public void test3() {
        BonusHistoryUser bonusHistoryUser = bonusHistoryUserRepository.getById(5509591);
        MaxAuditBonusRequest request=new MaxAuditBonusRequest();
        request.setBonusHistoryUserId(bonusHistoryUser.getId());
        request.setGroupId(bonusHistoryUser.getGroupId());
        request.setProjectId(bonusHistoryUser.getProjectId());
        request.setUserId(bonusHistoryUser.getUserId());
        request.setShopId(bonusHistoryUser.getShopId());
        request.setBonus(bonusHistoryUser.getBonus());
        request.setTradeTime(bonusHistoryUser.getBonusTime());
        request.setBonusAction(bonusHistoryUser.getBonusAction());

        BigDecimal maxAuditBonus = bonusService.getMaxAuditBonus(request);
    }

    @Test
    public void test2() {
        var mallcard1 = memberRepository.getNormalMember(2L, 2L, 886843175L);
        BonusRuleSelectedEntity ruleBonus = consumeTac.getRuleBonus(2L, 3L, 2L, 5426L,
                BigDecimal.valueOf(200), 886843175L,
                LocalDateTime.of(2022, 2, 11, 15, 41, 20),
                2L, mallcard1);
    }
}
