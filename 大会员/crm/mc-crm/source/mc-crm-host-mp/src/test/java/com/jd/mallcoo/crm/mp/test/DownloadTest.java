package com.jd.mallcoo.crm.mp.test;

import com.jd.mallcoo.crm.mp.domain.MemberPreDePageQueryParam;
import com.jd.mallcoo.crm.mp.service.MemberPreDeService;
import com.jd.mallcoo.crm.mp.web.ServiceInitializer;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;

/**
 * @author yuanchengman
 * @date 2022-04-13
 */
@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class DownloadTest {
    @Autowired
    private MemberPreDeService memberPreDeService;

    @Test
    public void test1() {
        MemberPreDePageQueryParam param = new MemberPreDePageQueryParam();
        param.setGroupId(844L);
        param.setCardNo("");
        param.setMobile("");

        memberPreDeService.export(param);
    }
}
