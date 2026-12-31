package com.jd.mallcoo.open.api.web.controllers.customization.user.v1;

import com.jd.mallcoo.open.api.web.client.user.UserApiClient;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.client.user.request.GetUserForOpenRequest;
import com.jd.mallcoo.open.api.web.client.user.response.SyncState;
import com.jd.mallcoo.open.api.web.client.user.response.UserBatchCModel;
import com.jd.mallcoo.open.api.web.client.user.response.UserCModelForOpen;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.customization.user.GetMemberCardByMobileModel;
import com.jd.mallcoo.open.api.web.model.customization.user.GetMemberCardByMobileParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.user.UserService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 基础用户信息接口
 */
@Api(tags = "基础用户信息接口")
@RestController
@RequestMapping("Customization/User/MemberInfo/V1")
public class MemberInfoController extends BaseController {

    @Autowired
    private UserService userService;

    @Autowired
    private UserApiClient userApiClient;

    /**
     * 通过手机号获取会员信息接口
     *
     * @param param 请求参数
     * @return 会员卡信息
     */
    @ApiOperation("通过手机号获取会员信息")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByMobile")
    public APIResponse<GetMemberCardByMobileModel> getMemberCardByMobile(@RequestBody GetMemberCardByMobileParam param) {

        if (param == null || param.getMobile() == null || param.getMobile().trim().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        try {
            // 获取用户信息
            UserBatchCModel user = userService.getUser(basicInfo.getMallID(), 2, param.getMobile());
            if (user == null) {
                return ResponseBuilder.create(ClientCode.USER_IS_NULL);
            }

            // 获取用户详细信息
            GetUserForOpenRequest request = new GetUserForOpenRequest();
            request.setMallID(basicInfo.getMallID());
            request.setUid(user.getUserID());

            UserCModelForOpen resUser = userApiClient.getUserForOpen(request);
            if (resUser == null) {
                return ResponseBuilder.create(ClientCode.USER_IS_NULL);
            }

            // 处理异步开卡状态
            SyncState syncState = SyncState.fromValue(resUser.getSyncState());
            if (syncState != null) {
                switch (syncState) {
                    case FAIL:
                        return ResponseBuilder.create(ClientCode.USER_UPGRADE_FAIL);
                    case NOT_EXIS:
                        return ResponseBuilder.create(ClientCode.NOT_MEMBER);
                    case PROCESSING:
                        return ResponseBuilder.create(ClientCode.USER_IN_THE_UPGRADE);
                }
            }

            // 构建返回数据
            GetMemberCardByMobileModel model = new GetMemberCardByMobileModel();
            model.setMallCardName(resUser.getCardTitle());
            model.setMallCardTypeID(resUser.getCardTypeID());

            return ResponseBuilder.create(ClientCode.SUCCESS, model);

        } catch (Exception e) {
            logger.error("获取会员信息失败: mobile={}, error={}", param.getMobile(), e.getMessage(), e);
            return ResponseBuilder.create(ClientCode.ERROR, null, "获取失败: " + e.getMessage());
        }
    }
}
