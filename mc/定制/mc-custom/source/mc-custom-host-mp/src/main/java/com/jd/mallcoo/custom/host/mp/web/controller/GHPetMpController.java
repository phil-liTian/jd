package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.request.gh.pet.*;
import com.jd.mallcoo.custom.mp.contract.response.gh.pet.*;
import com.jd.mallcoo.custom.mpcore.service.custom.GHPetMpService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.multipart.MultipartFile;

import java.io.IOException;

/**
 * 光环集团宠物管理后台接口
 */
@RestController
@RequestMapping("/GHPet")
@Api(tags = "光环集团宠物管理后台接口")
public class GHPetMpController extends BaseController {

    @Autowired
    private GHPetMpService ghPetMpService;

    @ApiOperation("分页查询宠物列表")
    @PostMapping("/QueryPetList")
    @CheckPermission(PermissionList.GH_PET_VIEW)
    public BizResult<GHMpPetListResponse> queryPetList(@RequestBody GHQueryPetListRequest request) {
        return getResult(x -> ghPetMpService.queryPetList(x), request);
    }

    @ApiOperation("获取品种列表")
    @PostMapping("/GetBreedList")
    public BizResult<GHMpBreedListResponse> getBreedList(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> ghPetMpService.getBreedList(x), request);
    }

    @ApiOperation("保存品种")
    @PostMapping("/SaveBreed")
    @CheckPermission(PermissionList.GH_PET_BREED_MANAGE)
    public BizResult<Boolean> saveBreed(@RequestBody GHSaveBreedRequest request) {
        return getResult(x -> ghPetMpService.saveBreed(x), request);
    }

    @ApiOperation("删除品种")
    @PostMapping("/DeleteBreed")
    @CheckPermission(PermissionList.GH_PET_BREED_MANAGE)
    public BizResult<Boolean> deleteBreed(@RequestBody GHDeleteBreedRequest request) {
        return getResult(x -> ghPetMpService.deleteBreed(x), request);
    }

    @ApiOperation("获取标签列表")
    @PostMapping("/GetTagList")
    public BizResult<GHPetTagListResponse> getTagList(@RequestBody BaseMallIDRequest request) {
        GHPetTagListResponse response = new GHPetTagListResponse();
        response.setList(ghPetMpService.getTagList(request));
        return new BizResult<>(response);
    }

    @ApiOperation("保存标签")
    @PostMapping("/SaveTag")
    @CheckPermission(PermissionList.GH_PET_TAG_MANAGE)
    public BizResult<Boolean> saveTag(@RequestBody GHSavePetTagRequest request) {
        return getResult(x -> ghPetMpService.saveTag(x), request);
    }

    @ApiOperation("删除标签")
    @PostMapping("/DeleteTag")
    @CheckPermission(PermissionList.GH_PET_TAG_MANAGE)
    public BizResult<Boolean> deleteTag(@RequestBody GHDeletePetTagRequest request) {
        return getResult(x -> ghPetMpService.deleteTag(x), request);
    }

    @ApiOperation("获取协议")
    @PostMapping("/GetAgreement")
    public BizResult<GHMpAgreementResponse> getAgreement(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> ghPetMpService.getAgreement(x), request);
    }

    @ApiOperation("保存协议")
    @PostMapping("/SaveAgreement")
    @CheckPermission(PermissionList.GH_PET_AGREEMENT_EDIT)
    public BizResult<Boolean> saveAgreement(@RequestBody GHSaveAgreementRequest request) {
        return getResult(x -> ghPetMpService.saveAgreement(x), request);
    }

    @ApiOperation("批量导入品种")
    @PostMapping("/ImportBreeds")
    @CheckPermission(PermissionList.GH_PET_BREED_MANAGE)
    public BizResult<Boolean> importBreeds(MultipartFile file, @RequestParam Long mallID) throws IOException {
        if (file == null) {
            throw new BizException(0, "请上传文件");
        }
        return new BizResult<>(ghPetMpService.importBreeds(file.getInputStream(), mallID));
    }

    @ApiOperation("导出宠物列表到下载中心")
    @PostMapping("/ExportPetList")
    @CheckPermission(PermissionList.GH_PET_EXPORT)
    public BizResult<Boolean> exportPetList(@RequestBody GHQueryPetListRequest request) {
        return getResult(x -> ghPetMpService.exportPetList(x), request);
    }
}
