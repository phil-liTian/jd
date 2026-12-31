package com.jd.mallcoo.common.core.message.runner;

import com.jd.mallcoo.common.core.client.ApiClientProxy;
import com.jd.mallcoo.common.core.repository.OpenConfigRepository;
import com.jd.mallcoo.common.core.repository.SmsSenderConfigRepository;
import com.jd.mallcoo.crm.common.utils.FastJsonUtil;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.CodeEnum;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.enums.TaskStatusEnum;
import com.jd.mallcoo.crm.pojo.ApiInvokeTask;
import com.jd.mallcoo.crm.pojo.OpenConfig;
import com.jd.mallcoo.crm.pojo.SmsSenderConfig;
import com.jd.mallcoo.crm.pojo.json.OpenConfigItem;
import com.jd.mallcoo.crm.pojo.json.SmsSenderConfigItem;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Optional;

/**
 * local api执行器
 *
 * @author yuanchengman
 * @date 2021-07-26
 */
public class LocalApiMessageRunner extends AbstractApiMessageRunner {
    private final Logger logger = LoggerFactory.getLogger(getClass());

    private static final String APP_ID = "appId";
    private static final String PUBLIC_KEY = "publicKey";
    private static final String PRIVATE_KEY = "privateKey";

    @Autowired
    private OpenConfigRepository openConfigRepository;

    @Resource(name = "smsSenderConfigRepositorySecond")
    private SmsSenderConfigRepository smsSenderConfigRepository;

    @Autowired
    private ApiClientProxy apiClientProxy;

    @Autowired
    private LocalApiMessageRunner self;

    @Override
    public void run(ApiInvokeTask task) {
        try {
            logger.info("ApiMessageRunner start, task info: " + JsonUtil.serialize(task));
            task.setInvokeTime(LocalDateTime.now());

            toRunningStateIfNot(task);

            if (task.getApiUrl().contains("TODO")) {
                task.setTaskStatus(TaskStatusEnum.Success.getCode());
            } else {
                Map<String, String> signMap = initSignSetting(task.getGroupId(), task.getProjectId(), task.getRequestType());

                if (isFirstInvoke(task)) {
                    super.doWithRetry(() -> runCore(task, signMap));
                } else {
                    runCore(task, signMap);
                }
            }
        } catch (Exception exception) {
            logger.error("ApiMessageRunner exception", exception);

            if (StringUtils.isEmpty(task.getCallResponse())) {
                BizResult result = new BizResult(CodeEnum.Error.getCode(), exception.getMessage());
                task.setCallResponse(JsonUtil.serialize(result));
            }

            task.setBizRemark(exception.getMessage());
            task.setTaskStatus(TaskStatusEnum.FAIL.getCode());
        } finally {
            self.removeOrUpdateTask(task);
        }
    }

    private boolean isFirstInvoke(ApiInvokeTask task) {
        return task.getRetryTime().equals(task.getMaxRetryTime());
    }

    private boolean runCore(ApiInvokeTask task, Map<String, String> signMap) {
        String responseJson = apiClientProxy.post(task.getApiUrl(), task.getCallRequest(),
                signMap.get(APP_ID), signMap.get(PUBLIC_KEY), signMap.get(PRIVATE_KEY));
        task.setCallResponse(responseJson);
        if (StringUtils.isNotBlank(responseJson)) {
            Integer code = FastJsonUtil.eval(responseJson, "$.Code", Integer.class);
            if (code != null && code == 1) {
                task.setTaskStatus(TaskStatusEnum.Success.getCode());
            } else {
                task.setTaskStatus(TaskStatusEnum.FAIL.getCode());
            }
        } else {
            task.setTaskStatus(TaskStatusEnum.FAIL.getCode());
        }

        // 返回为true，代表需要重试。
        return task.getTaskStatus() != TaskStatusEnum.Success.getCode();
    }

    /**
     * 初始化调用接口时需要的验签配置
     *
     * @param groupId     集团id
     * @param projectId   项目id
     * @param messageType 消息类型，即哪个接口
     * @return
     */
    private Map<String, String> initSignSetting(Long groupId, Long projectId, Integer messageType) {
        String appId;
        String publicKey;
        String privateKey;

        //短信接口的验签配置
        if (MessageTypeEnum.SMS_BIZ_MSG.getCode() == messageType) {
            List<SmsSenderConfig> configs = smsSenderConfigRepository.getByGroupId(groupId);
            SmsSenderConfigItem configItem;
            if (projectId > 0) {
                configItem = configs.stream().filter(p -> p != null && p.getConfigItems() != null && p.getProjectId().longValue() == projectId)
                        .map(SmsSenderConfig::getConfigItems).findFirst().orElseThrow(() -> {
                            throw new RuntimeException("未找到项目的短信验签配置");
                        });
            } else {
                configItem = configs.stream().filter(p -> p != null && p.getConfigItems() != null)
                        .map(SmsSenderConfig::getConfigItems).findFirst().orElseThrow(() -> {
                            throw new RuntimeException("未找到集团的短信验签配置");
                        });
            }

            appId = configItem.getAppId();
            publicKey = configItem.getPublicKey();
            privateKey = configItem.getPrivateKey();
        } else {
            //其他接口的验签配置

            OpenConfig config = openConfigRepository.getByGroupIdAndProjectId(groupId, projectId);
            OpenConfigItem configItem = Optional.ofNullable(config).filter(p -> p.getConfigItems() != null
                            && p.getBizStatus() == BizStatusEnum.NORMAL.getCode())
                    .map(OpenConfig::getConfigItems).orElseThrow(() -> {
                        throw new RuntimeException("验签配置未设置或已冻结");
                    });

            appId = configItem.getAppId();
            publicKey = configItem.getPublicKey();
            privateKey = configItem.getPrivateKey();
        }

        return new HashMap<>(3) {{
            put(APP_ID, appId);
            put(PUBLIC_KEY, publicKey);
            put(PRIVATE_KEY, privateKey);
        }};
    }
}
