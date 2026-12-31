package com.jd.mallcoo.open.api.web.controllers.groupon;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.groupon.model.GrouponCategoryModel;
import com.jd.mallcoo.open.api.web.model.groupon.model.GrouponDetailModel;
import com.jd.mallcoo.open.api.web.model.groupon.model.GrouponModel;
import com.jd.mallcoo.open.api.web.model.groupon.param.AddTuanChanceParam;
import com.jd.mallcoo.open.api.web.model.groupon.param.GrouponDetailParam;
import com.jd.mallcoo.open.api.web.model.groupon.param.GrouponParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.groupon.GrouponService;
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
 * 团购
 * 作者：景江涛
 * 创建时间：2018/3/27 13:39:28
 */
@Slf4j
@RestController
@RequestMapping("/Groupon/V1")
@Api(tags = "团购接口")
public class GrouponController extends BaseController {

    @Autowired
    private OAuthServiceV2 oauthService;

    @Autowired
    private UserService userService;

    @Autowired
    private GrouponService grouponService;

    /**
     * 获取团购分类列表
     * 单日300
     * @return 团购分类列表
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetCategoryList")
    @ApiOperation(value = "获取团购分类列表", notes = "获取团购分类列表，单日300次调用")
    public APIResponse<List<GrouponCategoryModel>> getCategoryList() {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.ERROR);
        }

        return grouponService.getCategoryList(basicInfo.getMallID());
    }

    /**
     * 获取团购列表
     * @param request 请求参数
     * @return 团购列表
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetList")
    @ApiOperation(value = "获取团购列表", notes = "获取团购列表")
    public APIResponse<List<GrouponModel>> getList(@RequestBody GrouponParam request) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.ERROR);
        }

        GrouponService.GrouponParam serviceParam = new GrouponService.GrouponParam();
        serviceParam.setCategoryID(request.getCategoryID());
        serviceParam.setPageIndex(request.getPageIndex());
        serviceParam.setPageSize(request.getPageSize());
        serviceParam.setTuanType(request.getTuanType());

        return grouponService.getList(serviceParam, basicInfo.getMallID());
    }

    /**
     * 获取团购详情
     * @param request 请求参数
     * @return 团购详情
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetDetail")
    @ApiOperation(value = "获取团购详情", notes = "获取团购详情")
    public APIResponse<GrouponDetailModel> getDetail(@RequestBody GrouponDetailParam request) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.ERROR);
        }

        GrouponService.GrouponDetailParam serviceParam = new GrouponService.GrouponDetailParam();
        serviceParam.setGrouponID(request.getGrouponID());

        return grouponService.getDetail(serviceParam, basicInfo.getMallID());
    }

    /**
     * 增加用户团购机会
     * @param request 请求参数
     * @return 结果
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/AddTuanChance")
    @ApiOperation(value = "增加用户团购机会", notes = "增加用户团购机会")
    public APIResponse<Void> addTuanChance(@RequestBody AddTuanChanceParam request) {
        // 参数验证
        if (StringUtils.isAllBlank(request.getMobile(), request.getMallCardNo(),
                request.getOpenUserID(), request.getRefID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }
        if (request.getActivityID() == null || request.getActivityID() <= 0 ||
                request.getCount() == null || request.getCount() <= 0 ||
                StringUtils.isBlank(request.getBusinessOrderID())) {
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

        GrouponService.AddTuanChanceParam serviceParam = new GrouponService.AddTuanChanceParam();
        serviceParam.setActivityID(request.getActivityID());
        serviceParam.setBusinessOrderID(request.getBusinessOrderID());
        serviceParam.setCount(request.getCount());

        return grouponService.addTuanChance(serviceParam, userID, basicInfo.getMallID());
    }
}
