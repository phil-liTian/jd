package com.jd.mallcoo.task.core.service;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.pojo.taskz.HttpTimeOutRetryTask;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.SendCouponModel;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.SendCouponParam;
import com.jd.mallcoo.task.core.client.CouponApi;
import com.jd.mallcoo.task.core.repository.taskz.HttpTimeOutRetryTaskRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 超时重试service
 */
@Service
public class TimeOutRetryService {

    /**
     * 任务最大执行次数
     */
    public static final int MAX_COUNT = 5;

    /**
     * 每次最大处理的任务量
     */
    public static final int LIMIT = 20;

    @Autowired
    private HttpTimeOutRetryTaskRepository httpTimeOutRetryTaskRepo;


    @Autowired
    private CouponApi couponApi;

    /**
     * 开始任务
     *
     * @return
     */
    public void start() {
        for (int i = 0; i < LIMIT; i++) {
            boolean next = retry();
            if (!next) {
                break;
            }
        }
    }

    public boolean retry() {
        //获取一条待处理任务
        HttpTimeOutRetryTask task = httpTimeOutRetryTaskRepo.getWait(MAX_COUNT);
        if (task == null) {
            return false;
        }

        handleTask(task);

        return true;
    }

    /**
     * 处理任务
     *
     * @param task
     */
    private void handleTask(HttpTimeOutRetryTask task) {
        //调用卡券的发券接口
        SendCouponParam request = null;
        try {
            ObjectMapper objectMapper = new ObjectMapper();
            request = objectMapper.readValue(task.getRequest(), SendCouponParam.class);
        } catch (Exception e) {
            task.setResponse("反序列化请求参数失败: " + e.toString());
            httpTimeOutRetryTaskRepo.finish(task);
            return;
        }

        APIResponse<List<SendCouponModel>> response = null;
        try {
            response = couponApi.sendCoupon(request);
        } catch (Exception ex) {
            task.setResponse(ex.toString());
        }

        //发券结果处理
        handleResponse(task, response);
    }

    /**
     * 发券接口返回结果处理
     *
     * @param task
     * @param response
     * @return
     */
    private void handleResponse(HttpTimeOutRetryTask task, APIResponse<List<SendCouponModel>> response) {
        if (response == null) {
            //失败
            httpTimeOutRetryTaskRepo.finish(task);
            return;
        }

        try {
            ObjectMapper objectMapper = new ObjectMapper();
            task.setResponse(objectMapper.writeValueAsString(response));
        } catch (Exception e) {
            task.setResponse("序列化响应失败: " + e.toString());
        }

        if (response.getData() == null || response.getData().isEmpty()) {
            //失败
            httpTimeOutRetryTaskRepo.finish(task);
            return;
        }

        task.setFinished(true);
        for (SendCouponModel sendModel : response.getData()) {
            //只要不是明确成功的，都可以去重试
            if (sendModel.getCode() != APIClientCode.Success.getCode() && sendModel.getCode() != APIClientCode.CouponReceive.getCode()) {
                task.setFinished(false);
                break;
            }
        }

        httpTimeOutRetryTaskRepo.finish(task);
    }
}