package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.model.CmbchinaAuthInfoViewModel;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.CmbchinaAppAuthRepo;
import com.jd.mallcoo.mp.pojo.entity.CmbchinaAppAuth;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.Map;

@RestController
@RequestMapping("Cmbchina/")
@Tag(name = "招商银行授权")
public class CmbchinaController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(CmbchinaController.class);

    @Autowired
    private CmbchinaAppAuthRepo cmbchinaAppAuthRepo;

    @GetMapping("AuthInfo")
    @Operation(summary = "授权信息页面")
    @CheckPermission(Permission.WEIXIN_MP_CONFIG_EDIT)
    public ApiResponse<Map<String, Object>> authInfo() {
        Map<String, Object> response = new HashMap<>();
        response.put("view", "AuthInfo");
        return ApiResponse.success(response);
    }

    @PostMapping("DoEdit")
    @Operation(summary = "保存授权信息")
    @CheckPermission(Permission.WEIXIN_MP_CONFIG_EDIT)
    public ApiResponse<Map<String, Object>> doEdit(@RequestBody CmbchinaAppAuth model) {
        Map<String, Object> result = new HashMap<>();
        boolean flag = false;
        
        try {
            if (model == null) {
                result.put("success", false);
                result.put("err", "参数有误");
                return ApiResponse.success(result);
            }

            LocalDateTime now = LocalDateTime.now();
            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();

            model.setUpdator(userName);
            model.setUpdatorID(userId);
            model.setUpdateTime(now);

            CmbchinaAppAuth originModel = cmbchinaAppAuthRepo.findByMallIDAndStatus(model.getMallID(), 1);
            
            if (originModel == null) {
                model.setId(0L);
                model.setCreator(userName);
                model.setCreatorID(userId);
                model.setCreateTime(now);
                model.setStatus(1);

                cmbchinaAppAuthRepo.save(model);
            } else {
                originModel.setAppID(model.getAppID());
                originModel.setAppSecrect(model.getAppSecrect());
                originModel.setUpdator(model.getUpdator());
                originModel.setUpdatorID(model.getUpdatorID());
                originModel.setUpdateTime(model.getUpdateTime());

                cmbchinaAppAuthRepo.save(originModel);
            }

            flag = true;
        } catch (Exception ex) {
            logger.error("保存授权信息失败", ex);
            result.put("success", false);
            result.put("err", ex.getMessage());
            return ApiResponse.success(result);
        }
        
        result.put("success", flag);
        return ApiResponse.success(result);
    }

    @PostMapping("DoDel")
    @Operation(summary = "删除授权信息")
    @CheckPermission(Permission.WEIXIN_MP_CONFIG_EDIT)
    public ApiResponse<Map<String, Object>> doDel(@RequestBody CmbchinaAppAuth model) {
        Map<String, Object> result = new HashMap<>();
        boolean flag = false;
        
        try {
            if (model == null || model.getId() <= 0) {
                result.put("success", false);
                result.put("err", "参数有误");
                return ApiResponse.success(result);
            }
            
            CmbchinaAppAuth exists = cmbchinaAppAuthRepo.findByMallIDAndIdAndStatus(model.getMallID(), model.getId(), 1);
            if (exists == null) {
                result.put("success", false);
                result.put("err", "找不到数据");
                return ApiResponse.success(result);
            }

            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();

            cmbchinaAppAuthRepo.deleteOne(model.getId());
            flag = true;
        } catch (Exception ex) {
            logger.error("删除授权信息失败", ex);
            result.put("success", false);
            result.put("err", ex.getMessage());
            return ApiResponse.success(result);
        }
        
        result.put("success", flag);
        return ApiResponse.success(result);
    }

    /**
     * 获取授权信息（供内部调用，非对外API）
     * 对应 C# 静态方法 GetAuthInfo
     */
    public CmbchinaAuthInfoViewModel getAuthInfo(Long mallID) {
        CmbchinaAppAuth model = cmbchinaAppAuthRepo.findByMallIDAndStatus(mallID, 1);
        
        CmbchinaAuthInfoViewModel viewModel = new CmbchinaAuthInfoViewModel();
        if (model != null) {
            viewModel.setId(model.getId());
            viewModel.setAppID(model.getAppID());
            viewModel.setAppSecrect(model.getAppSecrect());
            viewModel.setIsAuthorized(model.getAppID() != null && !model.getAppID().trim().isEmpty());
        } else {
            viewModel.setIsAuthorized(false);
        }
        
        return viewModel;
    }
}
