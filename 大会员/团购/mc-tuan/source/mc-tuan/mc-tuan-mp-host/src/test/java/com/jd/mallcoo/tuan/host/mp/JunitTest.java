package com.jd.mallcoo.tuan.host.mp;

import com.jd.mallcoo.tuan.mp.core.repository.mongo.EnterpriseConfigRepository;
import com.jd.mallcoo.tuan.pojo.mongo.EnterpriseConfig;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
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
    @Autowired
    private EnterpriseConfigRepository enterpriseConfigRepository;

    @Test
    public void testUpdate() {
        EnterpriseConfig config = enterpriseConfigRepository.get(1L);
        config.setSubTitle(config.getSubTitle() + "1");
        enterpriseConfigRepository.updateById(config);
    }

    @Test
    public void testSave() {
        EnterpriseConfig config = enterpriseConfigRepository.get(1L);
        config.setSubTitle(config.getSubTitle() + "1");
        enterpriseConfigRepository.saveOrUpdate(config);
    }
}
