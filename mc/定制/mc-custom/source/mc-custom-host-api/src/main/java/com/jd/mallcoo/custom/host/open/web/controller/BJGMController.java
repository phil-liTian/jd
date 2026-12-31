package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.dto.bjgm.*;
import com.jd.mallcoo.custom.core.service.custom.BJGMService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import javax.annotation.Resource;
import java.util.List;

@RestController
@RequestMapping("BJGM")
@Api(tags = "北京国贸定制接口")
public class BJGMController extends BaseController {
    @Resource
    private BJGMService bjgmService;

    @PostMapping("NEW_GetTicketType")
    public BizResult<List<NEW_GetTicketTypeResponse>> NEW_GetTicketType(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> bjgmService.NEW_GetTicketType(x), request);
    }

    @PostMapping("NEW_GetTicketBonusType")
    public BizResult<List<NEW_GetTicketBonusTypeResponse>> NEW_GetTicketBonusType(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> bjgmService.NEW_GetTicketBonusType(x), request);
    }

    @PostMapping("NEW_GetTicketCatalogType")
    public BizResult<List<NEW_GetTicketCatalogTypeResponse>> NEW_GetTicketCatalogType(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> bjgmService.NEW_GetTicketCatalogType(x), request);
    }

    @PostMapping("NEW_GetTicketList")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<NEW_GetTicketListResponse>> NEW_GetTicketList(@RequestBody NEW_GetTicketListRequest request) {
        return getResult(x -> bjgmService.NEW_GetTicketList(x), request);
    }
    @PostMapping("GM_GetVipTicketNum")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<GM_GetVipTicketNumResponse>> GM_GetVipTicketNum(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> bjgmService.GM_GetVipTicketNum(x), request);
    }

    @PostMapping("NEW_GetTicketDdetail")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<NEW_GetTicketDdetailResponse> NEW_GetTicketDdetail(@RequestBody NEW_GetTicketDdetailRequest request) {
        return getResult(x -> bjgmService.NEW_GetTicketDdetail(x), request);
    }

    @PostMapping("NEW_GiftCollection")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> NEW_GiftCollection(@RequestBody NEW_GiftCollectionRequest request) {
        return getResult(x -> bjgmService.NEW_GiftCollection(x), request);
    }

    @PostMapping("NEW_BonusOfGift")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> NEW_BonusOfGift(@RequestBody NEW_BonusOfGiftRequest request) {
        return getResult(x -> bjgmService.NEW_BonusOfGift(x), request);
    }


    @PostMapping("NEW_GetCollectedList")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<NEW_GetCollectedListResponse>> NEW_GetCollectedList(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> bjgmService.NEW_GetCollectedList(x), request);
    }

    @PostMapping("ShopList")
//    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<ShopData>> ShopList(@RequestBody ShopListRequest request) {
        return getResult(x -> bjgmService.ShopList(x), request);
    }

    @PostMapping("GM_GetRegionList")
//    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<Region>> GM_GetRegionList(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> bjgmService.GM_GetRegionList(x), request);
    }

    @PostMapping("GM_GetCatalogList")
//    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<Catalog>> GM_GetCatalogList(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> bjgmService.GM_GetCatalogList(x), request);
    }

    @PostMapping("GM_GetFloorList")
//    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<Floor>> GM_GetFloorList(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> bjgmService.GM_GetFloorList(x), request);
    }

    @PostMapping("GetUpCondition")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetUpConditionResponse> GetUpCondition(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> bjgmService.GetUpCondition(x), request);
    }

    @PostMapping("GM_GetTicketList")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<TicketResponse> GM_GetTicketList(@RequestBody GM_GetTicketListRequest request) {
        return getResult(x -> bjgmService.GM_GetTicketList(x), request);
    }

    @PostMapping("GM_GetTicketDetails")
//    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GM_GetTicketDetailsResponse> GM_GetTicketDetails(@RequestBody GM_GetTicketDetailsRequest request) {
        return getResult(x -> bjgmService.GM_GetTicketDetails(x), request);
    }

    @PostMapping("GetMemberByCardNo2")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetMemberByCardNoResponse> GetMemberByCardNo2(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> bjgmService.GetMemberByCardNo2(x), request);
    }

    @PostMapping("VipBuffetBonus_MK")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> VipBuffetBonus_MK(@RequestBody VipBuffetBonus_MKRequest request) {
        return getResult(x -> bjgmService.VipBuffetBonus_MK(x), request);
    }

    @PostMapping("GetVipBuffetBonusList")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<GetVipBuffetBonusListResponse>> GetVipBuffetBonusList(@RequestBody GetVipBuffetBonusListRequest request) {
        return getResult(x -> bjgmService.GetVipBuffetBonusList(x), request);
    }

    @PostMapping("GetTicketPayGave")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<String> GetTicketPayGave(@RequestBody GetTicketPayGaveRequest request) {
        return getResult(x -> bjgmService.GetTicketPayGave(x), request);
    }

    @PostMapping("VipTicketPayGave")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<String> VipTicketPayGave(@RequestBody VipTicketPayGaveRequest request) {
        return getResult(x -> bjgmService.VipTicketPayGave(x), request);
    }

    /**
     * 实名认证状态查询接口
     * @param request
     * @return
     */
    @PostMapping("realNameStatus")
    @ApiOperation("实名认证状态查询")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> realNameStatus(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> bjgmService.realNameStatus(x), request);
    }

    /**
     * 实名认证接口
     * @param request
     * @return
     */
    @PostMapping("realNameVerify")
    @ApiOperation("实名认证")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> realNameVerify(@RequestBody RealNameVerifyRequest request) {
        return getResult(x -> bjgmService.realNameVerify(x), request);
    }
}
