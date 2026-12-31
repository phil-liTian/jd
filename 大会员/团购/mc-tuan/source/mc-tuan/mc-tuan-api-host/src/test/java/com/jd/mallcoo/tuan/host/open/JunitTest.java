package com.jd.mallcoo.tuan.host.open;

import cn.hutool.core.util.RandomUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.tuan.api.core.service.TaskCenter;
import com.jd.mallcoo.tuan.common.task.TaskConstant;
import com.jd.mallcoo.tuan.common.task.TaskInfo;
import org.junit.Assert;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringRunner;
import com.jd.mallcoo.tuan.common.utils.JsonUtil;

import static org.junit.Assert.assertTrue;

/**
 * 示例单元测试
 *
 * @author mallcoo
 */
@RunWith(SpringRunner.class)
@SpringBootTest(classes = ServiceInitializer.class)
public class JunitTest {

    @Autowired
    private TaskCenter taskCenter;

    @Test
    public void test()
    {
        TaskInfo expireTaskInfo = new TaskInfo();
        expireTaskInfo.setKey(TaskConstant.ExpireFlushOrderTaskKey);
        expireTaskInfo.setId("test123");
        taskCenter.createTask(expireTaskInfo);
    }
}
