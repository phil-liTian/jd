package com.jd.mallcoo.open.core.mongo.open.service;


import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.mallservice.contract.client.MallServiceClient;
import com.jd.mallcoo.mallservice.contract.service.GetMallSimListRequest;
import com.jd.mallcoo.mallservice.contract.service.dto.MallSimDTO;
import com.jd.mallcoo.open.common.utils.DateUtil;
import com.jd.mallcoo.open.common.utils.JsonConvert;
import com.jd.mallcoo.open.contract.openapi.AddNotifyRequest;
import com.jd.mallcoo.open.contract.openapi.res.entity.OpenApiResponse;
import com.jd.mallcoo.open.contract.proxy.client.NotifyClient;
import com.jd.mallcoo.open.contract.proxy.request.ReactionRequest;
import com.jd.mallcoo.open.contract.proxy.response.ReactionResponse;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiReaction;
import com.jd.mallcoo.open.model.mongo.open.entity.App;
import com.jd.mallcoo.open.model.mongo.open.entity.AppNotify;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 通知服务
 * <p>
 * 通知基本流程
 * 1、业务系统调用开放平台接口，开放平台记录相关信息并写入Mongo待处理队列
 * 2、队列Worker到期领取通知记录
 * 3、Worker实际触发通知，开放平台最后调用第三方
 *
 * @author zhangzhiheng19
 */
@Service
public class NotifyService extends BaseNoticeService {

    @Autowired
    private NotifyClient notifyClient;

    @Autowired
    private ApiNotifyService apiNotifyService;

    @Autowired
    private MallServiceClient mallServiceClient;

    /**
     * 调用方为业务系统
     * 业务系统主动发起通知，开放平台将通知信息写入Mongo待处理队列
     */
    public OpenApiResponse addQueue(AddNotifyRequest request) {

        if (request.getMallIdList() == null) {
            request.setMallIdList(new ArrayList<>());
        }
        // 查询商场信息
        GetMallSimListRequest mallSimListRequest = new GetMallSimListRequest();
        mallSimListRequest.setMallIdList(request.getMallIdList());
        var result = mallServiceClient.getMallSimList(mallSimListRequest);
        if (result.code != 1 || result.data == null || result.data.bizCode != 1) {
            return OpenApiResponse.Create(BizCodeEnum.GET_MALL_INFO_ERROR);
        }

        var mallList = result.data.data;
        if (CollectionUtils.isEmpty(mallList)) {
            return OpenApiResponse.Create(BizCodeEnum.GET_MALL_INFO_ERROR);
        }

        // 项目对应的集团id列表
        var groupIdList = mallList.stream().map(MallSimDTO::getGroupID).collect(Collectors.toList());

        // 查询通知业务配置信息
        var apiNotify = apiNotifyService.getApiNotify(request.getNotifyCode());
        if (apiNotify == null) {
            return OpenApiResponse.Create(BizCodeEnum.API_NOTIFY_NOT_FOUND);
        }

        // 查询订阅了此通知的应用关联关系
        var appNotifyList = appService.getAppNotifyList(apiNotify.getId(), 1);
        if (CollectionUtils.isEmpty(appNotifyList)) {
            logger.info(BizCodeEnum.APP_NOTIFY_RELATION_EMPTY.getDesc());
            return OpenApiResponse.Success(Boolean.TRUE);
        }

        // 查询应用列表
        var appIdList = appNotifyList.stream().map(AppNotify::getAppId).collect(Collectors.toList());

        appIdList.retainAll(request.getAppIdList());
        var appList = appService.getAppList(appIdList);
        if (CollectionUtils.isEmpty(appList)) {
            logger.info(BizCodeEnum.APP_NOTIFY_RELATION_EMPTY.getDesc());
            return OpenApiResponse.Success(Boolean.TRUE);
        }

        // 成功添加的通知
        int addedCount = 0;

        // 权限控制，根据筛选出的应用去匹配项目和集团
        for (App app : appList) {
            boolean flag = false;
            // 应用类型：1集团 2项目 3平台
            if (app.getOrgType() == 1) {
                if (CollectionUtils.isEmpty(app.getMallIdList())) {
                    flag = groupIdList.contains(app.getMallGroupId());
                } else {
                    // 判断是否有交集
                    flag = Collections.disjoint(app.getMallIdList(), request.getMallIdList());
                }
            } else if (app.getOrgType() == 2) {
                flag = request.getMallIdList().contains(app.getMallId());
            } else if (app.getOrgType() == 3) {
                // 判断是否有交集
//                flag = Collections.disjoint(app.getMallIdList(), request.getMallIdList());
                flag = true;
            }

            if (flag) {
                var appNotify = appNotifyList.stream().filter(t -> t.getAppId().equals(app.getId()))
                        .findFirst().orElse(null);

                if (appNotify != null) {
                    addedCount = addedCount + 1;
                    doAddQueue(app, appNotify.getNotifyUrl(), request);
                }
            }
        }

        // 没有应用符合条件
        if (addedCount < 1) {
            logger.info("no app match condition");
        }

        return OpenApiResponse.Success(Boolean.TRUE);
    }

    /**
     * 写入队列
     */
    private void doAddQueue(App app, String callbackUrl, AddNotifyRequest request) {

        // 记录信息
        var uniqueId = generateUniqueId();
        var apiReaction = new ApiReaction();
        apiReaction.setUniqueId(uniqueId);
        apiReaction.setTraceId(getTraceId());
        apiReaction.setType(1);
        apiReaction.setAppId(app.getId());
        apiReaction.setMallId(app.getMallId());
        apiReaction.setGroupId(app.getMallGroupId());
        apiReaction.setCallbackUrl(callbackUrl);
        apiReaction.setBizCallbackUrl(request.getUrl());
        apiReaction.setSourceSystem(request.getSourceSystem());
        apiReaction.setRequestJson(request.getBizData());
        apiReaction.setPriority(request.getPriority());
        apiReaction.setNotifyCode(request.getNotifyCode());
        apiReaction.setSource(app.getSource());

        // Mongo表即队列，入库时直接置为待处理
        apiReaction.setStatus(0);
        apiReaction.setNextRunTime(LocalDateTime.now());
        apiReaction.setRetryCount(0);
        apiReaction.setLastProcessTime(null);
        apiReaction = apiReactionRepository.addApiReaction(apiReaction);
        logger.info("写入Mongo通知队列成功,id:{}", apiReaction.getId());
    }

    /**
     * 请求第三方之前的准备工作，包括对数据进行加密和签名
     *
     * @param apiReaction
     */
    @Override
    protected BizResult<ReactionRequest> prepare(ApiReaction apiReaction) {

        var now = LocalDateTime.now();
        var reactionRequest = new ReactionRequest();
        reactionRequest.setId(apiReaction.getUniqueId());
        reactionRequest.setRequestTime(DateUtil.dateTimeToStr(now, DateUtil.STD_TIMESTAMP));

        // 对消息体进行加密
        var encryptBizResult = encrypt(apiReaction, reactionRequest);
        if (encryptBizResult.bizCode != 1) {
            return encryptBizResult;
        }

        // 生成签名
        var signBizResult = generateSign(apiReaction, reactionRequest, now);
        if (signBizResult.bizCode != 1) {
            return signBizResult;
        }

        return BizResultBuilder.Success(reactionRequest);
    }

    /**
     * 实际发起回调或通知
     *
     * @param apiReaction
     * @return
     */
    @Override
    protected ReactionResponse doSubmit(ApiReaction apiReaction, ReactionRequest reactionRequest) {
        var url = StringUtils.hasLength(apiReaction.getBizCallbackUrl()) ? apiReaction.getBizCallbackUrl() : apiReaction.getCallbackUrl();
        if (apiReaction.getSource() == 1) {
            var result = notifyClient.mallcubeNotify(url, JsonConvert.toBean(apiReaction.getRequestJson(), Map.class));
            if (result.getResultCode() == 0) {
                return new ReactionResponse(1, "SUCCESS");
            } else {
                return new ReactionResponse(result.getResultCode() == 1 ? -1 : result.getResultCode(), result.getResultMsg());
            }
        }
        return notifyClient.notify(url, reactionRequest);
    }
}
