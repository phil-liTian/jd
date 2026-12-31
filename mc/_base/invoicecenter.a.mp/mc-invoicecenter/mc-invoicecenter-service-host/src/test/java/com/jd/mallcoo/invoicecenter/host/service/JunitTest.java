package com.jd.mallcoo.invoicecenter.host.service;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.junit.Assert;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringRunner;

/**
 * 示例单元测试
 *
 * @author mallcoo
 */
@RunWith(SpringRunner.class)
@SpringBootTest(classes = ServiceInitializer.class)
public class JunitTest {

    @Test
    public void testUserQuery() {
        Assert.assertNotNull("");
    }
}
