package com.jd.mallcoo.crm.mp.test;

import com.jd.mallcoo.crm.mp.business.AutoFillBizService;
import com.jd.mallcoo.crm.mp.repository.ShopRepository;
import com.jd.mallcoo.crm.mp.web.ServiceInitializer;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;

import javax.annotation.Resource;

import static org.junit.Assert.assertTrue;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-13
 */
@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class AutoFillTest {

    @Resource
    private AutoFillBizService autoFillBizService;

    @Resource
    private ShopRepository shopRepository;

    @Test
    public void InsertFillTest() {
        AutoFillTestModel model = new AutoFillTestModel();
        autoFillBizService.insertFill(model);
        boolean flag = model.getCreateTime() != null && model.getUpdateTime() != null;
        assertTrue(flag);
    }

    @Test
    public void updateFillTest() {
        AutoFillTestModel model = new AutoFillTestModel();
        autoFillBizService.insertFill(model);
        boolean flag = model.getUpdateTime() != null;
        assertTrue(flag);
    }

    @Test
    public void updateFillTest2() {
        AutoFillTestModel model = new AutoFillTestModel();
        autoFillBizService.updateFill(model);
        boolean flag = model.getCreateTime() == null;
        assertTrue(flag);
    }

    @Test
    public void updateFillTest3() {
        AutoFillTestModel model = new AutoFillTestModel();
        autoFillBizService.updateFill(model);
        boolean flag = model.getCreateTime() == null;
        assertTrue(flag);
    }
}
