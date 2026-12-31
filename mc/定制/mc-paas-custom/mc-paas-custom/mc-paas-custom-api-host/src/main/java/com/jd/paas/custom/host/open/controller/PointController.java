package com.jd.paas.custom.host.open.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.paas.custom.api.contract.request.RefundCompensateOrderRequest;
import com.jd.paas.custom.api.contract.request.point.GetBonusRequest;
import com.jd.paas.custom.api.contract.response.RefundCompensateOrderDTO;
import com.jd.paas.custom.api.contract.response.point.DycConsumeBonusExt;
import com.jd.paas.custom.api.contract.response.point.GetBonusDTO;
import com.jd.paas.custom.api.core.client.trdHttp.ThirdApi;
import com.jd.paas.custom.api.core.client.trdHttp.dto.AnyRequest;
import com.jd.paas.custom.api.core.client.trdHttp.dto.AnyResponse;
import com.jd.paas.custom.api.core.client.trdHttp.dto.YsTradeInfoModel;
import com.jd.paas.custom.api.core.client.usercenter.ClientUser;
import com.jd.paas.custom.api.core.client.usercenter.dto.*;
import com.jd.paas.custom.api.core.client.yueyun.ClientYueYunCrm;
import com.jd.paas.custom.api.core.client.yueyun.dto.ConsumeBonusDto;
import com.jd.paas.custom.api.core.client.yueyun.dto.TradeScoreRequest;
import com.jd.paas.custom.api.core.client.yueyun.dto.YueYunBaseResponse;
import com.jd.paas.custom.common.utils.EncryptUtil;
import com.jd.paas.custom.common.utils.JsonUtil;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.LoginUtil;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.net.URLDecoder;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Optional;

/**
 * @Author penghaiqing3
 * @Date 2025/3/13 20:23
 * @Desc 消费积分控制器
 */
@RestController
@RequestMapping("/")
@Api(tags = "消费积分控制器")
public class PointController {

    @Autowired
    private ClientUser clientUser;
    @Autowired
    private ClientYueYunCrm clientYueYunCrm;

    @Autowired
    private ThirdApi thirdApi;

    @ApiOperation("消费积分")
    @PostMapping("/Point/GetBonus")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<GetBonusDTO> getBonus(@RequestBody GetBonusRequest request) {
        UserBaseResponse<GetMallCardResponse> mallCardRes = clientUser.getMallCard(new GetMallCardRequest(request.getMallId(), LoginUtil.getUserId(), true));
        if (mallCardRes.getCode() == 1) {
            if (StringUtils.isBlank(mallCardRes.getData().getCardNo())) {
                return new ResultVO<>(0, "会员卡号为空");
            }
        } else if (mallCardRes.getCode() == 403) {
            return new ResultVO<>(403, "您未开通会员卡");
        }
        if(Optional.ofNullable(request.getCustomType()).orElse("").equals("sd")){
            return numberUpConsumeBonus(request, mallCardRes.getData());
        }
        String fn = request.getFN();
        DycConsumeBonusExt extention = new DycConsumeBonusExt();
        extention.setEncrypt(true);
        extention.setEncryptSecret("dyc02012");
        if (extention.isEncrypt()) {
            try {
                fn = URLDecoder.decode(request.getFN(), "UTF-8")
                        .replace("%", "")
                        .replace(" ", "+");
                fn = EncryptUtil.DES64Decrypt(fn, extention.getEncryptSecret(),"PKCS5Padding");
                if (StringUtils.isNotBlank(fn) && fn.split("\\|").length > 2) {
                    fn = fn.split("\\|")[1];
                } else {
                    return new ResultVO<>(0, "解密失败");
                }
            }
            catch (Exception ex)
            {
                return new ResultVO<>(0, "解密失败");
            }

        }
        YueYunBaseResponse<ConsumeBonusDto> consume_ret = clientYueYunCrm.tradeScore(new TradeScoreRequest(fn,mallCardRes.getData().getCardNo()));
        if(consume_ret.getResult_code()!=0)
        {
            return new ResultVO<>(0,consume_ret.getResult_msg());
        }
        return new ResultVO<GetBonusDTO>(1,"",new GetBonusDTO(consume_ret.getData().getScore(),mallCardRes.getData().getBonus()+consume_ret.getData().getScore(),""));
    }

    /**
     * 零售数达-扫码积分
     * @param request
     * @param cardInfo
     * @return
     */
    private ResultVO<GetBonusDTO> numberUpConsumeBonus(GetBonusRequest request, GetMallCardResponse cardInfo) {
        AnyRequest anyRequest = new AnyRequest();
        anyRequest.setMethod("GetConsumeTradeInfo");
        ArrayList<String> args = new ArrayList<>();
        args.add(request.getFN());
        anyRequest.setArgs(args);
        anyRequest.setMallID(request.getMallId());
        AnyResponse anyResponse = thirdApi.AnyMallCard(anyRequest);
        if (anyResponse.getCode() == -1) {
            return new ResultVO<>(0, anyResponse.getMessage());
        }
        if (anyResponse.getCode() != 1) {
            return new ResultVO<>(-2, "二维码有误，请到服务台进行人工积分");
        }
        YsTradeInfoModel ysTradeInfo = JsonUtil.string2Obj(anyResponse.getData(), YsTradeInfoModel.class);
        if (ysTradeInfo == null) {
            return new ResultVO<>(-2, "二维码有误，请到服务台进行人工积分");
        }
        if(ysTradeInfo.getErrno()!=0)
        {
            // 失败
            if (ysTradeInfo.getErrno() == 1)
                return new ResultVO<>(-2, "无效小票，请向商户索取有效积分小票（结账单、销售单、财务联）");
            else if (ysTradeInfo.getErrno() == 2)
                return new ResultVO<>(-2, "网络延时，扫码不成功，请您10分钟后重新扫码获取积分");
            else
                return new ResultVO<>(-2, "未知错误，请联系项目工作人员");
        }
        if (ysTradeInfo.getTotalprice() == 0)
        {
            return new ResultVO<>(-2, "您的消费金额小于1元，不满足积分条件");
        }
        //积分补录
        BonusReplenishRequest bonusReplenishRequest = new BonusReplenishRequest();
        bonusReplenishRequest.setPaymentType(0);
        bonusReplenishRequest.setOrderNo(ysTradeInfo.getTransactionId());
        bonusReplenishRequest.setAmount(ysTradeInfo.getTotalprice());
        bonusReplenishRequest.setShopNo(ysTradeInfo.getShopUid());
        bonusReplenishRequest.setTradeTime(ysTradeInfo.getOrdertime());
        bonusReplenishRequest.setStrMemberCode(cardInfo.getCardNo());
        bonusReplenishRequest.setStrMallId("000001");
        bonusReplenishRequest.setCardNo(cardInfo.getCardNo());
        YueYunBaseResponse<ConsumeBonusDto> replenish_ret = clientYueYunCrm.replenish(bonusReplenishRequest);
        if(replenish_ret.getResult_code()!=0)
        {
            return new ResultVO<>(0,replenish_ret.getResult_msg());
        }
        return new ResultVO<GetBonusDTO>(1,"",new GetBonusDTO(replenish_ret.getData().getScore(),cardInfo.getBonus()+replenish_ret.getData().getScore(),""));
    }
}
