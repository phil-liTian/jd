package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.pojo.entity.agreement.*;
import com.jd.mallcoo.mp.mp.contract.response.agreement.GroupUserAgreementDTO;
import com.jd.mallcoo.mp.mp.contract.response.agreement.GroupUserAgreementMapper;
import com.jd.mallcoo.mp.mp.contract.response.agreement.GroupPrivacyAgreementAuthHistoryDTO;

import com.jd.mallcoo.mp.host.mp.contract.request.groupagreement.*;
import com.jd.mallcoo.mp.host.mp.contract.response.groupagreement.*;
import com.jd.mallcoo.mp.mp.contract.dto.CustomAgreementViewModel;
import com.jd.mallcoo.mp.mp.contract.dto.GroupAgreementConfirmViewModel;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.GroupUserAgreementConfigRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.GroupUserAgreementRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.GroupCustomAgreementRepo;
import com.jd.mallcoo.mp.host.mp.service.GroupAgreementService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.host.mp.Permission;

import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * 集团协议管理 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.GroupAgreementController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("GroupAgreement/")
@Tag(name = "集团协议管理")
public class GroupAgreementController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(GroupAgreementController.class);

    @Autowired
    private GroupAgreementService groupAgreementService;

    @Autowired
    private GroupUserAgreementConfigRepo groupUserAgreementConfigRepo;

    @Autowired
    private GroupUserAgreementRepo groupUserAgreementRepo;

    @Autowired
    private GroupCustomAgreementRepo groupCustomAgreementRepo;

    /**
     * 集团用户协议管理
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("GroupUserAgreementConfig")
    @CheckPermission(Permission.USER_AGREEMENT_CONFIG)
    @Operation(summary = "集团用户协议管理")
    public ApiResponse<GroupUserAgreementConfigResponse> groupUserAgreementConfig(@ModelAttribute GroupUserAgreementConfigRequest request) {
        try {
            GroupUserAgreementConfigResponse response = new GroupUserAgreementConfigResponse();
            GroupUserAgreementConfig userAgreementConfig = groupUserAgreementConfigRepo.getByGroupId(request.getMgroupId());
            GroupUserAgreement curUserAgreement = groupUserAgreementRepo.getEnabledByGroupId(request.getMgroupId());

            response.setUserAgreementConfig(GroupUserAgreementMapper.INSTANCE.toConfigDTO(userAgreementConfig));
            response.setCurUserAgreement(GroupUserAgreementMapper.INSTANCE.toDTO(curUserAgreement));
            response.setGroupId(request.getMgroupId());
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("获取集团用户协议配置失败", e);
            return ApiResponse.fail("获取数据失败" + e.getMessage());
        }
    }

    /**
     * 集团用户协议列表视图
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("GroupUserAgreementListView")
    @CheckPermission(Permission.USER_AGREEMENT_CONFIG)
    @Operation(summary = "集团用户协议列表视图")
    public ApiResponse<Pager<GroupUserAgreementDTO>> groupUserAgreementListView(@ModelAttribute GroupUserAgreementListViewRequest request) {
        try {
            List<GroupUserAgreement> userAgreementList = groupUserAgreementRepo.pageByGroupId(request.getMgroupId(), request.getPageIndex(), request.getPageSize());
            long count = groupUserAgreementRepo.countByGroupId(request.getMgroupId());

            Pager<GroupUserAgreementDTO> pager = new Pager<>(request.getPageIndex(), request.getPageSize(), count, GroupUserAgreementMapper.INSTANCE.toDTOList(userAgreementList));
            return ApiResponse.success(pager);
        } catch (Exception e) {
            logger.error("获取集团用户协议列表失败", e);
            return ApiResponse.fail("获取数据失败" + e.getMessage());
        }
    }

    /**
     * 保存集团用户协议配置
     *
     * @param request 配置数据
     * @return 操作结果
     */
    @PostMapping("DoUserAgreementConfigSave")
    @CheckPermission(Permission.USER_AGREEMENT_CONFIG)
    @Operation(summary = "保存集团用户协议配置")
    public ApiResponse<Boolean> doUserAgreementConfigSave(@RequestBody DoUserAgreementConfigSaveRequest request) {
        try {
            if (request == null) {
                return ApiResponse.fail("数据错误，请重试");
            }

            groupAgreementService.saveAgreementConfig(
                    request.getId(), request.getGroupId(), request.getIsOpenUserAgreement(),
                    getCurrentUserId(), getCurrentUserName());

            return ApiResponse.success(true);
        } catch (IllegalArgumentException e) {
            return ApiResponse.fail(e.getMessage());
        } catch (Exception e) {
            logger.error("保存集团用户协议配置失败", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 保存集团用户协议
     *
     * @param request 协议数据
     * @return 操作结果
     */
    @PostMapping("DoUserAgreementSave")
    @CheckPermission(Permission.USER_AGREEMENT_CONFIG)
    @Operation(summary = "保存集团用户协议")
    public ApiResponse<Boolean> doUserAgreementSave(@RequestBody DoUserAgreementSaveRequest request) {
        try {
            if (request == null) {
                return ApiResponse.fail("数据错误，请重试");
            }

            groupAgreementService.saveAgreement(request, getCurrentUserId(), getCurrentUserName());
            return ApiResponse.success(true);
        } catch (IllegalArgumentException e) {
            return ApiResponse.fail(e.getMessage());
        } catch (Exception e) {
            logger.error("保存集团用户协议失败", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 集团协议确认列表
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("GroupAgreementConfirmList")
    @CheckPermission(Permission.AGREEMENT_CONFIRM_LIST)
    @Operation(summary = "集团协议确认列表")
    public ApiResponse<GroupAgreementConfirmListResponse> groupAgreementConfirmList(@ModelAttribute GroupAgreementConfirmListRequest request) {
        GroupAgreementConfirmListResponse response = new GroupAgreementConfirmListResponse();
        response.setGroupId(request.getMgroupId());
        return ApiResponse.success(response);
    }

    /**
     * 集团协议确认列表视图
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("GroupAgreementConfirmListView")
    @CheckPermission(Permission.AGREEMENT_CONFIRM_LIST)
    @Operation(summary = "集团协议确认列表视图")
    public ApiResponse<Pager<GroupAgreementConfirmViewModel>> groupAgreementConfirmListView(@ModelAttribute GroupAgreementConfirmListViewRequest request) {
        try {
            Pager<GroupAgreementConfirmViewModel> pager = groupAgreementService.getConfirmList(
                    request.getMgroupId(), request.getUserId(), request.getPageIndex(), request.getPageSize());
            return ApiResponse.success(pager);
        } catch (Exception e) {
            logger.error("获取集团协议确认列表失败", e);
            return ApiResponse.fail("获取数据失败" + e.getMessage());
        }
    }

    /**
     * 集团用户协议编辑
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("GroupUserAgreementEdit")
    @CheckPermission(Permission.USER_AGREEMENT_CONFIG)
    @Operation(summary = "集团用户协议编辑")
    public ApiResponse<GroupUserAgreementDTO> groupUserAgreementEdit(@ModelAttribute GroupUserAgreementEditRequest request) {
        try {
            Long groupID = request.getMgroupId() != null ? request.getMgroupId() : 0L;
            GroupUserAgreementDTO dto = new GroupUserAgreementDTO();

            if (request.getId() != null && request.getId() > 0) {
                GroupUserAgreement userAgreement = groupUserAgreementRepo.getByIdAndGroupId(request.getId(), groupID);

                if (userAgreement != null) {
                    dto = GroupUserAgreementMapper.INSTANCE.toDTO(userAgreement);

                    // 复制时仍需用原协议 ID 查询 2.0 子项，仅将返回的主协议 ID 清空。
                    if (userAgreement.getAgreementShowType() != null
                            && userAgreement.getAgreementShowType() == 2) {
                        List<GroupCustomAgreement> customList = groupCustomAgreementRepo
                                .findListByAgreementVersionId(userAgreement.getId());
                        dto.setCustomAgreementList(GroupUserAgreementMapper.INSTANCE.toCustomAgreementDTOList(customList));
                    }
                    if (Boolean.TRUE.equals(request.getIsCopy())) {
                        dto.setId(null);
                    }
                }
            }

            return ApiResponse.success(dto);
        } catch (Exception e) {
            logger.error("获取集团用户协议编辑数据失败", e);
            return ApiResponse.fail("获取数据失败: " + e.getMessage());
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
            CustomAgreementConfirmDetailResponse response = new CustomAgreementConfirmDetailResponse();
            List<CustomAgreementViewModel> customAgreementList =
                    groupAgreementService.getCustomAgreementConfirmDetail(request.getUserAgreementCid());
            response.setCustomAgreementList(customAgreementList);
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("获取自定义协议确认详情失败", e);
            return ApiResponse.fail("获取数据失败: " + e.getMessage());
        }
    }

    /**
     * 集团隐私协议授权列表
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("GroupPrivacyAgreementAuthList")
    @CheckPermission(Permission.PRIVACY_AGREEMENT_AUTH_LIST)
    @Operation(summary = "集团隐私协议授权列表")
    public ApiResponse<GroupPrivacyAgreementAuthListResponse> groupPrivacyAgreementAuthList(@ModelAttribute GroupPrivacyAgreementAuthListRequest request) {
        GroupPrivacyAgreementAuthListResponse response = new GroupPrivacyAgreementAuthListResponse();
        response.setGroupId(request.getMgroupId());
        return ApiResponse.success(response);
    }

    /**
     * 集团隐私协议授权列表视图
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("GroupPrivacyAgreementAuthListView")
    @CheckPermission(Permission.PRIVACY_AGREEMENT_AUTH_LIST)
    @Operation(summary = "集团隐私协议授权列表视图")
    public ApiResponse<Pager<GroupPrivacyAgreementAuthHistoryDTO>> groupPrivacyAgreementAuthListView(@ModelAttribute GroupPrivacyAgreementAuthListViewRequest request) {
        try {
            Pager<GroupPrivacyAgreementAuthHistoryDTO> pager = groupAgreementService.getPrivacyAuthHistory(
                    request.getMgroupId(), request.getUserId(), request.getUserAgreementId(),
                    request.getLightUserId(), request.getAuthTimeStart(), request.getAuthTimeEnd(),
                    request.getAuthDataSource(), request.getPageIndex(), request.getPageSize());
            return ApiResponse.success(pager);
        } catch (Exception e) {
            logger.error("获取集团隐私协议授权列表失败", e);
            return ApiResponse.fail("获取数据失败: " + e.getMessage());
        }
    }

    /**
     * 生成分页器HTML
     *
     * @param pageIndex 当前页码
     * @param pageSize 每页大小
     * @param totalCount 总记录数
     * @param jsFunc JS回调函数名称
     * @return 分页器HTML字符串
     */
    private String generatePager(int pageIndex, int pageSize, int totalCount, String jsFunc) {
        if (totalCount == 0) {
            return "";
        }

        int totalPages = (int) Math.ceil((double) totalCount / pageSize);
        if (totalPages <= 1) {
            return "";
        }

        StringBuilder pager = new StringBuilder();
        pager.append("<div class=\"pagination\">");

        // 上一页
        if (pageIndex > 1) {
            pager.append(String.format("<a href=\"javascript:%s\" class=\"prev\">上一页</a>",
                    jsFunc.replace("{0}", String.valueOf(pageIndex - 1))));
        }

        // 页码
        int startPage = Math.max(1, pageIndex - 2);
        int endPage = Math.min(totalPages, pageIndex + 2);

        if (startPage > 1) {
            pager.append(String.format("<a href=\"javascript:%s\">1</a>",
                    jsFunc.replace("{0}", "1")));
            if (startPage > 2) {
                pager.append("<span>...</span>");
            }
        }

        for (int i = startPage; i <= endPage; i++) {
            if (i == pageIndex) {
                pager.append(String.format("<span class=\"current\">%d</span>", i));
            } else {
                pager.append(String.format("<a href=\"javascript:%s\">%d</a>",
                        jsFunc.replace("{0}", String.valueOf(i)), i));
            }
        }

        if (endPage < totalPages) {
            if (endPage < totalPages - 1) {
                pager.append("<span>...</span>");
            }
            pager.append(String.format("<a href=\"javascript:%s\">%d</a>",
                    jsFunc.replace("{0}", String.valueOf(totalPages)), totalPages));
        }

        // 下一页
        if (pageIndex < totalPages) {
            pager.append(String.format("<a href=\"javascript:%s\" class=\"next\">下一页</a>",
                    jsFunc.replace("{0}", String.valueOf(pageIndex + 1))));
        }

        pager.append("</div>");
        return pager.toString();
    }
}
