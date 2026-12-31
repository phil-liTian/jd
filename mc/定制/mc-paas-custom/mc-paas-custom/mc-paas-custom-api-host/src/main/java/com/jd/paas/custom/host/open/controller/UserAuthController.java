package com.jd.paas.custom.host.open.controller;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.api.contract.request.CardIdCheckRequest;
import com.jd.paas.custom.api.contract.response.CardIdCheckDTO;
import com.jd.paas.custom.api.contract.response.IsPassIdCheckDTO;
import com.jd.paas.custom.api.core.client.custom.ClientPaasCustom;
import com.jd.paas.custom.api.core.client.custom.dto.PersonalCheckRequest;
import com.jd.paas.custom.api.core.client.custom.dto.PersonalCheckResponse;
import com.jd.paas.custom.api.core.client.usercenter.ClientUser;
import com.jd.paas.custom.api.core.client.usercenter.dto.GetUserRequest;
import com.jd.paas.custom.api.core.client.usercenter.dto.UserBaseResponse;
import com.jd.paas.custom.api.core.client.usercenter.dto.UserCModel;
import com.jd.paas.custom.api.core.client.yueyun.ClientYueYunCrm;
import com.jd.paas.custom.api.core.client.yueyun.dto.*;
import com.jd.paas.custom.api.core.service.CustomPageService;
import com.jd.paas.custom.common.utils.DESUtil;
import com.jd.paas.custom.common.utils.MyStrUtil;
import com.jd.paas.custom.common.utils.RsaUtil;
import com.jd.paas.custom.pojo.mongo.page.PageModule;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.LoginUtil;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;
import java.security.PrivateKey;

/**
 * @Author penghaiqing3
 * @Date 2025/3/7 16:28
 * @Desc 用户认证相关
 */
@RestController
@Api(tags = "认证C端接口")
public class UserAuthController {
    @Autowired
    private ClientPaasCustom clientPaasCustom;

    @Autowired
    private ClientYueYunCrm clientYueYunCrm;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private CustomPageService customPageService;

    private final String RsaPrivateKey = "-----BEGIN RSA PRIVATE KEY-----\n" +
            "MIIEpAIBAAKCAQEAglIQhgy161AqQYpM42VTcdz00Yk436LEBpdwbde5unvqwrHU\n" +
            "k/KwCfHLBGnNeaq9n0FhaehhVBnHwUQOTzQZ87hWWX1k9gJCHPDv4y8QZyEO2kqL\n" +
            "XHtY0teKpNz0xxb8fGUAVOMIe3A/co7SLCTy4eOjgZdcOYMgEHUgMUpvClqlv3B4\n" +
            "y2Dj9fUTZ30MzRL1pvCQ+L+GoH8dYWf7siHoCFL6HILWmkNoCZsw1BtZFTqz8wBB\n" +
            "+fc+/+eOrTnGGEGmZI2xx7fOmMBx3xbm0YOFrNhpXEY9Sp/S15nb49Q9TocV+FON\n" +
            "qow/Po61jzECP7h55JR270YPM5Fc76SiSuvFvQIDAQABAoIBACSsBy5RoVeoZVuw\n" +
            "GVbcCpE+Bj54iOKVoOfh8adXT1Jk0HkdJZ7EajlCK0kApOuZ2mZYNZth4xGRd56x\n" +
            "Ef3DwZHNy66/FIwNsqEGQ9sAQXNj4BQZagIKS8J5GPCvpMnpc/9lRKSehqKFwbTw\n" +
            "77+wXhCmyDoNZ8xfU8SN0RNNyNV2pXAfTwfGPGCPxcc6OAJZll+nzKQhYfLmpZtt\n" +
            "qZEalTXnqPWLRwxGRBMIGU4VlIusqxA4ltL028IwyRCaDbKHIvaVNkwsjHE5ZDjj\n" +
            "ojEM0EHAqrIuUoCAzCrzZcn8Nnu7212KjqpH3ylnPVnXQMBdSxR4I4lHccQJJkm8\n" +
            "0sR1JwECgYEA9PJfKSZ/rZBYeySHnNf/XxeF/PlnHlNqtp8mD07FLfnW5K3EkKDH\n" +
            "Nz9auqV81xuptXlfOrWxB2VxHoe3Pl71KaLbnEp+bIScomxXha4ITp/ENBigslce\n" +
            "YppVSg4tdLZLxOewYEbrKhSBt+CGxgAV3PkFfUgpFX4n5QnIfe2KHp0CgYEAiDOH\n" +
            "iVkDsRG9C29oKdk8cd5QyE2p49BAEKpkR6Iv6dRWZdETVIAr7HnLBUveaKNKcFFS\n" +
            "h1eoNaxVk81nPDqbHk/PgA0NELWVFwRBBC32L4wbubx0stzOMWpxnkflIdMjs/3t\n" +
            "KX2irEJPTjwUcoCSUu+RMjapG2t3mFcWr8V3CaECgYEAsm0XKoeTu9+IxHLwoiyp\n" +
            "JiChhow6NFn5QvwdIktz0LDMe5mktOGZHEJ3GbzQenT5I2s9Fiwhv0yCoQWlUraj\n" +
            "CWhLZsbQ3sWev6YB/yute3Bf4L8L170kMhlQBXjcXcco3E8VKJygUu/LKiFQq0yG\n" +
            "oId5GzCEVNanwuxkcm6lDPUCgYAO3RC9fGlauYTX6qCDcKGYC5rlQRR5OBDFwNKQ\n" +
            "vrJb4kBLfDWP0yz38ZKmUVFEOg21lCpdesNwmA3+wzuw5vRmqm8KmmICoM5UZLJz\n" +
            "slBbf/7GljpmCpK18dfUXiQzPMd4rQ1kqcFG6zWcZBIXLNDLHDnMMQrjYyb6CQcA\n" +
            "x5vmAQKBgQC5xj9Jce6JZBwozPrelNQ6C2kS9q6D8OqfTH8C1KgTHzjhyWfgdT22\n" +
            "1A/yPaWyFxTbSJC5Ryr7Us45u6bw5M92olhKeYX15gjldoCzxwz4G/Diz5Gxd3jl\n" +
            "8nAGy9ouWa/qeiwL2/a2OOwB4mHorMTXcsMaTe/dTRXgTtnvYi8zaQ==\n" +
            "-----END RSA PRIVATE KEY-----";

    /**
     * 认证状态查询
     *
     * @param request
     * @return
     */
    @PostMapping("/CYDYC/IsPassIdCheck")
    @ApiOperation("认证状态查询")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<IsPassIdCheckDTO> passIdCheck(@RequestBody BaseMallIdRequest request) {
        UserBaseResponse<UserCModel> user_res = clientUser.getUser(new GetUserRequest(request.getMallId(), LoginUtil.getUserId()));
        if (user_res.getCode() != 1)
            return new ResultVO<>(0, "用户不存在");
        YueYunBaseResponse<UnionMemberInfoDto> ret = clientYueYunCrm.getUnionMemberInfo(new UnionMemberInfoRequest("0", user_res.getData().getMobile()));
        if (ret.getResult_code() != 0) {
            return new ResultVO<>(ret.getResult_code(), ret.getResult_msg());
        }
        IsPassIdCheckDTO isPassIdCheckDTO = new IsPassIdCheckDTO();
        isPassIdCheckDTO.setIsPass(ret.getData().getValidated() != null && ret.getData().getValidated() == 1);
        isPassIdCheckDTO.setName(MyStrUtil.maskName(ret.getData().getName()));
        isPassIdCheckDTO.setIdNo(null);
        return new ResultVO<>(isPassIdCheckDTO);
    }

    /**
     * 身份认证
     *
     * @param request
     * @return
     */
    @PostMapping("/CYDYC/GetIdCheck")
    @ApiOperation("认证状态查询")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<CardIdCheckDTO> cardIdCheck(@RequestBody CardIdCheckRequest request) {
        if (request.isCheckMember() && StringUtils.isBlank(request.getCardNo())) {
            return new ResultVO<>(-1, "会员卡号不存在");
        }
        PersonalCheckRequest personalCheckRequest = new PersonalCheckRequest();
        request.setName(decryptData(request.getName()));
        request.setIdCard(decryptData(request.getIdCard()));
        personalCheckRequest.setUserName(request.getName());
        personalCheckRequest.setIdCard(request.getIdCard());
        PersonalCheckResponse checkResponse = clientPaasCustom.idCardCheck(personalCheckRequest);
        if (checkResponse.getCode() != 0)
            return new ResultVO<>(checkResponse.getCode(), checkResponse.getMessage());
        // 认证成功（更新姓名及认证状态）
        if (!request.isCheckMember()) {
            return new ResultVO<>(1, "认证成功");
        }
        YueYunBaseResponse<UpdateMemberNameDto> updateName_res = clientYueYunCrm.updateMemberName(new UpdateMemberNameRequest(request.getName(), request.getCardNo()));
        if (updateName_res.getResult_code() != 0)
            return new ResultVO<>(updateName_res.getResult_code(), updateName_res.getResult_msg());
        YueYunBaseResponse validatedResponse = clientYueYunCrm.updateMemberValidated(new UpdateMemberValidatedRequest("1", request.getIdCard(), request.getName(), request.getCardNo()));
        if (validatedResponse.getResult_code() != 0)
            return new ResultVO<>(validatedResponse.getResult_code(), validatedResponse.getResult_msg());
        CardIdCheckDTO cardIdCheckDTO = new CardIdCheckDTO();
        cardIdCheckDTO.setCode(checkResponse.getCode() + "");
        cardIdCheckDTO.setResult_code(cardIdCheckDTO.getCode());
        cardIdCheckDTO.setResultCode(cardIdCheckDTO.getCode());
        cardIdCheckDTO.setResultMsg(checkResponse.getMessage());

        return new ResultVO<>(1, "", cardIdCheckDTO);
    }


    private String decryptData(String encryptedData) {
        try {
            // 从前端传入的私钥字符串加载私钥对象
            PrivateKey privateKey = RsaUtil.loadPrivateKey(RsaPrivateKey);
            // 使用私钥解密数据
            return RsaUtil.decrypt(encryptedData, privateKey);
        } catch (Exception e) {
            return encryptedData;
        }
    }

    /**
     * 网易年度账单
     * @param request
     * @return
     */
    @PostMapping("/UserAuth/NetEaseBill")
    @ApiOperation("网易账单H5")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<String> netEaseBill(@RequestBody BaseMallIdRequest request) {
        UserBaseResponse<UserCModel> user_res = clientUser.getUser(new GetUserRequest(request.getMallId(), LoginUtil.getUserId()));
        if(user_res.getCode()!=1)
            return new ResultVO<>(0,user_res.getMessage());
        String encrypt = DESUtil.encrypt(user_res.getData().getMobile(), "wER+fPX9WVE=");
        if(StringUtils.isEmpty(encrypt)){
            return new ResultVO<>(0,"加密失败");
        }
        // 获取跳转链接
        PageModule netEaseBill = customPageService.getModule("NetEaseBill");
        if(CollectionUtils.isEmpty(netEaseBill.getElementList())
            || netEaseBill.getElementList().get(0).getLinkConfig()==null
            || StringUtils.isEmpty(netEaseBill.getElementList().get(0).getLinkConfig().getUrl()))
        {
            return new ResultVO<>(0,"未配置跳转地址,NetEaseBill");
        }
        return new ResultVO<>(netEaseBill.getElementList().get(0).getLinkConfig().getUrl() + URLEncoder.encode(encrypt, StandardCharsets.UTF_8));
    }
}
