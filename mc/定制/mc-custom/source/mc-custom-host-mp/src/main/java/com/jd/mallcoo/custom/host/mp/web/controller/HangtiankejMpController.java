package com.jd.mallcoo.custom.host.mp.web.controller;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.hangtiankej.HangtiankejCertDeleteRequest;
import com.jd.mallcoo.custom.mp.contract.request.hangtiankej.HangtiankejHotelCertAuditListRequest;
import com.jd.mallcoo.custom.mp.contract.request.hangtiankej.HangtiankejHotelCertAuditRequest;
import com.jd.mallcoo.custom.mp.contract.request.hangtiankej.HangtiankejHotelCertExportRequest;
import com.jd.mallcoo.custom.mp.contract.request.hangtiankej.HangtiankejOfficeCertExportRequest;
import com.jd.mallcoo.custom.mp.contract.request.hangtiankej.HangtiankejOfficeCertListRequest;
import com.jd.mallcoo.custom.mp.contract.response.hangtiankej.HangtiankejHotelCertAuditResponse;
import com.jd.mallcoo.custom.mp.contract.response.hangtiankej.HangtiankejOfficeCertListResponse;
import com.jd.mallcoo.custom.mpcore.service.custom.HangtiankejCertificationService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;

import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;

/**
 * 航天科技认证后台管理Controller
 * @author JoyCode
 * @date 2025-03-06
 */
@RestController
@RequestMapping("/HTKJ")
@Api(tags = "航天科技认证-后台管理")
public class HangtiankejMpController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(HangtiankejMpController.class);

    @Autowired
    private HangtiankejCertificationService certificationService;

    /**
     * 酒店认证审核
     * @param request 审核请求
     * @return 审核结果
     */
    @PostMapping("hotelCertAudit")
    @ApiOperation("酒店认证审核")
    @CheckPermission(PermissionList.HANGTIANKEJ_CERTIFICATION_HOTLE)
    public BizResult<Boolean> hotelCertAudit(@RequestBody HangtiankejHotelCertAuditRequest request) {
        // 设置审核人ID为当前登录用户ID
        request.setAuditorId(AuthContextUtil.getCurrentUser().getId());
        return getResult(r -> certificationService.hotelCertAudit(r), request);
    }

    /**
     * 查询酒店认证审核列表
     * @param request 列表查询请求
     * @return 审核列表
     */
    @PostMapping("getHotelCertAuditList")
    @ApiOperation("查询酒店认证审核列表")
    @CheckPermission(PermissionList.HANGTIANKEJ_CERTIFICATION_HOTLE)
    public BizResult<Pager<HangtiankejHotelCertAuditResponse>> getHotelCertAuditList(
            @RequestBody HangtiankejHotelCertAuditListRequest request) {
        return getResult(r -> certificationService.hotelCertAuditList(r), request);
    }

    /**
     * 查询写字楼认证结果列表
     * @param request 列表查询请求
     * @return 认证列表
     */
    @PostMapping("getOfficeCertList")
    @ApiOperation("查询写字楼认证结果列表")
    @CheckPermission(PermissionList.HANGTIANKEJ_CERTIFICATION_OFFICE)
    public BizResult<Pager<HangtiankejOfficeCertListResponse>> getOfficeCertList(
            @RequestBody HangtiankejOfficeCertListRequest request) {
        return getResult(r -> certificationService.officeCertList(r), request);
    }
    
    /**
     * 导出酒店认证审核列表
     * @param request 导出请求
     * @return 导出结果
     */
    @PostMapping("exportHotelCertList")
    @ApiOperation("导出酒店认证审核列表")
    @CheckPermission(PermissionList.HANGTIANKEJ_CERTIFICATION_HOTLE)
    public BizResult<String> exportHotelCertList(@RequestBody HangtiankejHotelCertAuditListRequest request) {
        try {
            // 构建导出请求，复用列表查询的参数
            HangtiankejHotelCertExportRequest exportRequest = new HangtiankejHotelCertExportRequest();
            exportRequest.setMallID(request.getMallID());
            exportRequest.setStatus(request.getStatus());
            exportRequest.setName(request.getName());
            exportRequest.setMobile(request.getMobile());
            exportRequest.setNickName(request.getNickName());
            exportRequest.setStartTime(request.getStartTime());
            exportRequest.setEndTime(request.getEndTime());
            
            // 调用服务层的导出方法
            BizResult result = certificationService.exportHotelCertList(exportRequest);
            
            return result;
        } catch (Exception e) {
            logger.warn("导出酒店认证审核数据失败", e);
            return new BizResult<>("导出酒店认证审核数据失败：" + e.getMessage());
        }
    }
    
    /**
     * 导出写字楼认证列表
     * @param request 导出请求
     * @return 导出结果
     */
    @PostMapping("exportOfficeCertList")
    @ApiOperation("导出写字楼认证列表")
    @CheckPermission(PermissionList.HANGTIANKEJ_CERTIFICATION_OFFICE)
    public BizResult<String> exportOfficeCertList(@RequestBody HangtiankejOfficeCertListRequest request) {
        try {
            // 构建导出请求，复用列表查询的参数
            HangtiankejOfficeCertExportRequest exportRequest = new HangtiankejOfficeCertExportRequest();
            exportRequest.setMallID(request.getMallID());
            exportRequest.setName(request.getName());
            exportRequest.setMobile(request.getMobile());
            exportRequest.setNickName(request.getNickName());
            exportRequest.setStartTime(request.getStartTime());
            exportRequest.setEndTime(request.getEndTime());
            
            // 调用服务层的导出方法
            BizResult result = certificationService.exportOfficeCertList(exportRequest);
            
            return result;
        } catch (Exception e) {
            logger.warn("导出写字楼认证数据失败", e);
            return new BizResult<>("导出写字楼认证数据失败：" + e.getMessage());
        }
    }
    
    /**
     * 删除认证（支持酒店和写字楼认证）
     * @param request 删除认证请求
     * @return 删除结果
     */
    @PostMapping("deleteCertification")
    @ApiOperation("删除认证")
    public BizResult<Boolean> deleteCertification(@RequestBody HangtiankejCertDeleteRequest request) {
        // 参数验证
        String validateResult = request.validate();
        if (validateResult != null) {
            return new BizResult<Boolean>(0, validateResult);
        }
        
        // 根据认证类型进行权限验证
        Integer type = request.getType();
        
        // 根据type值验证对应权限：1-写字楼，2-酒店
        if (type == 1) {
            // 写字楼认证 - 需要写字楼权限
            return deleteCertWithPermissionCheck(request, PermissionList.HANGTIANKEJ_CERTIFICATION_OFFICE);
        } else if (type == 2) {
            // 酒店认证 - 需要酒店权限
            return deleteCertWithPermissionCheck(request, PermissionList.HANGTIANKEJ_CERTIFICATION_HOTLE);
        }
        
        return new BizResult<Boolean>(0, "认证类型参数错误");
    }
    
    /**
     * 带权限检查的删除认证方法
     */
    private BizResult<Boolean> deleteCertWithPermissionCheck(HangtiankejCertDeleteRequest request, String permission) {
        // 设置操作人ID为当前登录用户ID
        request.setOperatorId(AuthContextUtil.getCurrentUser().getId());
        
        // 根据权限类型分别创建不同的权限验证方法
        if (permission.equals(PermissionList.HANGTIANKEJ_CERTIFICATION_OFFICE)) {
            return deleteOfficeCert(request);
        } else if (permission.equals(PermissionList.HANGTIANKEJ_CERTIFICATION_HOTLE)) {
            return deleteHotelCert(request);
        }
        
        return new BizResult<Boolean>(0, "权限验证失败");
    }
    
    /**
     * 删除写字楼认证（带权限验证）
     */
    @CheckPermission(PermissionList.HANGTIANKEJ_CERTIFICATION_OFFICE)
    private BizResult<Boolean> deleteOfficeCert(HangtiankejCertDeleteRequest request) {
        return getResult(r -> certificationService.deleteCertification(r), request);
    }
    
    /**
     * 删除酒店认证（带权限验证）
     */
    @CheckPermission(PermissionList.HANGTIANKEJ_CERTIFICATION_HOTLE)
    private BizResult<Boolean> deleteHotelCert(HangtiankejCertDeleteRequest request) {
        return getResult(r -> certificationService.deleteCertification(r), request);
    }
}