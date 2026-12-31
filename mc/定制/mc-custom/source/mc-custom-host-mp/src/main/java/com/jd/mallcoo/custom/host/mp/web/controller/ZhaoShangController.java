package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.dto.zhaoshang.AgreementAutoRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.zhaoshang.BaseDoorConfigDto;
import com.jd.mallcoo.custom.mp.contract.dto.zhaoshang.DoorConfigDto;
import com.jd.mallcoo.custom.mp.contract.dto.zhaoshang.OpenDoorRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.zhaoshang.AgreementAutoRecordPageRequest;
import com.jd.mallcoo.custom.mp.contract.request.zhaoshang.OpenDoorRecordPageRequest;
import com.jd.mallcoo.custom.mp.contract.request.zhaoshang.UpdateDoorConfigRequest;
import com.jd.mallcoo.custom.mpcore.service.custom.ZhaoShangService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-04-17
 */
@RestController
@RequestMapping("/ZhaoShang/")
@Api(tags = "招商")
public class ZhaoShangController extends BaseController{
    @Autowired
    private ZhaoShangService zhaoShangService;

    @RequestMapping(value = "/GetConfigList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.ZhaoShang_Door)
    public BizResult<List<DoorConfigDto>> getConfigList(@RequestBody BaseMallIDRequest request) {
        return zhaoShangService.getConfigList(request);
    }


    @RequestMapping(value = "/UpdateConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.ZhaoShang_Door)
    public BizResult<List<DoorConfigDto>> updateConfig(@RequestBody UpdateDoorConfigRequest request) {
        return zhaoShangService.updateConfig(request);
    }


    /**
     * 获取配置
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.ZhaoShang_Door)
    public BizResult getConfig(@RequestBody BaseIdRequest request) {
        return zhaoShangService.getConfig(request);
    }


    /**
     *分页获取授权信息
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetAgreementAutoRecordPage", method = RequestMethod.POST)
    @CheckPermission(PermissionList.ZhaoShang_Door)
    public BizResult<Pager<AgreementAutoRecordDto>> getAgreementAutoRecordPage(@RequestBody AgreementAutoRecordPageRequest request) {
        return zhaoShangService.getAgreementAutoRecordPage(request);
    }

    /**
     *分页获取开门信息
     * @return
     */
    @RequestMapping(value = "/GetOpenDoorRecordPage", method = RequestMethod.POST)
    @CheckPermission(PermissionList.ZhaoShang_Door)
    public BizResult<Pager<OpenDoorRecordDto>>  GetOpenDoorRecordPage(@RequestBody OpenDoorRecordPageRequest request){
        return zhaoShangService.getOpenDoorRecordPage(request);
    }

    /**
     * 获取下拉配置
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetSelectConfigList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.ZhaoShang_Door)
    public BizResult<List<BaseDoorConfigDto>> getSelectConfigList(@RequestBody BaseMallIDRequest request) {
        return zhaoShangService.getSelectConfigList(request);
    }

    /**
     * 导出
     * @return
     */
    @RequestMapping(value = "/ExportOpenDoorRecord", method = RequestMethod.POST)
    @CheckPermission(PermissionList.ZhaoShang_Door)
    public  BizResult exportOpenDoorRecord(@RequestBody OpenDoorRecordPageRequest request){
        return zhaoShangService.exportOpenDoorRecord(request);
    }


    /**
     * 导出
     * @return
     */
    @RequestMapping(value = "/ExportAgreementAutoRecord", method = RequestMethod.POST)
    @CheckPermission(PermissionList.ZhaoShang_Door)
    public  BizResult exportAgreementAutoRecord(@RequestBody AgreementAutoRecordPageRequest request){
        return zhaoShangService.exportAgreementAutoRecord(request);
    }
}
