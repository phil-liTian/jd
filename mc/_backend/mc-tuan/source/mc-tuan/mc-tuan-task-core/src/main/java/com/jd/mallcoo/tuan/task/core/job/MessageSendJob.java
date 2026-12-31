package com.jd.mallcoo.tuan.task.core.job;

import com.jd.mallcoo.tuan.common.enums.TaskState;
import com.jd.mallcoo.tuan.pojo.mongo.SendGroupMsgTask;
import com.jd.mallcoo.tuan.task.core.client.Msg2ApiClient;
import com.jd.mallcoo.tuan.task.core.client.MsgApiClient;
import com.jd.mallcoo.tuan.task.core.client.dto.OrderCollection;
import com.jd.mallcoo.tuan.task.core.client.dto.TemplateMessage;
import com.jd.mallcoo.tuan.task.core.client.dto.UserAuth;
import com.jd.mallcoo.tuan.task.core.client.request.SendMessageRequest;
import com.jd.mallcoo.tuan.task.core.client.request.TemplateMessageRequest;
import com.jd.mallcoo.tuan.task.core.repository.mongo.SendGroupMsgTaskRepository;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.format.DateTimeFormatter;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

@Service
public class MessageSendJob {

    private static final Logger log = LoggerFactory.getLogger(MessageSendJob.class);

    @Autowired
    private SendGroupMsgTaskRepository sendGroupMsgTaskRepository;
    @Autowired
    private MsgApiClient msgApiClient;
    @Autowired
    private Msg2ApiClient msg2ApiClient;

    public void execute() {
        List<SendGroupMsgTask> preTasks = sendGroupMsgTaskRepository.getPreTask(100);
        if (CollectionUtils.isEmpty(preTasks)) {
            preTasks.forEach(this::doWork);
        }
    }

    void doWork(SendGroupMsgTask task) {
        try {
            TemplateMessage request = new TemplateMessage();
            request.setBusinessId("group");
            request.setBusinessModuleId("group");
            request.setBusinessNodeId("groupstart");
            request.setMallId((int) task.getMallId());
            request.setUserId(task.getUserId());

            Map<String, String> parameters = new HashMap<>();
            parameters.put("mid", String.valueOf(task.getMallId()));
            parameters.put("tid", String.valueOf(task.getTuanId()));
            parameters.put("tuanname", task.getTuanName());
            parameters.put("username", task.getUserName());
            parameters.put("begintime", task.getBeginTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            request.setParameters(parameters);

            if (TemplateMessage.validateMessage(request, null)) {
                msgApiClient.send(new TemplateMessageRequest(request));
            }

            sendGroupMsgTaskRepository.incremCount(task, TaskState.Success.getCode(), "");

            // 这边做2.0的消息中心
            SendMessageRequest sendMessageRequest = new SendMessageRequest();
            sendMessageRequest.setEvent("groupstart");
            sendMessageRequest.setMallId(task.getMallId());
            sendMessageRequest.setModule("group");
            sendMessageRequest.setOrder(new OrderCollection());

            Map<String, String> parameters2 = new HashMap<>();
            parameters2.put("mid", String.valueOf(task.getMallId()));
            parameters2.put("tid", String.valueOf(task.getTuanId()));
            parameters2.put("tuanname", task.getTuanName());
            parameters2.put("username", task.getUserName());
            parameters2.put("begintime", task.getBeginTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            sendMessageRequest.setParameters(parameters2);

            UserAuth userAuth = new UserAuth();
            userAuth.setUserId(task.getUserId());
            sendMessageRequest.setUserAuth(userAuth);

            msg2ApiClient.sendMessage(sendMessageRequest);
        } catch (Exception ex) {
            log.error("", ex);
            sendGroupMsgTaskRepository.incremCount(task, TaskState.Watting.getCode(), ex.getMessage());
        }
    }

}
