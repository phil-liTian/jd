package com.jd.mallcoo.open.api.web.client.lottery;

import com.jd.mallcoo.open.api.web.client.lottery.request.AddUserChanceRequest;
import com.jd.mallcoo.open.api.web.client.lottery.request.GetUserChanceRequest;
import com.jd.mallcoo.open.api.web.client.lottery.request.ReduceUserChanceRequest;
import com.jd.mallcoo.open.api.web.client.lottery.response.GetUserChanceModel;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.util.function.Supplier;

/**
 * 抽奖服务API客户端封装
 */
@Component
public class LotteryApiClient {

    private static final Logger logger = LoggerFactory.getLogger(LotteryApiClient.class);

    @Resource
    private LotteryApi lotteryApi;

    private <T> T execute(String methodName, Supplier<ResultVO<T>> supplier) {
        try {
            ResultVO<T> result = supplier.get();
            if (result != null && result.data != null) {
                return result.data;
            } else {
                logger.info("{} failed", methodName);
                return null;
            }
        } catch (Exception e) {
            logger.error("{} exception", methodName, e);
            return null;
        }
    }

    public Void addUserChance(AddUserChanceRequest request) {
        return execute("addUserChance", () -> lotteryApi.addUserChance(request));
    }

    public Void reduceUserChance(ReduceUserChanceRequest request) {
        return execute("reduceUserChance", () -> lotteryApi.reduceUserChance(request));
    }

    public GetUserChanceModel getUserChance(GetUserChanceRequest request) {
        return execute("getUserChance", () -> lotteryApi.getUserChance(request));
    }
}