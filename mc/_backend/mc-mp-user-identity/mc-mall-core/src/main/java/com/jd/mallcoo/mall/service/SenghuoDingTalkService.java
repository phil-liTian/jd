package com.jd.mallcoo.mall.service;

import com.aliyun.dingtalkedu_1_0.models.QueryCollegeContactUserDetailResponse;
import com.aliyun.dingtalkoauth2_1_0.Client;
import com.aliyun.dingtalkoauth2_1_0.models.GetAccessTokenRequest;
import com.aliyun.dingtalkoauth2_1_0.models.GetAccessTokenResponse;
import com.aliyun.dingtalkoauth2_1_0.models.GetTokenResponse;
import com.aliyun.dingtalktodo_1_0.models.*;
import com.aliyun.tea.TeaException;
import com.aliyun.teautil.models.RuntimeOptions;
import com.dingtalk.api.DefaultDingTalkClient;
import com.dingtalk.api.DingTalkClient;
import com.dingtalk.api.request.OapiV2UserGetRequest;
import com.dingtalk.api.request.OapiV2UserGetuserinfoRequest;
import com.dingtalk.api.response.OapiV2UserGetResponse;
import com.dingtalk.api.response.OapiV2UserGetuserinfoResponse;
import com.jd.mallcoo.mall.dao.DingTodoTaskDao;
import com.jd.mallcoo.mall.pojo.DingTodoTask;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.MallTodoDTO;
import com.jd.mallcoo.mp.user.enums.StatusEnum;
import com.taobao.api.ApiException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.cache.annotation.Cacheable;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.UUID;

@Service
public class SenghuoDingTalkService {

    private static final Logger  log = LoggerFactory.getLogger(SenghuoDingTalkService.class);

    @Value("${dingtalk.appKey}")
    private String appKey;
    @Value("${dingtalk.appSecret}")
    private String appSecret;
    @Autowired
    private TodoService todoService;
    @Autowired
    private DingTodoTaskDao dingTodoTaskDao;



    /**
     * 使用 Token 初始化账号Client
     * @return Client
     * @throws Exception
     */
    private Client createClient() throws Exception {
        com.aliyun.teaopenapi.models.Config config = new com.aliyun.teaopenapi.models.Config();
        config.protocol = "https";
        config.regionId = "central";
        return new Client(config);
    }

    /**
     * 待办客户端
     * @return
     * @throws Exception
     */
    public static com.aliyun.dingtalktodo_1_0.Client createClientV1() throws Exception {
        com.aliyun.teaopenapi.models.Config config = new com.aliyun.teaopenapi.models.Config();
        config.protocol = "https";
        config.regionId = "central";
        return new com.aliyun.dingtalktodo_1_0.Client(config);
    }

    /**
     * 查询用户客户端
     * @return
     * @throws Exception
     */
    public static com.aliyun.dingtalkedu_1_0.Client createClientDingtalkedu() throws Exception {
        com.aliyun.teaopenapi.models.Config config = new com.aliyun.teaopenapi.models.Config();
        config.protocol = "https";
        config.regionId = "central";
        return new com.aliyun.dingtalkedu_1_0.Client(config);
    }



    @Cacheable(cacheManager = "CacheManager", value = "getDingTalkAccessTokenCache", key = "'getDingTalkAccessTokenCache'+'-'+#appKey+'-'+#appSecret", unless = "#result == null")
    public String getAccessToken() {

        GetAccessTokenRequest getAccessTokenRequest = new GetAccessTokenRequest()
                .setAppKey(appKey)
                .setAppSecret(appSecret);
        try {
            Client client = createClient();
            GetAccessTokenResponse accessToken = client.getAccessToken(getAccessTokenRequest);
            return accessToken.body.getAccessToken();
        } catch (TeaException err) {
            if (!com.aliyun.teautil.Common.empty(err.code) && !com.aliyun.teautil.Common.empty(err.message)) {
                // err 中含有 code 和 message 属性，可帮助开发定位问题
            }

        } catch (Exception _err) {
            TeaException err = new TeaException(_err.getMessage(), _err);
            if (!com.aliyun.teautil.Common.empty(err.code) && !com.aliyun.teautil.Common.empty(err.message)) {
                // err 中含有 code 和 message 属性，可帮助开发定位问题
            }

        }
        return null;
    }





    private String getAccessToken(String clientId, String clientSecret, String corpId) {
        try {
            com.aliyun.dingtalkoauth2_1_0.Client client = createClient();
            com.aliyun.dingtalkoauth2_1_0.models.GetTokenRequest getTokenRequest = new com.aliyun.dingtalkoauth2_1_0.models.GetTokenRequest()
                    .setClientId(clientId)
                    .setClientSecret(clientSecret)
                    .setGrantType("client_credentials");
            GetTokenResponse response = client.getToken(corpId, getTokenRequest);
            return response.getBody().accessToken;
        } catch (TeaException err) {
            if (!com.aliyun.teautil.Common.empty(err.code) && !com.aliyun.teautil.Common.empty(err.message)) {
                // err 中含有 code 和 message 属性，可帮助开发定位问题
                log.error("Error getting access token: {}", err.getMessage());
            }

        } catch (Exception _err) {
            TeaException err = new TeaException(_err.getMessage(), _err);
            if (!com.aliyun.teautil.Common.empty(err.code) && !com.aliyun.teautil.Common.empty(err.message)) {
                // err 中含有 code 和 message 属性，可帮助开发定位问题
                log.error("Error getting access token: {}", err.getMessage());
            }
        }
        return null;
    }

    public String getTicket(String code,String corpId) {
        try {
            DingTalkClient client = new DefaultDingTalkClient("https://oapi.dingtalk.com/topapi/v2/user/getuserinfo");
            OapiV2UserGetuserinfoRequest req = new OapiV2UserGetuserinfoRequest();
            log.info("appKey:{},appSecret:{}",appKey,appSecret);
            String accessToken = getAccessToken(appKey, appSecret,corpId);
            req.setCode(code);
            if (accessToken == null) {
               return null;
            }

            OapiV2UserGetuserinfoResponse rsp = client.execute(req, accessToken);
            if (!rsp.isSuccess()) {
                log.info("调用失败");
                log.info("Failed to get user info: {}", rsp.getErrmsg());
                return null;
            }

            log.info("Successfully got user info: {}", rsp.getBody());
            return rsp.getResult().getUserid();
        } catch (ApiException e) {
            log.error("Error getting user info: {}", e.getMessage(), e);
            return null;
        }
    }

    /**
     * 验证ticket
     * @param ticket
     * @return
     */
    public String validate(String ticket) {
        String result = "<cas:serviceResponse xmlns:cas=\"http://www.yale.edu/tp/cas\">%s</cas:serviceResponse>";

        String accessToken = getAccessToken();
        OapiV2UserGetResponse userInfo = getUserInfo(ticket, accessToken);
        if (userInfo == null) {
            result = String.format(result, "<cas:authenticationFailure code=\"INVALID_TICKET\">签名生成失败</cas:authenticationFailure>");
            return result;
        }
        result = String.format(result, "<cas:user>" + userInfo.getResult().getUserid() + "</cas:user>");
        return result;
    }


    /**
     * 发送钉钉待办
     * @param mallTodoDTO
     * @param unionId 单个执行者unionId
     * @param access_token
     */
    public void sendDingTalkTodo(MallTodoDTO mallTodoDTO , String unionId ,String access_token,Long mallId) {

        CreateTodoTaskHeaders createTodoTaskHeaders = new CreateTodoTaskHeaders();
        createTodoTaskHeaders.xAcsDingtalkAccessToken = access_token;

        CreateTodoTaskRequest.CreateTodoTaskRequestRemindNotifyConfigs remindNotifyConfigs = new CreateTodoTaskRequest.CreateTodoTaskRequestRemindNotifyConfigs()
                .setDingNotify("1")
                .setSendTodoApn("true");
        CreateTodoTaskRequest.CreateTodoTaskRequestActionListParam actionList0Param = new CreateTodoTaskRequest.CreateTodoTaskRequestActionListParam()
                .setBody("xxx");

        CreateTodoTaskRequest.CreateTodoTaskRequestActionList actionList = new CreateTodoTaskRequest.CreateTodoTaskRequestActionList()
                .setTitle("去查看")
                .setActionType(2)
                .setParam(actionList0Param)
                .setUrl(mallTodoDTO.getUrl())
                .setActionKey("ak-1-1")
                .setPcUrl(mallTodoDTO.getUrl());
        CreateTodoTaskRequest.CreateTodoTaskRequestNotifyConfigs notifyConfigs = new CreateTodoTaskRequest.CreateTodoTaskRequestNotifyConfigs()
                .setDingNotify("1")
                .setSendTodoApn("true")
                .setSendAssistantChat("true");

        //contentFieldList
        CreateTodoTaskRequest.CreateTodoTaskRequestContentFieldList contentFieldList = new CreateTodoTaskRequest.CreateTodoTaskRequestContentFieldList()
                .setFieldKey(mallTodoDTO.getName())
                .setFieldValue(String.valueOf(mallTodoDTO.getCount()));

        CreateTodoTaskRequest.CreateTodoTaskRequestDetailUrl detailUrl = new CreateTodoTaskRequest.CreateTodoTaskRequestDetailUrl()
                .setAppUrl(mallTodoDTO.getUrl())
                .setPcUrl(mallTodoDTO.getUrl());

        CreateTodoTaskRequest createTodoTaskRequest = new CreateTodoTaskRequest()
                //随机生产
                .setSourceId(UUID.randomUUID().toString())
                .setSubject(mallTodoDTO.getName())
                .setCreatorId(unionId)
                .setDescription(mallTodoDTO.getName())
                .setExecutorIds(java.util.Arrays.asList(unionId))
                .setParticipantIds(java.util.Arrays.asList(unionId))
                .setDetailUrl(detailUrl)
                .setContentFieldList(java.util.Arrays.asList(
                        contentFieldList
                ))
                .setIsOnlyShowExecutor(true)
                .setPriority(20)
                .setNotifyConfigs(notifyConfigs)
                .setBizCategoryId("123")
                .setActionList(java.util.Arrays.asList(
                        actionList
                ))
                .setTodoType("READ")
                .setRemindNotifyConfigs(remindNotifyConfigs);
        CreateTodoTaskResponse todoTaskWithOptions = null;
        try {
            com.aliyun.dingtalktodo_1_0.Client client = createClientV1();
            todoTaskWithOptions = client.createTodoTaskWithOptions(unionId, createTodoTaskRequest, createTodoTaskHeaders, new RuntimeOptions());
            if (todoTaskWithOptions != null) {
                DingTodoTask dingTodoTask = new DingTodoTask();
                dingTodoTask.setDingTodoId(todoTaskWithOptions.getBody().id);
                dingTodoTask.setStatus(StatusEnum.NORMAL.getCode());
                dingTodoTask.setMallId(mallId);
                dingTodoTask.setUnionId(unionId);
                dingTodoTaskDao.insert(dingTodoTask);
            }
        } catch (TeaException err) {
            if (!com.aliyun.teautil.Common.empty(err.code) && !com.aliyun.teautil.Common.empty(err.message)) {
                // err 中含有 code 和 message 属性，可帮助开发定位问题
            }

        } catch (Exception _err) {
            TeaException err = new TeaException(_err.getMessage(), _err);
            if (!com.aliyun.teautil.Common.empty(err.code) && !com.aliyun.teautil.Common.empty(err.message)) {
                // err 中含有 code 和 message 属性，可帮助开发定位问题
            }

        }
    }

    /**
     * 获取UnionId
     * @param userId
     * @param access_token
     * @return
     */
    public String getUnionId (String userId,String access_token) {
        OapiV2UserGetResponse userInfo = getUserInfo(userId, access_token);
        if (userInfo != null) {
            return userInfo.getResult().getUnionid();
        }
        return null;
    }

    /**
     * 完成钉钉待办任务
     * @param dingTodoId
     * @param access_token
     * @return
     */
    public boolean finishDingTalkTodo(String unionId,String dingTodoId, String access_token) {

        try {
            UpdateTodoTaskHeaders updateTodoTaskHeaders = new UpdateTodoTaskHeaders();
            updateTodoTaskHeaders.xAcsDingtalkAccessToken = access_token;
            UpdateTodoTaskRequest updateTodoTaskRequest = new UpdateTodoTaskRequest()
                    .setDone(true);
            try {
                com.aliyun.dingtalktodo_1_0.Client client = createClientV1();
                client.updateTodoTaskWithOptions(unionId, dingTodoId, updateTodoTaskRequest, updateTodoTaskHeaders, new RuntimeOptions());
                return true;
            } catch (TeaException err) {
                if (!com.aliyun.teautil.Common.empty(err.code) && !com.aliyun.teautil.Common.empty(err.message)) {
                    // err 中含有 code 和 message 属性，可帮助开发定位问题
                }

            } catch (Exception _err) {
                TeaException err = new TeaException(_err.getMessage(), _err);
                if (!com.aliyun.teautil.Common.empty(err.code) && !com.aliyun.teautil.Common.empty(err.message)) {
                    // err 中含有 code 和 message 属性，可帮助开发定位问题
                }

            }
        } catch (Exception e) {
            log.error("完成钉钉待办任务失败, dingTodoId: {}, error: {}", dingTodoId, e.getMessage(), e);
        }
        return false;
    }

    /**
     * 查询未完成的历史待办任务
     * @return
     */
    public List<DingTodoTask> getUnfinishedDingTodoTasks() {
        try {
            return dingTodoTaskDao.findListByIsDone(false);
        } catch (Exception e) {
            log.error("查询未完成的待办任务失败, error: {}", e.getMessage(), e);
        }
        return new ArrayList<>();
    }

    /**
     * 获取用户信息
     * @param userId
     * @param access_token
     * @return
     */
    private OapiV2UserGetResponse getUserInfo(String userId, String access_token) {
        try {
            DingTalkClient client = new DefaultDingTalkClient("https://oapi.dingtalk.com/topapi/v2/user/get");
            OapiV2UserGetRequest req = new OapiV2UserGetRequest();
            req.setUserid(userId);
            req.setLanguage("zh_CN");
            OapiV2UserGetResponse execute = client.execute(req, access_token);
            if (execute.isSuccess()) {
                return execute;
            }
            return null;
        } catch (ApiException e) {
            log.error(e.getErrMsg());
            return null;
        }
    }
}
