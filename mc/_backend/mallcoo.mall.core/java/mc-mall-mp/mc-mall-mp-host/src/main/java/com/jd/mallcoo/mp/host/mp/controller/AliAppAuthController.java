package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.client.opservice.OPServiceClient;
import com.jd.mallcoo.mp.common.client.opservice.dto.request.*;
import com.jd.mallcoo.mp.common.client.opservice.dto.response.*;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.response.aliappauth.*;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.*;
import java.util.stream.Collectors;

@RestController
@RequestMapping("AliAppAuth/")
@Tag(name = "支付宝应用授权")
public class AliAppAuthController extends BaseController {
//
//    private static final Logger logger = LoggerFactory.getLogger(AliAppAuthController.class);
//
//    @Autowired
//    private OPServiceClient opServiceClient;
//
//    @GetMapping("AliAppAuthList")
//    @Operation(summary = "支付宝应用授权列表页面")
//    @CheckPermission(Permission.ALI_APP_AUTH_LIST)
//    public ApiResponse<AliAppAuthListResponse> aliAppAuthList() {
//        try {
//            AliAppAuthListResponse response = new AliAppAuthListResponse();
//
//            // 获取所有应用类型
//            List<AppTypeModel> appTypeModels = getAllAppTypeModels();
//            response.setAppTypeModels(appTypeModels);
//
//            // 设置授权URL
//            response.setAlipayAppAuthorizationUrl("${alipay.app.authorization.url}");
//            response.setAlipayAppAuthorizationUrl2("${alipay.app.authorization.url2}");
//
//            return ApiResponse.success(response);
//        } catch (Exception ex) {
//            logger.error("获取支付宝应用授权列表页面失败", ex);
//            return ApiResponse.fail("获取支付宝应用授权列表页面失败: " + ex.getMessage());
//        }
//    }
//
//    @GetMapping("ListView")
//    @Operation(summary = "获取支付宝应用授权列表")
//    @CheckPermission(Permission.ALI_APP_AUTH_LIST)
//    public ApiResponse<ListViewResponse> listView(
//            @RequestParam(required = false) String keyword,
//            @RequestParam(required = false) Long mallID,
//            @RequestParam(required = false) String isvAccount,
//            @RequestParam(required = false) Integer status,
//            @RequestParam(required = false) Long ID,
//            @RequestParam(required = false) List<Integer> appTypes,
//            @RequestParam(required = false) String sf,
//            @RequestParam(required = false) String sd,
//            @RequestParam(required = false) String jsFunc,
//            @RequestParam(defaultValue = "1") int pageIndex,
//            @RequestParam(defaultValue = "10") int pageSize) {
//
//        try {
//            // 调用OPService获取授权列表
//            GetAppAuthListRequest request = new GetAppAuthListRequest();
//            request.setStatus(status);
//
//            ClientResponse<List<AppAuthModel>> res = opServiceClient.getAppAuthList(request);
//
//            if (res == null || res.getData() == null) {
//                return ApiResponse.success(new ListViewResponse());
//            }
//
//            List<AppAuthModel> data = res.getData();
//
//            // 过滤逻辑
//            if (mallID != null) {
//                data = data.stream()
//                    .filter(t -> t.getMallInfos() != null && t.getMallInfos().stream()
//                        .anyMatch(s -> s.getMallID().equals(mallID)))
//                    .collect(Collectors.toList());
//            }
//
//            if (isvAccount != null && !isvAccount.trim().isEmpty()) {
//                data = data.stream()
//                    .filter(t -> isvAccount.equals(t.getISVAccount()))
//                    .collect(Collectors.toList());
//            }
//
//            if (appTypes != null && !appTypes.isEmpty()) {
//                data = data.stream()
//                    .filter(t -> t.getAppTypes() != null &&
//                        t.getAppTypes().stream().anyMatch(appTypes::contains))
//                    .collect(Collectors.toList());
//            }
//
//            if (keyword != null && !keyword.trim().isEmpty()) {
//                String kw = keyword.trim();
//                data = data.stream()
//                    .filter(t -> (t.getMallInfos() != null && t.getMallInfos().stream()
//                        .anyMatch(s -> (s.getAlipayMallID() != null && s.getAlipayMallID().contains(kw)) ||
//                            (s.getAlipayMallName() != null && s.getAlipayMallName().contains(kw)))) ||
//                        (t.getAliMallID() != null && t.getAliMallID().contains(kw)) ||
//                        (t.getAliMallName() != null && t.getAliMallName().contains(kw)) ||
//                        (t.getAuthPID() != null && t.getAuthPID().contains(kw)) ||
//                        (t.getAuthAppId() != null && t.getAuthAppId().contains(kw)))
//                    .collect(Collectors.toList());
//            }
//
//            long count = data.size();
//
//            // 排序和分页
//            data = data.stream()
//                .sorted(Comparator.comparing(AppAuthModel::getId))
//                .skip((pageIndex - 1) * pageSize)
//                .limit(pageSize)
//                .collect(Collectors.toList());
//
//            ListViewResponse response = new ListViewResponse();
//            response.setList(data);
//            response.setTotalCount(count);
//            response.setPageIndex(pageIndex);
//            response.setPageSize(pageSize);
//
//            return ApiResponse.success(response);
//        } catch (Exception ex) {
//            logger.error("获取支付宝应用授权列表失败", ex);
//            return ApiResponse.fail("获取支付宝应用授权列表失败: " + ex.getMessage());
//        }
//    }
//
//    @GetMapping("AliAppAuthEdit")
//    @Operation(summary = "编辑支付宝应用授权")
//    @CheckPermission(Permission.ALI_APP_AUTH_EDIT)
//    public ApiResponse<AliAppAuthEditResponse> aliAppAuthEdit(@RequestParam Long id) {
//        try {
//            if (id == null) {
//                return ApiResponse.fail("ID不能为空");
//            }
//
//            // 获取授权信息
//            GetAppAuthRequest request = new GetAppAuthRequest();
//            request.setId(id);
//
//            ClientResponse<AppAuthModel> res = opServiceClient.getAppAuth(request);
//
//            if (res == null || res.getCode() != 1 || res.getData() == null) {
//                return ApiResponse.fail("授权信息不存在");
//            }
//
//            AppAuthModel appAuthDto = res.getData();
//
//            // 获取所有应用类型
//            List<AppTypeModel> appTypeModels = getAllAppTypeModels();
//            List<AppTypeModel> appTypeModels1 = appTypeModels.stream()
//                .filter(AppTypeModel::getIsSingle)
//                .collect(Collectors.toList());
//            List<AppTypeModel> appTypeModels2 = appTypeModels.stream()
//                .filter(t -> !t.getIsSingle())
//                .collect(Collectors.toList());
//
//            // 判断是否多商场模式
//            List<Integer> moreMallAppTypes = appTypeModels.stream()
//                .filter(AppTypeModel::getIsSupportMoreMall)
//                .map(AppTypeModel::getAppType)
//                .collect(Collectors.toList());
//
//            boolean isCurMoreMallMode = appAuthDto.getAppTypes() != null &&
//                appAuthDto.getAppTypes().stream().anyMatch(moreMallAppTypes::contains);
//
//            // 构建业务类型可用状态列表
//            List<AppTypeEnabledItem> appTypeEnabledList = new ArrayList<>();
//            boolean allAppTypeEnabled = appAuthDto.getAppTypes() == null || appAuthDto.getAppTypes().isEmpty();
//
//            for (AppTypeModel appTypeModel : appTypeModels) {
//                boolean isEnabled = allAppTypeEnabled ||
//                    (appTypeModel.getIsSupportMoreMall() == isCurMoreMallMode);
//                appTypeEnabledList.add(new AppTypeEnabledItem(appTypeModel.getAppType(), isEnabled));
//            }
//
//            // 检查相拆业务
//            for (Integer appType : appAuthDto.getAppTypes()) {
//                AppTypeModel appTypeModel = appTypeModels.stream()
//                    .filter(t -> t.getAppType().equals(appType))
//                    .findFirst()
//                    .orElse(null);
//
//                if (appTypeModel != null && Boolean.TRUE.equals(appTypeModel.getIsConflictOtherAppType())) {
//                    for (AppTypeEnabledItem item : appTypeEnabledList) {
//                        item.setEnabled(item.getAppType().equals(appType));
//                    }
//                }
//            }
//
//            // 获取需要支付宝PID的应用类型
//            List<Integer> needAlipayPIDAppTypes = appTypeModels.stream()
//                .filter(AppTypeModel::getNeedAlipayPID)
//                .map(AppTypeModel::getAppType)
//                .collect(Collectors.toList());
//
//            boolean initNeedAlipayPID = appAuthDto.getAppTypes() != null &&
//                appAuthDto.getAppTypes().stream().anyMatch(needAlipayPIDAppTypes::contains);
//
//            AliAppAuthEditResponse response = new AliAppAuthEditResponse();
//            response.setModel(appAuthDto);
//            response.setAppTypeModels1(appTypeModels1);
//            response.setAppTypeModels2(appTypeModels2);
//            response.setIsCurMoreMallMode(isCurMoreMallMode);
//            response.setAppTypeEnabledList(appTypeEnabledList);
//            response.setNeedAlipayPIDAppTypes(needAlipayPIDAppTypes);
//            response.setInitNeedAlipayPID(initNeedAlipayPID);
//
//            return ApiResponse.success(response);
//        } catch (Exception ex) {
//            logger.error("获取编辑支付宝应用授权页面失败", ex);
//            return ApiResponse.fail("获取编辑支付宝应用授权页面失败: " + ex.getMessage());
//        }
//    }
//
//    @PostMapping("DoEdit")
//    @Operation(summary = "保存支付宝应用授权")
//    @CheckPermission(Permission.ALI_APP_AUTH_EDIT)
//    public ApiResponse<DoEditResponse> doEdit(@RequestBody UpdateAppAuthRequest req) {
//        DoEditResponse response = new DoEditResponse();
//
//        try {
//            if (req.getAppTypes() == null || req.getAppTypes().isEmpty()) {
//                response.setSuccess(false);
//                response.setErr("业务类型至少要选一种，请选择");
//                return ApiResponse.success(response);
//            }
//
//            if (req.getAlipayPublicKey() != null && req.getAlipayPublicKey().length() > 1000) {
//                response.setSuccess(false);
//                response.setErr("参数有误，支付宝公钥过长，最大长度为1000字");
//                return ApiResponse.success(response);
//            }
//
//            req.setUpdatorID(getCurrentUserId());
//            req.setUpdator(getCurrentUserName());
//
//            ClientResponse<Boolean> res = opServiceClient.updateAppAuth(req);
//
//            if (res != null && res.getCode() == 1) {
//                response.setSuccess(true);
//            } else {
//                response.setSuccess(false);
//                response.setErr(res != null ? res.getMessage() : "更新失败");
//            }
//
//            return ApiResponse.success(response);
//        } catch (Exception ex) {
//            logger.error("保存支付宝应用授权失败", ex);
//            response.setSuccess(false);
//            response.setErr(ex.getMessage());
//            return ApiResponse.success(response);
//        }
//    }
//
//    @PostMapping("ChangeStatus")
//    @Operation(summary = "修改状态")
//    @CheckPermission(Permission.ALI_APP_AUTH_EDIT)
//    public ApiResponse<ChangeStatusResponse> changeStatus(
//            @RequestParam Long id,
//            @RequestParam String authAppID,
//            @RequestParam Integer status) {
//
//        ChangeStatusResponse response = new ChangeStatusResponse();
//
//        try {
//            if (id > 0) {
//                UpdateAppAuthStatusRequest req = new UpdateAppAuthStatusRequest();
//                req.setId(id);
//                req.setAuthAppID(authAppID);
//                req.setStatus(status);
//                req.setUpdatorID(getCurrentUserId());
//                req.setUpdator(getCurrentUserName());
//
//                ClientResponse<Boolean> res = opServiceClient.updateAppAuthStatus(req);
//                response.setSuccess(true);
//            } else {
//                response.setSuccess(false);
//            }
//        } catch (Exception ex) {
//            logger.error("修改支付宝应用授权状态失败", ex);
//            response.setSuccess(false);
//            response.setErr(ex.getMessage());
//            return ApiResponse.success(response);
//        }
//
//        return ApiResponse.success(response);
//    }
//
//    /**
//     * 获取所有应用类型
//     */
//    private List<AppTypeModel> getAllAppTypeModels() {
//        try {
//            GetAllAppTypesRequest request = new GetAllAppTypesRequest();
//            ClientResponse<List<AppTypeModel>> res = opServiceClient.getAllAppTypes(request);
//
//            if (res != null && res.getCode() == 1 && res.getData() != null) {
//                List<AppTypeModel> allAppTypes = new ArrayList<>(res.getData());
//                // 移除废弃的服务订购（假设值为100）
//                allAppTypes.removeIf(t -> t.getAppType() != null && t.getAppType() == 100);
//                return allAppTypes;
//            }
//        } catch (Exception ex) {
//            logger.error("获取应用类型列表失败", ex);
//        }
//        return new ArrayList<>();
//    }
}
