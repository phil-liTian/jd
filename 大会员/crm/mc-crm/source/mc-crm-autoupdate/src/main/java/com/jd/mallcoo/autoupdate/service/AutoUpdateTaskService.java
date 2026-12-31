package com.jd.mallcoo.autoupdate.service;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.autoupdate.contract.client.AutoUpdateApi;
import com.jd.mallcoo.autoupdate.contract.request.BaseRequest;
import com.jd.mallcoo.autoupdate.contract.request.GetUpgradeClientConfigRequest;
import com.jd.mallcoo.autoupdate.contract.request.GetUpgradeUpdateCommandRequest;
import com.jd.mallcoo.autoupdate.contract.request.SetUpgradeUpdateLogRequest;
import com.jd.mallcoo.autoupdate.contract.response.dto.UpgradeUpdateCommandDTO;
import com.jd.mallcoo.autoupdate.domain.ApplicationParam;
import com.jd.mallcoo.autoupdate.domain.AutoUpdateTaskShellParam;
import com.jd.mallcoo.autoupdate.domain.BooleanResult;
import com.jd.mallcoo.autoupdate.domain.IdentityParam;
import com.jd.mallcoo.autoupdate.job.AutoUpdateTaskJob;
import com.jd.mallcoo.crm.common.utils.EncryptUtil;
import com.jd.mallcoo.crm.common.utils.FileUtil;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.HashMap;
import java.util.Map;

import static com.jd.mallcoo.autoupdate.utils.ShellUtil.executeCommand;

/**
 * @author liangjuntang
 */
@Service
public class AutoUpdateTaskService {
    private static final String SHELL_EXECUTOR = "bash";
    /**
     * 本地配置文件所在目录格式，其中的%s是project_code（发布系统项目code）
     */
    private static final String APPLICATION_CONFIG_DIRECTORY_FORMAT = "/mnt/myapp/%s/config/";
    private static final Logger logger = LoggerFactory.getLogger(AutoUpdateTaskJob.class);
    private DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyyMMddHHMMss");
    private static final String CONTENT_TYPE_KEY = "Content-Type";
    private static final String CONTENT_TYPE_APPLICATION_JSON = "application/json";
    private static final String SIGN_KEY_PUBLICKEY = "PublicKey";
    private static final String SIGN_KEY_SIGN = "Sign";
    private static final String SIGN_KEY_TIMESTAMP = "TimeStamp";

    @Autowired
    IdentityParam identityParam;

    @Resource
    private AutoUpdateApi autoUpdateApi;

    /**
     * 执行升级任务，一次执行可能包含多个应用系统的升级任务
     *
     * @throws Exception
     */
    public void executeAutoUpdateTask() throws Exception {
        // 升级所有应用
        upgradeApplications();
    }

    /**
     * 升级所有应用
     */
    private void upgradeApplications() throws Exception {
        // 获取本地配置的应用列表
        var applications = identityParam.getApplications();

        // 循环升级每个应用
        var sequence = 0;
        for (var application : applications) {
            upgradeApplication(application, ++sequence);
        }
    }

    /**
     * 升级应用
     *
     * @param application
     * @param sequence
     */
    private void upgradeApplication(ApplicationParam application, int sequence) throws Exception {
        String applicationId = application.getApplicationId();
        logger.info(String.format("%s.准备升级应用id:%s...", sequence, applicationId));

        // 1.调用升级API获取升级任务
        logger.info(String.format("%s.1.获取升级任务", sequence));
        var task = getUpgradeTask(application);
        if (task == null) {
            logger.info(String.format("%s.2.finished：无升级任务", sequence));
            return;
        }
        logger.info("任务内容: " + JSON.toJSONString(task));

        // 2.执行升级任务
        logger.info(String.format("%s.2.执行升级任务", sequence));
        BooleanResult runningResult = runTask(task, application);

        // 执行情况
        Boolean success = runningResult.getSuccess();
        String successTag = success == true ? "成功" : "失败";
        String message = runningResult.getMessage();
        logger.info(String.format("shell执行结果：%s， 详情：%s", successTag, message));

        // 3.调用升级API通知升级任务完成情况
        logger.info(String.format("%s.3.通知任务完成情况", sequence));
        Boolean notifySuccess = notifyTaskResult(task, success, message);
        logger.info(String.format("%s.3.通知是否成功：" + notifySuccess, sequence));

        logger.info(String.format("%s.4.finished", sequence));
    }

    /**
     * 签名header map
     *
     * @param request
     * @return
     */
    private Map<String, String> getSignHeaderMap(BaseRequest request) {
        // 签名
        String requestJson = JsonUtil.serialize(request);
        String timeStamp = Long.toString(System.currentTimeMillis() / 1000L);
        String encryptStr = "{PublicKey:" + identityParam.getPublicKey() + ",TimeStamp:" + timeStamp + ",Data:" + requestJson + ",PrivateKey:" + identityParam.getPrivateKey() + "}";
        String sign = EncryptUtil.md5EncryptTo16(encryptStr);
        // 升级API要求的是大写
        sign = sign.toUpperCase();

        // 组装签名header map
        Map<String, String> map = new HashMap<>(4);
        map.put(CONTENT_TYPE_KEY, CONTENT_TYPE_APPLICATION_JSON);
        map.put(SIGN_KEY_PUBLICKEY, identityParam.getPublicKey());
        map.put(SIGN_KEY_SIGN, sign);
        map.put(SIGN_KEY_TIMESTAMP, timeStamp);
        return map;
    }

    /**
     * 调用升级API获取升级任务
     *
     * @return
     * @throws Exception
     */
    private UpgradeUpdateCommandDTO getUpgradeTask(ApplicationParam application) throws Exception {
        // new request
        GetUpgradeUpdateCommandRequest request = new GetUpgradeUpdateCommandRequest();
        // 设置需要升级的应用，以便根据应用获取升级任务
        request.setUpgradeWebSiteServiceId(application.getApplicationId());
        request.setUpgradeClientId(application.getClientId());
        request.setClientServiceId(identityParam.getMachineId());
        request.setUserKey(identityParam.getKey());

        // 获取请求头map
        var map = getSignHeaderMap(request);

        // 发送请求获取升级任务
        ResultVO<UpgradeUpdateCommandDTO> response = autoUpdateApi.getUpgradeUpdateCommand(map, request);
        // 失败处理
        if (response.code != 1) {
            throw new Exception("获取升级指令接口返回失败，code:" + response.code + ", msg:" + response.msg);
        }

        return response.data;
    }

    /**
     * 执行任务
     *
     * @param task
     * @throws Exception
     */
    private BooleanResult runTask(UpgradeUpdateCommandDTO task, ApplicationParam application) throws Exception {
        BooleanResult result = null;

        try {
            // 获取项目code
            String projectCode = application.getProjectCode();

            // 1. 保存配置文件
            if (task.getConfigListIds() != null && !task.getConfigListIds().isEmpty()) {
                for (var configId : task.getConfigListIds()) {
                    saveConfigFile(task, configId, projectCode);
                }
            }

            // 2. 执行shell命令
            // 获取shell参数
            AutoUpdateTaskShellParam shellParam = new AutoUpdateTaskShellParam();
            shellParam.setAutoUpdateShell(identityParam.getAutoUpdateShell());
            shellParam.setImageFullname(task.getUpgradeClientUpdateVersionPackPath());
            shellParam.setProjectCode(application.getProjectCode());
            shellParam.setHostParam(application.getHostParam());
            shellParam.setPortParam(application.getPortParam());

            // 获取shell命令
            var shellCommands = getAutoUpdateCommand(shellParam);
            logger.info("shellCommands: " + JSON.toJSONString(shellCommands));

            // 执行shell命令
            result = executeCommand(shellCommands);
            logger.info(result.getMessage());
        } catch (Exception e) {
            // 记录异常信息
            result = new BooleanResult(false, e.toString());
            logger.error(e.toString());
        }

        return result;
    }

    /**
     * 保存配置文件
     *
     * @param task
     * @param configId
     * @param projectCode
     * @throws Exception
     */
    private void saveConfigFile(UpgradeUpdateCommandDTO task, int configId, String projectCode) throws Exception {
        logger.info("--开始保存配置文件，configId:" + configId);

        // 组装获取配置文件请求
        var request = new GetUpgradeClientConfigRequest();
        request.setId(configId);
        request.setUpgradeClientId(task.getUpgradeClientId());
        request.setUserKey(task.getUserKey());

        // 获取请求头map
        var map = getSignHeaderMap(request);

        // 获取配置文件
        var response = autoUpdateApi.getUpgradeClientConfig(map, request);
        // 失败处理
        if (response.code != 1) {
            throw new Exception("获取配置文件接口返回失败，code:" + response.code + ", msg:" + response.msg);
        }

        // 保存配置文件
        var configFileName = response.data.getFileUrlAndName();
        var configFilePath = String.format(APPLICATION_CONFIG_DIRECTORY_FORMAT, projectCode) + configFileName;
        var configFileContent = response.data.getFileContent();
        FileUtil.saveFile(configFilePath, configFileContent, logger);
        logger.info("--结束保存配置文件，configId:" + configId);
    }

    /**
     * 通知升级任务完成情况
     *
     * @param task
     * @throws Exception
     */
    private Boolean notifyTaskResult(UpgradeUpdateCommandDTO task, Boolean success, String remark) throws Exception {
        // new request
        SetUpgradeUpdateLogRequest request = new SetUpgradeUpdateLogRequest();
        request.setUserKey(task.getUserKey());
        request.setUpgradeUpdateCommandId(task.getUpgradeUpdateCommandId());
        request.setUpgradeClientId(task.getUpgradeClientId());
        request.setClientServiceId(task.getClientServiceId());
        request.setUpdateSucceed(success);
        request.setUpdateRemark(remark);
        request.setUpgradeUpdateTime(LocalDateTime.now());

        // 获取请求头map
        var map = getSignHeaderMap(request);

        // 通知升级任务完成情况
        ResultVO response = autoUpdateApi.setUpgradeUpdateLog(map, request);
        if (response.code != 1) {
            throw new Exception("通知升级任务完成情况返回失败，code:" + response.code + ", msg:" + response.msg);
        }

        return true;
    }

    /**
     * 获取shell命令
     *
     * @param param
     * @return
     */
    private String[] getAutoUpdateCommand(AutoUpdateTaskShellParam param) {
        // 使用字符串组装以便处理PortParam、HostParam等参数带有空格的情况
        String[] commands = new String[]{
                SHELL_EXECUTOR,
                param.getAutoUpdateShell(),
                param.getProjectCode(),
                param.getImageFullname(),
                param.getPortParam(),
                param.getHostParam()
        };

        return commands;
    }
}
