package com.jd.mallcoo.open.api.web.service.customization;

import com.jd.mallcoo.open.api.web.client.user.response.UserBatchCModel;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.customization.user.GetUserByOpenUserIDModel;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.user.UserService;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 平安付用户信息服务
 */
@Slf4j
@Service
public class PingAnFuService {

    @Autowired
    private UserService userService;

    /**
     * 通过用户ID获取用户信息
     *
     * @param mallID     商场ID
     * @param openUserID 开放平台用户ID
     * @return 用户信息
     */
    public APIResponse<GetUserByOpenUserIDModel> getUserByOpenUserID(Long mallID, String openUserID) {
        try {
            // 1. 查询用户是否存在
            UserBatchCModel user = userService.getUser(mallID, 1, openUserID);
            if (user == null) {
                return ResponseBuilder.create(ClientCode.USER_IS_NULL);
            }

            // 2. 构建返回结果
            GetUserByOpenUserIDModel model = new GetUserByOpenUserIDModel();
            // TODO: 获取用户平安付长Token
            // 对应C#代码: var userConnectResponse = await userConnectService.getRefreshToken(basicInfo.getMallID(), openUser.getUserID());
            // model.setToken(userConnectResponse.getData().getToken());
            // model.setMid(userConnectResponse.getData().getMid());

            // 目前暂返回空token/mid，后续需要实现userConnectService
            model.setToken("");
            model.setMid("");

            return ResponseBuilder.create(ClientCode.SUCCESS, model);

        } catch (Exception ex) {
            log.error("PingAnFuService.getUserByOpenUserID error: mallID={}, openUserID={}", mallID, openUserID, ex);
            return ResponseBuilder.create(ClientCode.ERROR, (GetUserByOpenUserIDModel) null, "查询失败: " + ex.getMessage());
        }
    }
}
