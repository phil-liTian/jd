import com.jd.mallcoo.common.core.message.MessageRunnerContext;
import com.jd.mallcoo.common.core.repository.ApiInvokeTaskRepository;
import com.jd.mallcoo.crm.enums.TaskStatusEnum;
import com.jd.mallcoo.crm.job.ServiceInitializer;
import com.jd.mallcoo.crm.pojo.ApiInvokeTask;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringRunner;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-08-26
 */
@RunWith(SpringRunner.class)
@SpringBootTest(classes = ServiceInitializer.class)
public class MessageTest {

    @Autowired
    private MessageRunnerContext runnerContext;

    @Autowired
    private ApiInvokeTaskRepository apiInvokeTaskRepository;

    @Test
    public void runMq() {
        Long taskId = 14L;
        ApiInvokeTask task = apiInvokeTaskRepository.getById(taskId);
        runnerContext.run(task);
    }

    @Test
    public void batchInserTask() {
        List<ApiInvokeTask> tasks = new ArrayList<>();
        for (int i = 0; i < 1000; i++) {
            ApiInvokeTask task = new ApiInvokeTask();
            task.setGroupId(83L);
            task.setProjectId(63L);
            task.setRetryTime(8);
            task.setMaxRetryTime(8);
            task.setRequestType(18);
            task.setTaskStatus(TaskStatusEnum.READY.getCode());
            task.setApiUrl("https://openapi10-t.mallcoo.cn/Score/v1/VipBonus/Change");
            task.setInvokeTime(LocalDateTime.now());
            task.setCallType(1);
            task.setCallRequest("{\"Desc\": \"%E6%89%8B%E5%8A%A8%E8%B0%83%E6%95%B4\", \"RefID\": \"crm_300\", \"GetBonus\": 1, \"CardRefID\": 886895346, \"AfterBonus\": 1.0, \"CardTypeId\": 80, \"CreateTime\": \"2022-12-14 11:21:21\", \"BonusAction\": 2000, \"BusinessSourceId\": \"204\"}");
            task.setBizRemark("test");

            tasks.add(task);
        }

        apiInvokeTaskRepository.saveBatch(tasks);
    }
}
