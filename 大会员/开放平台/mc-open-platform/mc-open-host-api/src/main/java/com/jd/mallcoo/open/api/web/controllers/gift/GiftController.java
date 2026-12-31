package com.jd.mallcoo.open.api.web.controllers.gift;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.gift.model.GiftCategoryModel;
import com.jd.mallcoo.open.api.web.model.gift.model.GiftDetailModel;
import com.jd.mallcoo.open.api.web.model.gift.model.GiftModel;
import com.jd.mallcoo.open.api.web.model.gift.param.AddGiftBagChanceParam;
import com.jd.mallcoo.open.api.web.model.gift.param.GetGiftListParam;
import com.jd.mallcoo.open.api.web.model.gift.param.GetGiftParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.gift.GiftService;
import com.jd.mallcoo.open.api.web.service.oauth.OAuthServiceV2;
import com.jd.mallcoo.open.api.web.service.user.UserService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * 礼品接口
 */
@Slf4j
@RestController
@RequestMapping("/Gift/V1")
@Api(tags = "礼品接口")
public class GiftController extends BaseController {

    @Autowired
    private GiftService giftService;

    @Autowired
    private OAuthServiceV2 oauthService;

    @Autowired
    private UserService userService;

    /**
     * 获取礼品分类列表
     * @return 礼品分类列表
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetCategoryList")
    @ApiOperation(value = "获取礼品分类列表", notes = "获取礼品分类列表")
    public APIResponse<List<GiftCategoryModel>> getCategoryList() {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return giftService.getGiftCategoryList(basicInfo.getMallID()).join();
    }

    /**
     * 获取礼品列表
     * @param param 参数
     * @return 礼品列表
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetList")
    @ApiOperation(value = "获取礼品列表", notes = "获取礼品列表")
    public APIResponse<List<GiftModel>> getList(@RequestBody GetGiftListParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return giftService.getGiftList(basicInfo.getMallID(), param.getGiftCategoryID(),
                param.getPageIndex(), param.getPageSize()).join();
    }

    /**
     * 获取礼品详情
     * @param param 参数
     * @return 礼品详情
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetDetail")
    @ApiOperation(value = "获取礼品详情", notes = "获取礼品详情")
    public APIResponse<GiftDetailModel> getDetail(@RequestBody GetGiftParam param) {
        if (param == null || param.getGiftID() == null || param.getGiftID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return giftService.getGift(param.getGiftID(), basicInfo.getMallID()).join();
    }

    /**
     * 新增大礼包机会
     * @param request 请求参数
     * @return 结果
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/AddGiftBagChance")
    @ApiOperation(value = "新增大礼包机会", notes = "新增大礼包机会")
    public APIResponse<Void> addGiftBagChance(@RequestBody AddGiftBagChanceParam request) {
        // 参数验证
        if (StringUtils.isAllBlank(request.getMobile(), request.getMallCardNo(),
                request.getOpenUserID(), request.getRefID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }
        if (request.getPackageRuleID() == null || request.getPackageRuleID() <= 0 ||
                request.getCount() == null || request.getCount() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.ERROR);
        }

        // 查找用户ID
        Long userID = 0L;

        if (StringUtils.isNotBlank(request.getOpenUserID())) {
            // 通过OpenUserID查询用户
            var ou = oauthService.getOpenUserByOpenUserID(request.getOpenUserID()).join();
            if (ou != null && ou.getUserID() != null && ou.getUserID() > 0) {
                userID = ou.getUserID();
            }
        }

        if (userID <= 0) {
            // 通过其他方式查询用户
            if (StringUtils.isNotBlank(request.getMobile())) {
                var user = userService.getUser(basicInfo.getMallID(), 2, request.getMobile());
                if (user != null && user.getUserID() != null && user.getUserID() > 0) {
                    userID = user.getUserID();
                }
            } else if (StringUtils.isNotBlank(request.getMallCardNo())) {
                var user = userService.getUser(basicInfo.getMallID(), 3, request.getMallCardNo());
                if (user != null && user.getUserID() != null && user.getUserID() > 0) {
                    userID = user.getUserID();
                }
            } else if (StringUtils.isNotBlank(request.getRefID())) {
                var user = userService.getUser(basicInfo.getMallID(), 4, request.getRefID());
                if (user != null && user.getUserID() != null && user.getUserID() > 0) {
                    userID = user.getUserID();
                }
            }
        }

        if (userID <= 0) {
            return ResponseBuilder.create(ClientCode.DATA_IS_NULL,
                    ClientCode.DATA_IS_NULL.getDescription() + "，用户数据不存在");
        }

        return giftService.addGiftBagChance(userID, request.getCount(),
                request.getPackageRuleID(), basicInfo.getMallID()).join();
    }
}
