package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.request.gh.GHDeletePetRequest;
import com.jd.mallcoo.custom.contract.request.gh.GHGetPetDetailRequest;
import com.jd.mallcoo.custom.contract.request.gh.GHSavePetRequest;
import com.jd.mallcoo.custom.contract.response.gh.GHPetAgreementResponse;
import com.jd.mallcoo.custom.contract.response.gh.GHPetBreedListResponse;
import com.jd.mallcoo.custom.contract.response.gh.GHPetDetailResponse;
import com.jd.mallcoo.custom.contract.response.gh.GHPetListResponse;
import com.jd.mallcoo.custom.contract.response.gh.GHPetTagListResponse;
import com.jd.mallcoo.custom.core.service.custom.GHPetService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 光环集团宠物管理C端接口
 */
@RestController
@RequestMapping("/GHPet")
@Api(tags = "光环集团宠物管理接口")
public class GHPetController extends BaseController {

    @Autowired
    private GHPetService ghPetService;

    @ApiOperation("获取品种列表")
    @PostMapping("/GetBreedList")
    public BizResult<GHPetBreedListResponse> getBreedList(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> ghPetService.getBreedList(x), request);
    }

    @ApiOperation("获取当前会员宠物列表")
    @PostMapping("/GetPetList")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GHPetListResponse> getPetList(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> ghPetService.getPetList(x), request);
    }

    @ApiOperation("添加/编辑宠物")
    @PostMapping("/SavePet")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> savePet(@RequestBody GHSavePetRequest request) {
        return getResult(x -> ghPetService.savePet(x), request);
    }

    @ApiOperation("删除宠物")
    @PostMapping("/DeletePet")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> deletePet(@RequestBody GHDeletePetRequest request) {
        return getResult(x -> ghPetService.deletePet(x), request);
    }

    @ApiOperation("获取宠物管理服务协议")
    @PostMapping("/GetAgreement")
    public BizResult<GHPetAgreementResponse> getAgreement(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> ghPetService.getAgreement(x), request);
    }

    @ApiOperation("获取宠物详情")
    @PostMapping("/GetPetDetail")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GHPetDetailResponse> getPetDetail(@RequestBody GHGetPetDetailRequest request) {
        return getResult(x -> ghPetService.getPetDetail(x), request);
    }

    @ApiOperation("获取标签列表")
    @PostMapping("/GetTagList")
    public BizResult<GHPetTagListResponse> getTagList(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> ghPetService.getTagList(x), request);
    }
}
