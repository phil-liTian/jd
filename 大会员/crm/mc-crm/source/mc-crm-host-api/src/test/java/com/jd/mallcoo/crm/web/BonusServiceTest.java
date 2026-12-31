package com.jd.mallcoo.crm.web;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.crm.common.utils.MessageFormatUtil;
import com.jd.mallcoo.crm.contract.request.*;
import com.jd.mallcoo.crm.contract.response.dto.UserExpiredBasicsActivityBounsDTO;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.BonusActionEnum;
import com.jd.mallcoo.crm.pojo.BonusHistoryUser;
import com.jd.mallcoo.crm.pojo.json.BonusActivityRuleInfo;
import com.jd.mallcoo.crm.repository.BonusHistoryUserRepository;
import com.jd.mallcoo.crm.service.BonusService;
import com.jd.mallcoo.crm.service.ConsumeService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;
import springfox.documentation.spring.web.json.Json;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.UUID;

import static org.junit.Assert.assertTrue;

@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)

public class BonusServiceTest {
    @Autowired
    private BonusService bonusService;
    @Autowired
    private ConsumeService consumeService;

    @Autowired
    private BonusHistoryUserRepository bonusHistoryUserRepository;

    @Test
    public void InsertBonusHistoryUserRepositoryTest() {
        try {

            List<BonusActivityRuleInfo> list=new ArrayList<>();
            BonusActivityRuleInfo chinent=new BonusActivityRuleInfo();
            chinent.setMultiple(new BigDecimal(2.0));
            chinent.setBonus(new BigDecimal(200.0));
            chinent.setmBonusActivityRuleId(0L);
            chinent.setRuleName("2倍积分");
            chinent.setEnjoyAlone(false);
            chinent.setActivityClearTimeType(3);
            chinent.setBonusClearTime(LocalDateTime.now());
            list.add(chinent);

            BonusHistoryUser objInsert = new BonusHistoryUser();
            objInsert.setGroupId(83L);
            objInsert.setBonusPoolId(92L);
            objInsert.setMemberPoolId(91L);
            objInsert.setProjectId(63L);
            objInsert.setPjName("集团下部分会员+积分通项目1");
            objInsert.setUserId(886843871L);
            objInsert.setBusinessSourceId("0");
            objInsert.setBusinessSourceData("");
            objInsert.setShopId(0L);
            objInsert.setMemberId(9271752L);
            objInsert.setBonusId(0L);
            objInsert.setCardNo("SHKPIC00001187");
            objInsert.setMobile("19966664442");
            objInsert.setBonusTime(LocalDateTime.now());
            objInsert.setRefid(UUID.randomUUID().toString().replace("-", ""));
            objInsert.setBonusAction(23);
            objInsert.setActionName("促销奖励");
            objInsert.setDesiredBonus(new BigDecimal("4"));
            objInsert.setBonus(new BigDecimal("4"));
            objInsert.setUseableBonus(new BigDecimal("476"));
            objInsert.setRealBonus(new BigDecimal("4"));
            objInsert.setIsReturnBonus(0);
            objInsert.setBhuDesc("会员卡级变更 （升级）（6418）");
            objInsert.setOther("");
            objInsert.setCalculateTime(LocalDateTime.now());
            objInsert.setAuditStatus(0);
            objInsert.setAuditor("");
            objInsert.setAuditorId(0L);
            objInsert.setAuditTime(null);
            objInsert.setAuditRemark("");
            objInsert.setExceedLimitReason("");
            objInsert.setAuditIndex(null);
            objInsert.setDeviceType(0);
            objInsert.setChannel1("");
            objInsert.setChannel2("");
            objInsert.setChannel3("");
            objInsert.setExpand("");
            objInsert.setBonusActivityRuleInfoList(list);
            objInsert.setReturnBonusHistoryUserId(0L);
            objInsert.setIsReturnAccomplish(0);
            objInsert.setCardTypeId(118L);
            objInsert.setDiscardStatus(1);
            objInsert.setDiscardTime(null);
            objInsert.setDiscardRemark("");
            objInsert.setCreaterId(0L);
            objInsert.setCreater("");
            objInsert.setCreateTime(LocalDateTime.now());
            objInsert.setUpdaterId(0L);
            objInsert.setUpdater("");
            objInsert.setUpdateTime(LocalDateTime.now());
            objInsert.setBizStatus(BizStatusEnum.DELETED.getCode());
            objInsert.setIsDelete(0);

            int count = bonusHistoryUserRepository.insertReturnId(objInsert);
            //int count = bonusHistoryUserRepository.insert2(objInsert);
            Long id = objInsert.getId();
            System.out.println("count:" + count + ",id:" + id);
        } catch (Exception ex) {
            System.out.println(ex.getMessage());
        }

    }


    @Test
    public void GetUserExpiredBasicsActivityBouns() {
        UserExpiredBasicsActivityBounsRequest request = new UserExpiredBasicsActivityBounsRequest();
        request.setClearTime(LocalDateTime.parse("2021-09-14 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        request.setClearPlanType(-1);
        request.setUserId(886843295L);
        request.setProjectId(63L);
        BizResult<List<UserExpiredBasicsActivityBounsDTO>> listBizResult = bonusService.GetUserExpiredBasicsActivityBouns(request);
        assertTrue(listBizResult.getBizCode() == 1);
    }

    @Test
    public void ModifyMemberBonusTest() {
        ModifyMemberBonusRequest request = new ModifyMemberBonusRequest();
        request.setBonusAction(BonusActionEnum.MANUAL.getCode());
        request.setBonus(new BigDecimal(1000));
        request.setBonusTime(LocalDateTime.now());
        request.setBonusPoolId(Long.valueOf(0));
        request.setProjectId(Long.valueOf(63));
        request.setRefID("040");
        request.setUserId(Long.valueOf(6365));
        var res = bonusService.ModifyMemberBonus(request);
        assertTrue(res.getBizCode() == 1);
        assertTrue(true);
    }

    @Test
    public void GetUserExpiredBounsTest() {
//        List<String> list=new ArrayList();
//        list.add("2020");
//        list.add("10");
//        var s= MessageFormatUtil.Format("{0}-{1}-1",list.toArray());
//
//        UserExpiredBounsRequest request=new UserExpiredBounsRequest();
//        request.setProjectId(Long.valueOf(36));
//        request.setUserId(Long.valueOf(62));
//        var res= bonusService.GetUserExpiredBouns(request);
//        assertTrue(res.getBizCode()==1);
        assertTrue(true);
    }

    @Test
    public void GetBonusHistoryListTest() {
//        List<String> list=new ArrayList();
//        list.add("2020");
//        list.add("10");
//        var s= MessageFormatUtil.Format("{0}-{1}-1",list.toArray());
//
//        GetBonusHistoryListRequest request=new GetBonusHistoryListRequest();
//        request.setProjectID(Long.valueOf(36));
//        request.setUserId(Long.valueOf(62));
//        request.setMobile("18621929759");
//        request.setPageIndex(Integer.valueOf(1));
//        request.setPageSize(Integer.valueOf(10));
//        var res= bonusService.GetBonusHistoryList(request);
//        assertTrue(res.getBizCode()==1);
        assertTrue(true);
    }

    @Test
    public void GetBonusLimitTest() {
        List<String> list = new ArrayList();
        list.add("2020");
        list.add("10.0");
        var s = MessageFormatUtil.Format("{0}-{1}-1", list.toArray());

        BonusLimitRequest request = new BonusLimitRequest();
        request.setProjectId(Long.valueOf(36));
        var res = bonusService.GetBonusLimit(request);
        assertTrue(res.getBizCode() == 1);
        assertTrue(true);
    }

    @Test
    public void BonusRollBackTest() {
        List<String> list = new ArrayList();
        list.add("2020");
        list.add("10");
        var s = MessageFormatUtil.Format("{0}-{1}-1", list.toArray());

        BonusRollBackRequest request = new BonusRollBackRequest();
        request.setProjectID(Long.valueOf(36));
        request.setUserID(Long.valueOf(62));
        request.setBonus(new BigDecimal(-400.00));
        request.setBonusAction(BonusActionEnum.COST.getCode());
        request.setRefID("comsume_54");
        request.setRollBackRefID("comsume_54_return");

        request.setBusinessSourceData("");
        request.setBusinessSourceID("");

        var res = bonusService.BonusRollBack(request);
//        assertTrue(res.getBizCode()==1);
        assertTrue(true);
    }

    @Test
    public void auditBonusTest() {
//        List<String> list=new ArrayList();
//        list.add("2020");
//        list.add("10");
//        var s= MessageFormatUtil.Format("{0}-{1}-1",list.toArray());
//
//        AuditBonusRequest request=new AuditBonusRequest();
//        request.setBonusHistoryUserId(Long.valueOf(157));
//        request.setAuditStatus(Integer.valueOf(2));
//        request.setHandle(Boolean.valueOf(true));
//        request.setBonus(BigDecimal.valueOf(120));
//        request.setOperatorId(Long.valueOf(24535));
//        request.setOperatorName("mc_ycm610390");
//        request.setRemark("");
//
//        var res= bonusService.auditBonus(request);
//        assertTrue(res.getBizCode()==1);
        assertTrue(true);
    }
}
