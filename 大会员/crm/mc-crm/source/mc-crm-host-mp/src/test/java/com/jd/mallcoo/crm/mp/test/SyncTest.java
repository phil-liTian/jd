package com.jd.mallcoo.crm.mp.test;

import com.jd.mallcoo.crm.mp.contract.request.SyncCategoryRequest;
import com.jd.mallcoo.crm.mp.contract.request.SyncShopRequest;
import com.jd.mallcoo.crm.mp.service.CategoryService;
import com.jd.mallcoo.crm.mp.service.ShopService;
import com.jd.mallcoo.crm.mp.web.ServiceInitializer;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.junit.Assert;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;

/**
 * @author yuanchengman
 * @date 2021-12-01
 */
@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class SyncTest {
    @Autowired
    private CategoryService categoryService;

    @Autowired
    private ShopService shopService;

    @Test
    public void syncCategoryTest() {
        SyncCategoryRequest request = new SyncCategoryRequest();
        request.setProjectId(63L);

        BizResult result = categoryService.sync(request);
        Assert.assertEquals(1, result.getBizCode());
    }

    @Test
    public void syncShopTest() {
        SyncShopRequest request = new SyncShopRequest();
        request.setProjectId(63L);

        BizResult result = shopService.sync(request);
        Assert.assertEquals(1, result.getBizCode());
    }
}
