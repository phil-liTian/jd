package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.common.enums.DataSource;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.request.agreement.*;
import com.jd.mallcoo.mp.host.mp.contract.response.agreement.*;
import com.jd.mallcoo.mp.host.mp.service.AgreementService;
import com.jd.mallcoo.mp.mp.contract.dto.AgreementConfirmViewModel;
import com.jd.mallcoo.mp.mp.contract.dto.CustomAgreementViewModel;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.agreement.DataSourceEnumVO;
import com.jd.mallcoo.mp.mp.contract.response.agreement.PrivacyAgreementAuthHistoryDto;
import com.jd.mallcoo.mp.mp.contract.response.agreement.UserAgreementDto;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 协议管理 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.AgreementController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Agreement/")
@Tag(name = "协议管理")
public class AgreementController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(AgreementController.class);

    @Autowired
    private AgreementService agreementService;

    /**
     * 用户协议管理
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("UserAgreementConfig")
    @Operation(summary = "用户协议管理")
    @CheckPermission(Permission.USER_AGREEMENT_CONFIG)
    public ApiResponse<UserAgreementConfigResponse> userAgreementConfig(UserAgreementConfigRequest request) {
        try {
            UserAgreementConfigResponse response = agreementService.getUserAgreementConfig(request.getMallId());
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取用户协议管理数据失败", ex);
            return ApiResponse.fail("获取用户协议管理数据失败: " + ex.getMessage());
        }
    }

    /**
     * 用户协议列表
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("UserAgreementListView")
    @Operation(summary = "用户协议列表")
    @CheckPermission(Permission.USER_AGREEMENT_CONFIG)
    public ApiResponse<Pager<UserAgreementDto>> userAgreementListView(@ModelAttribute UserAgreementListViewRequest request) {
        try {
            Pager<UserAgreementDto> pager = agreementService.getUserAgreementListView(request);
            return ApiResponse.success(pager);
        } catch (Exception ex) {
            logger.error("获取用户协议列表失败", ex);
            return ApiResponse.fail("获取用户协议列表失败: " + ex.getMessage());
        }
    }

    /**
     * 保存用户协议配置
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("DoUserAgreementConfigSave")
    @Operation(summary = "保存用户协议配置")
    @CheckPermission(Permission.USER_AGREEMENT_CONFIG)
    public ApiResponse<Boolean> doUserAgreementConfigSave(@RequestBody DoUserAgreementConfigSaveRequest request) {
        try {
            if (request == null) {
                return ApiResponse.fail("数据错误，请重试");
            }

            agreementService.saveAgreementConfig(
                    request.getId(), request.getMallId(), request.getIsOpenUserAgreement(),
                    request.getIsUseGroupUserAgreement(), getCurrentUserId(), getCurrentUserName());

            return ApiResponse.success(true);
        } catch (IllegalArgumentException e) {
            return ApiResponse.fail(e.getMessage());
        } catch (Exception ex) {
            logger.error("保存用户协议配置失败", ex);
            return ApiResponse.fail("保存用户协议配置失败: " + ex.getMessage());
        }
    }

    /**
     * 保存用户协议
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("DoUserAgreementSave")
    @Operation(summary = "保存用户协议")
    @CheckPermission(Permission.USER_AGREEMENT_CONFIG)
    public ApiResponse<Boolean> doUserAgreementSave(@RequestBody DoUserAgreementSaveRequest request) {
        try {
            if (request == null) {
                return ApiResponse.fail("数据错误，请重试");
            }

            agreementService.saveAgreement(request, getCurrentUserId(), getCurrentUserName());
            return ApiResponse.success(true);
        } catch (IllegalArgumentException e) {
            return ApiResponse.fail(e.getMessage());
        } catch (Exception ex) {
            logger.error("保存用户协议失败", ex);
            return ApiResponse.fail("保存用户协议失败: " + ex.getMessage());
        }
    }

    /**
     * 协议确认列表
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("AgreementConfirmList")
    @Operation(summary = "协议确认列表")
    @CheckPermission(Permission.AGREEMENT_CONFIRM_LIST)
    public ApiResponse<AgreementConfirmListResponse> agreementConfirmList(@ModelAttribute AgreementConfirmListRequest request) {
        AgreementConfirmListResponse response = new AgreementConfirmListResponse();
        response.setMallId(request.getMallId());
        return ApiResponse.success(response);
    }

    /**
     * 协议确认列表视图
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("AgreementConfirmListView")
    @Operation(summary = "协议确认列表视图")
    @CheckPermission(Permission.AGREEMENT_CONFIRM_LIST)
    public ApiResponse<Pager<AgreementConfirmViewModel>> agreementConfirmListView(@ModelAttribute AgreementConfirmListViewRequest request) {
        try {
            Pager<AgreementConfirmViewModel> pager = agreementService.getConfirmList(
                    request.getMallId(), request.getUserID(), request.getUserAgreementID(),
                    request.getPageIndex(), request.getPageSize());
            return ApiResponse.success(pager);
        } catch (Exception ex) {
            logger.error("获取协议确认列表失败", ex);
            return ApiResponse.fail("获取协议确认列表失败: " + ex.getMessage());
        }
    }

    /**
     * 获取集团用户协议配置
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @GetMapping("GetGroupUserAgreementConfig")
    @Operation(summary = "获取集团用户协议配置")
    public ApiResponse<GroupUserAgreementConfigResponse> getGroupUserAgreementConfig(@ModelAttribute GetGroupUserAgreementConfigRequest request) {
        try {
            UserAgreementDto userAgreementDto = agreementService.getGroupUserAgreementConfig(request.getMallID());
            GroupUserAgreementConfigResponse response = new GroupUserAgreementConfigResponse();
            response.setUserAgreement(userAgreementDto);
            return ApiResponse.success(response);
        } catch (IllegalArgumentException e) {
            return ApiResponse.fail(e.getMessage());
        } catch (Exception ex) {
            logger.error("获取集团用户协议配置失败", ex);
            return ApiResponse.fail("获取集团用户协议配置失败: " + ex.getMessage());
        }
    }

    /**
     * 获取数据来源枚举列表
     *
     * @return 枚举列表
     */
    @GetMapping("GetDataSourceEnumList")
    @Operation(summary = "获取数据来源枚举列表")
    public ApiResponse<List<DataSourceEnumVO>> getDataSourceEnumList() {
        List<DataSourceEnumVO> list = new ArrayList<>();
        for (DataSource ds : DataSource.values()) {
            list.add(new DataSourceEnumVO(ds.getCode(), ds.getDesc()));
        }
        return ApiResponse.success(list);
    }

    /**
     * 用户协议编辑
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("UserAgreementEdit")
    @Operation(summary = "用户协议编辑")
    @CheckPermission(Permission.USER_AGREEMENT_CONFIG)
    public ApiResponse<UserAgreementEditResponse> userAgreementEdit(@ModelAttribute UserAgreementEditRequest request) {
        try {
            UserAgreementEditResponse response = agreementService.getUserAgreementEdit(
                    request.getMallId(), request.getId(), request.getIsCopy(), getCurrentUserName());
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取用户协议编辑数据失败", ex);
            return ApiResponse.fail("获取用户协议编辑数据失败: " + ex.getMessage());
        }
    }

    /**
     * 自定义协议确认详情
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("CustomAgreementConfirmDetail")
    @Operation(summary = "自定义协议确认详情")
    public ApiResponse<CustomAgreementConfirmDetailResponse> customAgreementConfirmDetail(@ModelAttribute CustomAgreementConfirmDetailRequest request) {
        try {
            List<CustomAgreementViewModel> customAgreementList =
                    agreementService.getCustomAgreementConfirmDetail(request.getUserAgreementCID());
            CustomAgreementConfirmDetailResponse response = new CustomAgreementConfirmDetailResponse();
            response.setCustomAgreementList(customAgreementList);
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取自定义协议确认详情失败", ex);
            return ApiResponse.fail("获取自定义协议确认详情失败: " + ex.getMessage());
        }
    }

    /**
     * 隐私协议授权列表
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("PrivacyAgreementAuthList")
    @Operation(summary = "隐私协议授权列表")
    @CheckPermission(Permission.PRIVACY_AGREEMENT_AUTH_LIST)
    public ApiResponse<PrivacyAgreementAuthListResponse> privacyAgreementAuthList(@ModelAttribute PrivacyAgreementAuthListRequest request) {
        PrivacyAgreementAuthListResponse response = new PrivacyAgreementAuthListResponse();
        response.setMallId(request.getMallId());
        return ApiResponse.success(response);
    }

    /**
     * 隐私协议授权列表视图
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("PrivacyAgreementAuthListView")
    @Operation(summary = "隐私协议授权列表视图")
    @CheckPermission(Permission.PRIVACY_AGREEMENT_AUTH_LIST)
    public ApiResponse<Pager<PrivacyAgreementAuthHistoryDto>> privacyAgreementAuthListView(@ModelAttribute PrivacyAgreementAuthListViewRequest request) {
        try {
            Pager<PrivacyAgreementAuthHistoryDto> pager = agreementService.getPrivacyAuthHistory(
                    request.getMallId(), request.getUserID(), request.getUserAgreementID(),
                    request.getLightUserID(), request.getAuthTimeStart(), request.getAuthTimeEnd(),
                    request.getAuthDataSource(), request.getPageIndex(), request.getPageSize());
            return ApiResponse.success(pager);
        } catch (Exception ex) {
            logger.error("获取隐私协议授权列表失败", ex);
            return ApiResponse.fail("获取隐私协议授权列表失败: " + ex.getMessage());
        }
    }
}
