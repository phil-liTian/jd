package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.host.mp.web.advice.FileType;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.huexi.OwnerDto;
import com.jd.mallcoo.custom.mp.contract.request.huaxi.OwnerListRequest;
import com.jd.mallcoo.custom.mp.contract.request.huaxi.UpdateOwnerRequest;
import com.jd.mallcoo.custom.mp.contract.request.huaxi.UpdateOwnerStatusRequest;
import com.jd.mallcoo.custom.mpcore.service.custom.HuaXiService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.multipart.MultipartFile;

import java.io.IOException;
import java.io.InputStream;

/**
 * @author liuxiaoqing45
 * @date 2024-05-28
 */
@RestController
@RequestMapping("/HuaXi")
@Api(tags = "华熙集团接口")
public class HuaXiController {

    @Autowired
    private HuaXiService huaXiService;
    /**
     *导入业主
     * @param file
     * @param mallId
     * @return
     * @throws IOException
     */
    @PostMapping("ImportOwner")
    @FileType({"xlsx", "xls"})
    @ApiOperation("导入白名单")
    @CheckPermission({PermissionList.HUA_XI_OWNER,PermissionList.Owner})
    public BizResult importOwner(MultipartFile file, @RequestParam Long mallId) throws IOException {
        if (file == null) {
            throw new BizException(0, "请上传文件");
        }
        InputStream inputStream = file.getInputStream();
        return  huaXiService.importOwner(inputStream, mallId);
    }

    /**
     *获取列表
     * @param request
     * @return
     */
    @PostMapping("GetOwnerList")
    @CheckPermission({PermissionList.HUA_XI_OWNER,PermissionList.Owner})
    public BizResult<Pager<OwnerDto>> getOwnerList(@RequestBody OwnerListRequest request){
        return  huaXiService.getOwnerList(request);
    }


    /**
     * 单个新增
     * @param request
     */
    @PostMapping("UpdateOwner")
    @CheckPermission({PermissionList.HUA_XI_OWNER,PermissionList.Owner})
    public BizResult<OwnerDto> updateOwner(@RequestBody UpdateOwnerRequest request) {
        return  huaXiService.updateOwner(request);
    }
    /**
     * 更新业主状态
     * @param request
     * @return
     */
    @PostMapping("UpdateOwnerStatus")
    @CheckPermission({PermissionList.HUA_XI_OWNER,PermissionList.Owner})
    public BizResult updateOwnerStatus(@RequestBody UpdateOwnerStatusRequest request) {
        return  huaXiService.updateOwnerStatus(request);
    }

    /**
     * 导出业主
     * @param request
     * @return
     */
    @PostMapping("ExportOwner")
    @CheckPermission({PermissionList.HUA_XI_OWNER,PermissionList.Owner})
    public BizResult exportOwner(@RequestBody OwnerListRequest request){
        return  huaXiService.exportOwner(request);
    }

}
