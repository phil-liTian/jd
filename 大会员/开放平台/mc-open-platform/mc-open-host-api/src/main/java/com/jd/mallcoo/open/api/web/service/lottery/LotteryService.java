package com.jd.mallcoo.open.api.web.service.lottery;

import com.jd.mallcoo.open.api.web.client.lottery.LotteryApiClient;
import com.jd.mallcoo.open.api.web.client.lottery.request.AddUserChanceRequest;
import com.jd.mallcoo.open.api.web.client.lottery.request.GetUserChanceRequest;
import com.jd.mallcoo.open.api.web.client.lottery.request.ReduceUserChanceRequest;
import com.jd.mallcoo.open.api.web.client.lottery.response.ChanceType;
import com.jd.mallcoo.open.api.web.client.lottery.response.GetUserChanceModel;
import com.jd.mallcoo.open.api.web.client.user.UserApi;
import com.jd.mallcoo.open.api.web.client.user.request.GetUserBatchModel;
import com.jd.mallcoo.open.api.web.client.user.request.GetUserBatchRequest;
import com.jd.mallcoo.open.api.web.client.user.response.UserBatchCModel;
import com.jd.mallcoo.open.api.web.client.user.response.UserBatchModel;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.lottery.AddChanceParam;
import com.jd.mallcoo.open.api.web.model.lottery.GetUserChanceParam;
import com.jd.mallcoo.open.api.web.model.lottery.ReduceUserChanceParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.util.Collections;

/**
 * 抽奖服务
 * 对应C#: Mc.OpenPlatform.ClientApp.Service.Lottery.LotteryService
 */
@Slf4j
@Service
public class LotteryService {

    @Autowired
    private LotteryApiClient lotteryApiClient;

    @Autowired
    private UserApi userApiClient;

    /**
     * 新增用户抽奖机会
     * 单日900次
     *
     * @param mallID 商场ID
     * @param param  添加机会参数
     * @return APIResponse
     */
    public APIResponse<Void> addChance(Long mallID, AddChanceParam param) {
        APIResponse<Void> result = new APIResponse<>();
        result.setCode(ClientCode.SUCCESS.getCode());
        result.setMessage(ClientCode.SUCCESS.getDescription());

        // 参数验证
        if (!StringUtils.hasText(param.getMobile()) || param.getBiID() == null || param.getBiID() <= 0
                || param.getCount() == null || param.getCount() <= 0) {
            return ResponseBuilder.create(ClientCode.LOTTERY_PARAM_ERROR, (Void) null);
        }

        try {
            // 根据手机号获取用户信息
            Long userID = getUserIDByMobile(mallID, param.getMobile());
            if (userID == null || userID <= 0) {
                return ResponseBuilder.create(ClientCode.USER_IS_NULL, (Void) null);
            }

            // 调用抽奖服务API
            AddUserChanceRequest request = new AddUserChanceRequest();
            request.setMallID(mallID);
            request.setBiID(param.getBiID());
            request.setCount(param.getCount());
            request.setChanceType(ChanceType.LARGESS_BY_API); // 接口调用赠送
            request.setUserID(userID);

            lotteryApiClient.addUserChance(request);
            return result;
        } catch (Exception ex) {
            log.error("新增用户抽奖机会失败: mallID={}, mobile={}", mallID, param.getMobile(), ex);
            result.setCode(ClientCode.FAIL.getCode());
            result.setMessage(ex.getMessage());
            return result;
        }
    }

    /**
     * 扣减用户抽奖机会
     * 单日5000次
     *
     * @param mallID 商场ID
     * @param param  扣减机会参数
     * @return APIResponse
     */
    public APIResponse<Void> reduceChance(Long mallID, ReduceUserChanceParam param) {
        APIResponse<Void> result = new APIResponse<>();
        result.setCode(ClientCode.SUCCESS.getCode());
        result.setMessage(ClientCode.SUCCESS.getDescription());

        // 参数验证
        if (!StringUtils.hasText(param.getMobile()) || param.getBiID() == null || param.getBiID() <= 0
                || param.getCount() == null || param.getCount() <= 0) {
            return ResponseBuilder.create(ClientCode.LOTTERY_PARAM_ERROR, (Void) null);
        }

        try {
            // 根据手机号获取用户信息
            Long userID = getUserIDByMobile(mallID, param.getMobile());
            if (userID == null || userID <= 0) {
                return ResponseBuilder.create(ClientCode.USER_IS_NULL, (Void) null);
            }

            // 调用抽奖服务API
            ReduceUserChanceRequest request = new ReduceUserChanceRequest();
            request.setMallID(mallID);
            request.setBiID(param.getBiID());
            request.setCount(param.getCount());
            request.setUserID(userID);

            lotteryApiClient.reduceUserChance(request);
            return result;
        } catch (Exception ex) {
            log.error("扣减用户抽奖机会失败: mallID={}, mobile={}", mallID, param.getMobile(), ex);
            result.setCode(ClientCode.FAIL.getCode());
            result.setMessage(ex.getMessage());
            return result;
        }
    }

    /**
     * 查询用户抽奖机会
     * 单日15000次
     *
     * @param mallID 商场ID
     * @param param  查询参数
     * @return APIResponse with GetUserChanceModel
     */
    public APIResponse<GetUserChanceModel> getChance(Long mallID, GetUserChanceParam param) {
        APIResponse<GetUserChanceModel> result = new APIResponse<>();
        result.setCode(ClientCode.SUCCESS.getCode());
        result.setMessage(ClientCode.SUCCESS.getDescription());

        // 参数验证
        if (!StringUtils.hasText(param.getMobile()) || param.getBiID() == null || param.getBiID() <= 0) {
            return ResponseBuilder.create(ClientCode.LOTTERY_PARAM_ERROR, (GetUserChanceModel) null);
        }

        try {
            // 根据手机号获取用户信息
            Long userID = getUserIDByMobile(mallID, param.getMobile());
            if (userID == null || userID <= 0) {
                return ResponseBuilder.create(ClientCode.USER_IS_NULL, (GetUserChanceModel) null);
            }

            // 调用抽奖服务API
            GetUserChanceRequest request = new GetUserChanceRequest();
            request.setMallID(mallID);
            request.setBiID(param.getBiID());
            request.setUserID(userID);

            GetUserChanceModel response = lotteryApiClient.getUserChance(request);
            result.setData(response);

            return result;
        } catch (Exception ex) {
            log.error("查询用户抽奖机会失败: mallID={}, mobile={}", mallID, param.getMobile(), ex);
            result.setCode(ClientCode.FAIL.getCode());
            result.setMessage(ex.getMessage());
            return result;
        }
    }

    // ========== 私有辅助方法 ==========

    /**
     * 根据手机号获取用户ID
     * 对应C#: userService.GetUser(mallID, 2, mobile) - 参数2表示通过手机号查询
     */
    private Long getUserIDByMobile(Long mallID, String mobile) {
        try {
            GetUserBatchModel batchModel = new GetUserBatchModel();
            batchModel.setMallID(mallID);
            batchModel.setParaType(2); // 2表示通过手机号查询
            batchModel.setParaValue(mobile);
            batchModel.setRefID(mobile);

            GetUserBatchRequest request = new GetUserBatchRequest();
            request.setGetList(Collections.singletonList(batchModel));

            com.jd.mallcoo.rpc.rest.entity.ResultVO<UserBatchModel> response = userApiClient.getUserBatch(request);
            if (response == null || response.code != 1 || response.data == null) {
                return null;
            }

            UserBatchModel data = response.data;
            if (data.getUserBatchDic() != null && data.getUserBatchDic().containsKey(mobile)) {
                UserBatchCModel user = data.getUserBatchDic().get(mobile);
                return user.getUserID();
            }

            return null;
        } catch (Exception ex) {
            log.error("根据手机号获取用户ID失败: mallID={}, mobile={}", mallID, mobile, ex);
            return null;
        }
    }
}