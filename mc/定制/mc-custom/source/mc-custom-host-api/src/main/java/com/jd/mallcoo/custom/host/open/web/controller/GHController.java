package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.gh.EncryptCardNoAndCouponIdDto;
import com.jd.mallcoo.custom.contract.dto.gh.OwnerAuthDto;
import com.jd.mallcoo.custom.contract.dto.gh.OwnerInviteDto;
import com.jd.mallcoo.custom.contract.request.gh.*;
import com.jd.mallcoo.custom.contract.request.xtd.BindWeChatDataRequest;
import com.jd.mallcoo.custom.core.service.custom.GHService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * @author liuxiaoqing45
 * @date 2024-08-07
 */
@RestController
@Api(tags = "光环")
@RequestMapping("GH")
public class GHController extends BaseController {
    @Autowired
    private GHService ghService;

    /**
     * 发送短信验证码
     * @return
     */
    @RequestMapping(value = "/SendSmSCode", method = RequestMethod.POST)
    @ApiOperation("获取验证码")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO sendSmSCode(@RequestBody SendSmSCodeRequest request){
        return ghService.sendSmSCode(request);
    }


    /**
     * 业主认证
     * @return
     */
    @RequestMapping(value = "/OwnerAuth", method = RequestMethod.POST)
    @ApiOperation("业主认证")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public  BizResult<OwnerAuthDto> ownerAuth(@RequestBody OwnerAuthRequest request) {
        return ghService.ownerAuth(request);
    }

    /**
     * 接受邀请
     * @return
     */
    @RequestMapping(value = "/AcceptInvite", method = RequestMethod.POST)
    @ApiOperation("接受邀请")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult acceptInvite(@RequestBody AcceptInviteRequest request){
        return ghService.acceptInvite(request);
    }

    /**
     * 邀请记录
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetInviteRecord", method = RequestMethod.POST)
    @ApiOperation("邀请记录")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<OwnerInviteDto>> getInviteRecord(@RequestBody BaseMallIDRequest request) {
        return ghService.getInviteRecord(request);
    }

    /**
     * 判断是否认证业主
     * @param request
     * @return
     */
    @RequestMapping(value = "/IsCheckOwner", method = RequestMethod.POST)
    @ApiOperation("判断是否认证过业主")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult  isCheckOwner(@RequestBody BaseMallIDRequest request){
        return ghService.isCheckOwner(request);
    }


    @RequestMapping(value = "/LocationBeaconHold", method = RequestMethod.POST)
    @ApiOperation("上传蓝牙数据")
    public BizResult  locationBeaconHold(@RequestBody LocationBeaconHoldRequest request){
        return ghService.locationBeaconHold(request);
    }

    /**
     * 获取商户POI
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetShopPOID", method = RequestMethod.POST)
    @ApiOperation("获取商户POI")
    public BizResult   getShopPOID(@RequestBody ShopPOIDRequest request){
        return ghService.getShopPOID(request);
    }
    //region 绿喵
    /**
     * 获取累计能量值
     * @return
     */
    @RequestMapping(value = "/GetTotalPoint", method = RequestMethod.POST)
    @ApiOperation("获取累计能量值")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public  BizResult getTotalPoint(@RequestBody BaseMallIDRequest request){
        return ghService.getTotalPoint(request);
    }

    /**
     * 同步微信步数和经纬度
     * @param request
     * @return
     */
    @PostMapping(value = "/StepSync")
    @ApiOperation("同步微信步数和经纬度")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult stepSync(@RequestBody BindWeChatDataRequest request){
        return  ghService.stepSync(request);
    }
    //endregion

    //region 会员卡号加密

    /**
     * 获取会员卡加密
     * @param request
     * @return
     */
    @PostMapping(value = "/GetEncryptCardNo")
    @ApiOperation("获取会员卡加密")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public  BizResult  getEncryptCardNo(@RequestBody BaseMallIDRequest request){
        return  ghService.getEncryptCardNo(request);
    }
    /**
     * 获取会员卡加密加券码加密
     * @return
     */
    @PostMapping(value = "/GetEncryptCardNoAndCouponId")
    @ApiOperation("获取会员卡加密")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<EncryptCardNoAndCouponIdDto> getEncryptCardNoAndCouponId(@RequestBody EncryptCardNoAndCouponIdRequest request) throws Exception {
        return  ghService.getEncryptCardNoAndCouponId(request);
    }



    /**
     * 获取会员卡加密
     * @param request
     * @return
     */
    @PostMapping(value = "/GetEncryptCardNoV2")
    @ApiOperation("获取会员卡加密")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public  BizResult<EncryptCardNoAndCouponIdDto>  GetEncryptCardNoV2(@RequestBody EncryptCardNoV2Request request) throws Exception {
        return  ghService.GetEncryptCardNoV2(request);
    }
    //endregion
}
