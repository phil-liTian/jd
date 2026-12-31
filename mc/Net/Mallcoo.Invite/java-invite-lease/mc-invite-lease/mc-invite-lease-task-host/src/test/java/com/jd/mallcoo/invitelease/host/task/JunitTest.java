package com.jd.mallcoo.invitelease.host.task;

import org.junit.Assert;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringRunner;
import com.jd.mallcoo.invitelease.pojo.mysql.entity.User;
import com.jd.mallcoo.invitelease.task.core.service.UserService;

/**
 * 示例单元测试
 *
 * @author mallcoo
 */
@RunWith(SpringRunner.class)
@SpringBootTest(classes = ServiceInitializer.class)
public class JunitTest {
    @Autowired
    private UserService userService;

    @Test
    public void testUserQuery() {
        User user = userService.getUser("tom");
        Assert.assertNotNull(user);
    }
}
