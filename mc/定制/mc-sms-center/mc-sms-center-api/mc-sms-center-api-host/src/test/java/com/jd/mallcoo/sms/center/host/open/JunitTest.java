package com.jd.mallcoo.sms.center.host.open;

import cn.hutool.core.util.RandomUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.junit.Assert;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringRunner;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.api.contract.request.CreateUserRequest;
import com.jd.mallcoo.sms.center.api.contract.response.UserDTO;
import com.jd.mallcoo.sms.center.api.core.service.UserMysqlService;

/**
 * 示例单元测试
 *
 * @author mallcoo
 */
@RunWith(SpringRunner.class)
@SpringBootTest(classes = ServiceInitializer.class)
public class JunitTest {
    @Autowired
    private UserMysqlService userService;

    @Test
    public void testUserQuery() {
        BizResult<UserDTO> bizResult = userService.getByName("tom");
        UserDTO user = bizResult.getData();
        Assert.assertNotNull(user);
    }

    @Test
    public void testUserInsert() {
        CreateUserRequest request = new CreateUserRequest();
        request.setMobile("131" + RandomUtil.randomString(RandomUtil.BASE_NUMBER, 8));
        request.setName(RandomUtil.randomString(6));
        request.setGender(1);

        BizResult<?> bizResult = userService.create(request);
        System.out.println(JsonUtil.obj2String(bizResult));
    }
}
