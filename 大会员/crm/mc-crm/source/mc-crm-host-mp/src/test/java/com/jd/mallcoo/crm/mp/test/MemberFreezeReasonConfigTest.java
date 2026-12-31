package com.jd.mallcoo.crm.mp.test;

import com.jd.mallcoo.crm.mp.contract.request.MemberFreezeReasonConfigCreateRequest;
import com.jd.mallcoo.crm.mp.service.MemberFreezeReasonConfigService;
import com.jd.mallcoo.crm.mp.web.ServiceInitializer;
import org.junit.Assert;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

/**
 * @author yuanchengman
 * @date 2021-12-02
 */
@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class MemberFreezeReasonConfigTest {
    @Autowired
    private MemberFreezeReasonConfigService service;

    @Test
    public void insertTest(){
        MemberFreezeReasonConfigCreateRequest request = new MemberFreezeReasonConfigCreateRequest();
        request.setProjectId(2L);
        request.setReason("黄牛" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")));

        service.insert(request);
        Assert.assertTrue(true);
    }
}
