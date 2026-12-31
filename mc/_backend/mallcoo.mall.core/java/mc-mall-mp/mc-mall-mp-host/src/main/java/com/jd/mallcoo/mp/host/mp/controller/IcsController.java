package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.request.ics.AccountEditRequest;
import com.jd.mallcoo.mp.mp.contract.request.ics.AccountListRequest;
import com.jd.mallcoo.mp.mp.contract.response.ics.*;
import com.jd.mallcoo.mp.mp.contract.response.mall.MallDto;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.IcsAccountRepo;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.common.enums.ics.RobotType;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.ics.IcsAccount;
import com.jd.mallcoo.mp.common.enums.ics.AppType;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.host.mp.Permission;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 智能客服 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.IcsController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Ics/")
@Tag(name = "智能客服")
public class IcsController extends BaseController {

    @Autowired
    private MallRepository mallRepository;

    @Autowired
    private IcsAccountRepo icsAccountRepo;

    /**
     * 账号列表页面
     *
     * @return 账号列表页面响应
     */
    @GetMapping("AccountList")
    @CheckPermission(Permission.ICS_ACCOUNT_LIST)
    @Operation(summary = "账号列表页面")
    public ApiResponse<AccountListPageResponse> accountList() {
        try {
            AccountListPageResponse response = new AccountListPageResponse();
            response.setView("AccountList");
            
            // 获取商场列表（状态为正常的）
            List<Mall> mallList = mallRepository.findListByStatus(Status.Normal.getCode());
            List<MallDto> mallDtoList = mallList.stream().map(mall -> {
                MallDto dto = new MallDto();
                BeanUtils.copyProperties(mall, dto);
                return dto;
            }).collect(Collectors.toList());
            response.setMallList(mallDtoList);
            
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("AccountList error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 获取账号列表数据
     *
     * @param request 请求参数
     * @return 账号列表数据响应
     */
    @GetMapping("AccountListView")
    @CheckPermission(Permission.ICS_ACCOUNT_LIST)
    @Operation(summary = "获取账号列表数据")
    public ApiResponse<AccountListViewResponse> accountListView(@ModelAttribute AccountListRequest request) {
        try {
            AccountListViewResponse response = new AccountListViewResponse();
            response.setView("AccountListView");
            
            // 转换参数
            Status status = request.getStatus() != null ? Status.fromCode(request.getStatus()) : null;
            RobotType robotType = request.getRobotType() != null ? RobotType.fromCode(request.getRobotType()) : null;
            
            // 获取列表数据
            List<IcsAccount> accountList = icsAccountRepo.getList(
                    request.getMallId(), 
                    status, 
                    robotType, 
                    request.getPageIndex(), 
                    request.getPageSize()
            );
            
            // 转换为DTO
            List<IcsAccountDto> accountDtoList = accountList.stream().map(account -> {
                IcsAccountDto dto = new IcsAccountDto();
                BeanUtils.copyProperties(account, dto);
                return dto;
            }).collect(Collectors.toList());
            response.setList(accountDtoList);
            
            // 获取总数
            long count = icsAccountRepo.getCount(request.getMallId(), status, robotType);
            response.setTotal(count);
            response.setPageIndex(request.getPageIndex());
            response.setPageSize(request.getPageSize());
            
            // 生成分页HTML
            String pagerHtml = generatePager(request.getPageIndex(), request.getPageSize(), (int) count, request.getJsFunc());
            response.setPager(pagerHtml);
            
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("AccountListView error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 账号编辑页面
     *
     * @param request 请求参数
     * @return 账号编辑页面响应
     */
    @GetMapping("AccountEdit")
    @CheckPermission(Permission.ICS_ACCOUNT_EDIT)
    @Operation(summary = "账号编辑页面")
    public ApiResponse<AccountEditResponse> accountEdit(@ModelAttribute AccountEditRequest request) {
        try {
            AccountEditResponse response = new AccountEditResponse();
            response.setView("AccountEdit");
            
            // 获取商场列表（状态为正常的）
            List<Mall> mallList = mallRepository.findListByStatus(Status.Normal.getCode());
            List<MallDto> mallDtoList = mallList.stream().map(mall -> {
                MallDto dto = new MallDto();
                BeanUtils.copyProperties(mall, dto);
                return dto;
            }).collect(Collectors.toList());
            response.setMallList(mallDtoList);
            
            // 如果提供了ID，获取账号信息
            if (request.getId() != null && request.getId() > 0) {
                IcsAccount icsAccount = icsAccountRepo.get(request.getId());
                if (icsAccount != null) {
                    IcsAccountDto accountDto = new IcsAccountDto();
                    BeanUtils.copyProperties(icsAccount, accountDto);
                    response.setIcsAccount(accountDto);
                }
            }
            
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("AccountEdit error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 保存智能客服账号
     *
     * @param icsAccount 账号信息
     * @return 操作结果
     */
    @PostMapping("SaveIcsAccount")
    @CheckPermission(Permission.ICS_ACCOUNT_EDIT)
    @Operation(summary = "保存智能客服账号")
    public ApiResponse<Map<String, Object>> saveIcsAccount(@RequestBody IcsAccount icsAccount) {
        Map<String, Object> result = new HashMap<>();
        try {
            if (icsAccount == null) {
                result.put("success", false);
                result.put("err", "保存账号失败，提交信息有误！");
                return ApiResponse.success(result);
            }

            // 检查账号是否已存在
            AppType appType = AppType.fromCode(icsAccount.getAppType());
            boolean exists = icsAccountRepo.checkIcsAccountExists(icsAccount.getId(), icsAccount.getMallID(), appType);
            if (exists) {
                result.put("success", false);
                result.put("err", "保存账号失败，已经存在该类型账号！");
                return ApiResponse.success(result);
            }

            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();
            LocalDateTime now = LocalDateTime.now();

            if (icsAccount.getId() == null || icsAccount.getId() == 0) {
                // 新增
                Mall mall = mallRepository.get(icsAccount.getMallID());
                if (mall != null) {
                    icsAccount.setMallName(mall.getName());
                }
                icsAccount.setIsDel(false);
                icsAccount.setStatus(Status.Normal.getCode());
                icsAccount.setCreateTime(now);
                icsAccount.setCreatorID(userId);
                icsAccount.setCreator(userName);
                icsAccount.setUpdateTime(now);
                icsAccount.setUpdatorID(userId);
                icsAccount.setUpdator(userName);

                icsAccountRepo.insert(icsAccount);
                result.put("success", true);
                result.put("err", "");
            } else {
                // 编辑
                icsAccount.setUpdateTime(now);
                icsAccount.setUpdatorID(userId);
                icsAccount.setUpdator(userName);

                boolean success = icsAccountRepo.modify(icsAccount);
                if (success) {
                    result.put("success", true);
                    result.put("err", "");
                } else {
                    result.put("success", false);
                    result.put("err", "修改失败");
                }
            }
            return ApiResponse.success(result);
        } catch (Exception ex) {
            logger.error("保存智能客服账号失败", ex);
            result.put("success", false);
            result.put("err", "异常：" + ex.getMessage());
            return ApiResponse.success(result);
        }
    }

    /**
     * 删除智能客服账号
     *
     * @param id 账号ID
     * @return 操作结果
     */
    @PostMapping("DeleteIcsAccount")
    @CheckPermission(Permission.ICS_ACCOUNT_EDIT)
    @Operation(summary = "删除智能客服账号")
    public ApiResponse<Map<String, Object>> deleteIcsAccount(@RequestParam("id") Long id) {
        Map<String, Object> result = new HashMap<>();
        try {
            IcsAccount icsAccount = icsAccountRepo.get(id);
            if (icsAccount == null) {
                result.put("success", false);
                result.put("err", "删除账号失败，帐号不存在！");
                return ApiResponse.success(result);
            }

            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();

            boolean success = icsAccountRepo.delete(id, userId, userName);
            if (success) {
                result.put("success", true);
                result.put("err", "");
            } else {
                result.put("success", false);
                result.put("err", "删除失败");
            }
            return ApiResponse.success(result);
        } catch (Exception ex) {
            logger.error("删除智能客服账号失败", ex);
            result.put("success", false);
            result.put("err", "异常：" + ex.getMessage());
            return ApiResponse.success(result);
        }
    }

    /**
     * 更新账号状态
     *
     * @param id 账号ID
     * @param status 状态
     * @return 操作结果
     */
    @PostMapping("UpdateAccountStatus")
    @CheckPermission(Permission.ICS_ACCOUNT_EDIT)
    @Operation(summary = "更新账号状态")
    public ApiResponse<Map<String, Object>> updateAccountStatus(
            @RequestParam("id") Long id,
            @RequestParam("status") Integer status) {
        Map<String, Object> result = new HashMap<>();
        try {
            IcsAccount icsAccount = icsAccountRepo.get(id);
            if (icsAccount == null) {
                result.put("success", false);
                result.put("err", "修改失败，帐号不存在！");
                return ApiResponse.success(result);
            }

            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();
            boolean success;

            if (status == Status.Freezed.getCode()) {
                // 禁用
                success = icsAccountRepo.freeze(id, userId, userName);
                if (success) {
                    result.put("success", true);
                    result.put("err", "");
                } else {
                    result.put("success", false);
                    result.put("err", "禁用失败");
                }
            } else {
                // 启用
                success = icsAccountRepo.enable(id, userId, userName);
                if (success) {
                    result.put("success", true);
                    result.put("err", "");
                } else {
                    result.put("success", false);
                    result.put("err", "启用失败");
                }
            }
            return ApiResponse.success(result);
        } catch (Exception ex) {
            logger.error("更新账号状态失败", ex);
            result.put("success", false);
            result.put("err", "异常：" + ex.getMessage());
            return ApiResponse.success(result);
        }
    }

    /**
     * 生成分页HTML
     *
     * @param pageIndex 当前页码
     * @param pageSize 每页大小
     * @param totalCount 总记录数
     * @param jsFunc JS回调函数
     * @return 分页HTML字符串
     */
    private String generatePager(int pageIndex, int pageSize, int totalCount, String jsFunc) {
        if (totalCount <= 0 || jsFunc == null || jsFunc.isEmpty()) {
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
