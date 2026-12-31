package com.jd.mallcoo.crm.mp.test;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.crm.enums.GradeTypeEnum;
import com.jd.mallcoo.crm.mp.contract.request.MemberUpdeRemindSettingUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberGradingMessageSettingDTO;
import com.jd.mallcoo.crm.mp.domain.MemberGradingMessageSettingParam;
import com.jd.mallcoo.crm.mp.domain.MemberUpdeRemindSettingUpdateParam;
import com.jd.mallcoo.crm.mp.objmapping.MemberUpdeRemindSettingMapping;
import com.jd.mallcoo.crm.mp.service.MemberGradingMessageSettingService;
import com.jd.mallcoo.crm.mp.service.MemberUpdeRemindSettingService;
import com.jd.mallcoo.crm.mp.web.ServiceInitializer;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;

import javax.annotation.Resource;

@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class MemberGradingMessageSettingTest {

    @Resource
    private MemberUpdeRemindSettingService memberUpdeRemindSettingService;

    @Resource
    private MemberGradingMessageSettingService memberGradingMessageSettingService;

    @Test
    public void Run() {

        //MemberGradingMessageSettingDTO setting = memberGradingMessageSettingService.getDeSetting(2);
        String strJson="{\"id\":6,\"groupId\":2,\"memberPoolId\":2,\"upRemindSwitch\":1,\"upRemindRuleList\":[{\"conditionValue\":55,\"preRemindValue\":1,\"ruleId\":32,\"gradeTimeYearCondition\":0,\"upGradeCondition\":1,\"upGradeTimeCondition\":1},{\"conditionValue\":2,\"preRemindValue\":null,\"ruleId\":32,\"gradeTimeYearCondition\":0,\"upGradeCondition\":2,\"upGradeTimeCondition\":1},{\"conditionValue\":3,\"preRemindValue\":null,\"ruleId\":32,\"gradeTimeYearCondition\":0,\"upGradeCondition\":3,\"upGradeTimeCondition\":1}],\"deRemindSwitch\":0,\"deRemindRuleList\":[],\"memberDeMessageSettingRequest\":{\"messageSwitch\":1,\"times\":\"00:00:00\"},\"memberGradingMessageSettingRequest\":{\"messageSwitch\":0,\"times\":null}}";

        MemberUpdeRemindSettingUpdateRequest request= JSON.parseObject(strJson,MemberUpdeRemindSettingUpdateRequest.class);


        Long groupId=2L;
        Long projectId=null;

        MemberUpdeRemindSettingUpdateParam param = MemberUpdeRemindSettingMapping.INSTANCE.toParam(request);

        boolean success = memberUpdeRemindSettingService.insertOrUpdate(groupId, projectId, param);

        MemberGradingMessageSettingParam paramDe = memberGradingMessageSettingService.toParam(request.getMemberDeMessageSettingRequest(), GradeTypeEnum.DEGRADE,request.getGroupId(),request.getMemberPoolId());
        boolean successDe = memberGradingMessageSettingService.insertUpdate(groupId, projectId, paramDe);


        MemberGradingMessageSettingParam paramGrading = memberGradingMessageSettingService.toParam(request.getMemberGradingMessageSettingRequest(), GradeTypeEnum.GRADING,request.getGroupId(),request.getMemberPoolId());
        boolean successGrading = memberGradingMessageSettingService.insertUpdate(groupId, projectId, paramGrading);

        System.out.println("1");

    }
}
