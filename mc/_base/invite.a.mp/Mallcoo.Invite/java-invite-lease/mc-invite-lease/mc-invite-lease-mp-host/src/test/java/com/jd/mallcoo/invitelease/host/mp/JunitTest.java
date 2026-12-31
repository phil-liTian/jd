package com.jd.mallcoo.invitelease.host.mp;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.junit.Assert;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringRunner;
import com.jd.mallcoo.invitelease.mp.contract.response.UserDto;

/**
 * 示例单元测试
 *
 * @author mallcoo
 */
@RunWith(SpringRunner.class)
@SpringBootTest(classes = ServiceInitializer.class)
public class JunitTest {
//    @Autowired
//    private UserMongoService userService;

    @Test
    public void testUserQuery() {
//        BizResult<UserDto> bizResult = userService.getByName("tom");
//        Assert.assertNotNull(bizResult);
    }
}
