package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.host.mp.web.advice.FileType;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.gh.GreenConventionShopDto;
import com.jd.mallcoo.custom.mp.contract.dto.gh.InviteRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.huexi.OwnerDto;
import com.jd.mallcoo.custom.mp.contract.request.gh.GreenConventionShopListRequest;
import com.jd.mallcoo.custom.mp.contract.request.gh.InviteRecordRequest;
import com.jd.mallcoo.custom.mp.contract.request.huaxi.OwnerListRequest;
import com.jd.mallcoo.custom.mp.contract.request.huaxi.UpdateOwnerRequest;
import com.jd.mallcoo.custom.mp.contract.request.huaxi.UpdateOwnerStatusRequest;
import com.jd.mallcoo.custom.mpcore.service.custom.GHService;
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
 * @date 2024-08-07
 */
@RestController
@RequestMapping("/GH")
@Api(tags = "光环接口")
public class GHController {

    @Autowired
    private GHService ghService;

    //region 业主认证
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
    @CheckPermission(PermissionList.Owner)
    public BizResult importOwner(MultipartFile file, @RequestParam Long mallId) throws IOException {
        if (file == null) {
            throw new BizException(0, "请上传文件");
        }
        InputStream inputStream = file.getInputStream();
        return  ghService.importOwner(inputStream, mallId);
    }

    /**
     *获取列表
     * @param request
     * @return
     */
    @PostMapping("GetOwnerList")
    @CheckPermission(PermissionList.Owner)
    public BizResult<Pager<OwnerDto>> getOwnerList(@RequestBody OwnerListRequest request){
        return  ghService.getOwnerList(request);
    }


    /**
     * 单个新增
     * @param request
     */
    @PostMapping("UpdateOwner")
    @CheckPermission(PermissionList.Owner)
    public BizResult<OwnerDto> updateOwner(@RequestBody UpdateOwnerRequest request) {
        return  ghService.updateOwner(request);
    }
    /**
     * 更新业主状态
     * @param request
     * @return
     */
    @PostMapping("UpdateOwnerStatus")
    @CheckPermission(PermissionList.Owner)
    public BizResult updateOwnerStatus(@RequestBody UpdateOwnerStatusRequest request) {
        return  ghService.updateOwnerStatus(request);
    }

    /**
     * 导出业主
     * @param request
     * @return
     */
    @PostMapping("ExportOwner")
    @CheckPermission(PermissionList.Owner)
    public BizResult exportOwner(@RequestBody OwnerListRequest request){
        return  ghService.exportOwner(request);
    }
    //endregion

    //region 邀请列表
    @PostMapping("GetInviteRecordList")
    @CheckPermission(PermissionList.Owner)
    public  BizResult<Pager<InviteRecordDto>>  getInviteRecordList(@RequestBody InviteRecordRequest request){
        return  ghService.getInviteRecordList(request);
    }
    //endregion
    //region 绿色公约商户
    @PostMapping("GetGreenConventionShopList")
    public BizResult<Pager<GreenConventionShopDto>> getGreenConventionShopList(@RequestBody GreenConventionShopListRequest request)
    {
        return  ghService.getGreenConventionShopList(request);
    }
    //endregion
}
