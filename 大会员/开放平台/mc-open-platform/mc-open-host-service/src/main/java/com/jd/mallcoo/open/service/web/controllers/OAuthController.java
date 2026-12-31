package com.jd.mallcoo.open.service.web.controllers;

import com.jd.mallcoo.open.contract.service.*;
import com.jd.mallcoo.open.contract.service.dto.*;
import com.jd.mallcoo.open.core.mongo.open.service.ApiAuthorityService;
import com.jd.mallcoo.open.core.mongo.open.service.OAuthService;
import com.jd.mallcoo.open.core.mongo.open.service.OpenUserService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.StringUtils;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 授权登录、开发者及应用相关接口
 *
 * @author zhangzhiheng19
 */
@RestController
@RequestMapping("/User/OAuth/v1")
public class OAuthController extends BaseController {

    @Autowired
    private OAuthService oAuthService;

    @Autowired
    private ApiAuthorityService apiAuthorityService;

    @Autowired
    private OpenUserService openUserService;

    /**
     * 根据UserID + TPSTID + UserType.SP_Lapp（默认）获取其对应的OpenUser
     * 如果没有，则新增一条，并将新赠的返回
     *
     * @Request request
     */
    @PostMapping("/GetOpenUser/ByTPSTID")
    public BizResult<OpenUserDTO> getOpenUserByCreate(@RequestBody @Validated GetOpenUserByCreateRequest request) {

        return oAuthService.getOpenUserByCreate(request);
    }

    /**
     * 根据UserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）获取其对应的OpenUser
     * 如果没有，则新增一条，并将新增的OpenUser返回
     *
     * @Request request
     */
    @PostMapping("/GetOpenUser/ByDevID")
    public BizResult<OpenUserDTO> getOpenUserByDevID(@RequestBody @Validated GetOpenUserByDevIDRequest request) {

        return oAuthService.getOpenUserByDevID(request);
    }

    /**
     * 根据PublicKey来获取对应的应用信息
     *
     * @Request request
     */
    @PostMapping("/GetApp/ByPubKey")
    public BizResult<OpenAppDTO> getAppByPubKey(@RequestBody @Validated GetAppByPubKeyRequest request) {

        return oAuthService.getAppByPubKey(request);
    }

    /**
     * 根据OpenUserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）获取其对应的User
     *
     * @Request request
     */
    @PostMapping("/GetUser/ByOpenUID")
    public BizResult<OpenUserBriDTO> getUserByOpenUID(@RequestBody @Validated GetUserByOpenUIDRequest request) {

        return oAuthService.getUserByOpenUID(request);
    }

    /**
     * 检查接口权限
     *
     * @Request request
     */
    @PostMapping("/Check/Authority")
    public BizResult<ApiAuthorityDTO> checkAPIAuthority(@RequestBody @Validated CheckAPIAuthorityRequest request) {

        if (!StringUtils.hasLength(request.getApiName())) {
            request.setApiName("/User/OAuth/BaseInfo/");
        }

        return apiAuthorityService.checkApiAuthority(request);
    }

    /**
     * 根据UserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）生成临时票据
     * 如果用户不存在，则新增一条，同时新增Ticket返回
     *
     * @Request request
     */
    @PostMapping("/GetTicket/ByDevID")
    public BizResult<OAuthTempTicketBriDTO> getTicketByDevID(@RequestBody @Validated GetTicketByDevIDRequest request) {

        return oAuthService.getTicketByDevID(request);
    }

    /**
     * 根据UserID + DevID + MallID检查对应的用户是否已做过授权
     *
     * @Request request
     */
    @PostMapping("/Check/IsUserAuthored")
    public BizResult<UserAuthorityBriDTO> checkIsUserAuthored(@RequestBody @Validated GetTicketByDevIDRequest request) {

        return oAuthService.checkIsUserAuthored(request);
    }

    /**
     * 根据OpenUserID获取其对应的OpenUser
     *
     * @Request request
     */
    @PostMapping("/GetOpenUser/ByOpenUid")
    public BizResult<OpenUserDTO> getOpenUserByOpenUid(@RequestBody @Validated GetOpenUserByOpenUidRequest request) {

        return openUserService.getOpenUserByOpenUid(request.getOpenUserId());
    }

    /**
     * 根据OpenUserID列表获取其对应的OpenUser列表
     *
     * @Request request
     */
    @PostMapping("/GetOpenUser/ByOpenUids")
    public BizResult<List<OpenUserDTO>> getOpenUserByOpenUids(@RequestBody @Validated GetOpenUserByOpenUidsRequest request) {

        return openUserService.getOpenUserByOpenUids(request.getOpenUserIdList());
    }

}

