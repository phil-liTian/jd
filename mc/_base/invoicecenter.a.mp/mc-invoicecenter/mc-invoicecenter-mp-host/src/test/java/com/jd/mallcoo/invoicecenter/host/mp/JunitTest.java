package com.jd.mallcoo.invoicecenter.host.mp;

import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringRunner;
import com.jd.mallcoo.invoicecenter.mp.core.service.InvoceConfigService;

/**
 * 示例单元测试
 *
 * @author mallcoo
 */
@RunWith(SpringRunner.class)
@SpringBootTest(classes = ServiceInitializer.class)
public class JunitTest {
    @Autowired
    private InvoceConfigService invoceConfigService;


}
