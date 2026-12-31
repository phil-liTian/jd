package com.jd.mallcoo.crm.web;

import com.jd.mallcoo.crm.contract.request.GetCardUpConditionRequest;
import com.jd.mallcoo.crm.contract.response.dto.GetMemberPreDeConditionDTO;
import com.jd.mallcoo.crm.contract.response.dto.GradeMarginConditionDTO;
import com.jd.mallcoo.crm.service.MemberUpgradeDowngradeService;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;

@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class MemberUpDeServiceTest {
    @Autowired
    private MemberUpgradeDowngradeService memberUpgradeDowngradeService;

    @Test
    public void myTest() {
        GetCardUpConditionRequest request=new GetCardUpConditionRequest();
        request.setProjectId(63);
        request.setUserId(886843155);
        GetMemberPreDeConditionDTO result = memberUpgradeDowngradeService.getMemberPreDeCondition(request);
        System.out.println(1);
    }
    @Test
    public  void  myUpTest()
    {
        GetCardUpConditionRequest request=new GetCardUpConditionRequest();
        request.setProjectId(12066L);
        request.setUserId(384L);

        GradeMarginConditionDTO dto = memberUpgradeDowngradeService.getCardUpCondition(request);

    }
}
