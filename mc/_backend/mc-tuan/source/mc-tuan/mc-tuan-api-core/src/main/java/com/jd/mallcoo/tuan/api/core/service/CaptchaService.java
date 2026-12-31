package com.jd.mallcoo.tuan.api.core.service;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.api.core.client.CommonApiClient;
import com.jd.mallcoo.tuan.api.core.client.request.CheckVCodeRequest;
import com.jd.mallcoo.tuan.api.core.client.request.GetVCodeRequest;
import com.jd.mallcoo.tuan.api.core.client.response.GetVCodeModel;
import com.jd.mallcoo.tuan.api.contract.request.CreateRequest;
import com.jd.mallcoo.tuan.api.contract.response.CreateModel;
import com.jd.mallcoo.tuan.common.enums.CodeEnum;
import com.jd.mallcoo.tuan.common.enums.CommonEnum;
import com.jd.mallcoo.tuan.common.enums.MobileType;
import com.jd.mallcoo.tuan.common.enums.TuanType;
import com.jd.mallcoo.tuan.common.exception.BizException;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.pojo.mongo.GlobalConfig;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 校验验证码
 */
@Service
public class CaptchaService {

    @Autowired
    private TuanQueryService tuanQueryService;
    @Autowired
    private CommonApiClient commonApiClient;

    /**
     * 校验验证码
     *
     * @param request 创建请求
     * @return 创建响应
     */
    public ResultVO<CreateModel> checkCaptcha(CreateRequest request) {
        GlobalConfig config = tuanQueryService.getGlobalConfig(request.getMallId());
        if (config == null) {
            return ResultVOUtil.success();
        }
        if (!config.isCaptch() && !config.isCaptchForFlash() && !config.isCaptchForGroup()) {
            return ResultVOUtil.success();
        }

        boolean needCaptch = false;
        //团购可以使用缓存，因为这边只是判断类型
        TuanOffer tuan = tuanQueryService.getTuan(request.getTuanId(), true);
        needCaptch = switch (CommonEnum.getEnum(tuan.getType(), TuanType.class)) {
            case Common -> config.isCaptch();
            case Flash -> config.isCaptchForFlash();
            case Group -> config.isCaptchForGroup();
            default -> throw new BizException("CheckCaptcha");
        };
        if (!needCaptch) {
            return ResultVOUtil.success();
        }

        if (StringUtils.isBlank(request.getCaptch())) {
            ResponseModel<GetVCodeModel> vcodeResult = newCaptcha(request.getMallId());
            CreateModel model = new CreateModel();
            model.setCaptchKey(vcodeResult.getData().getKeyword());
            model.setCaptch(vcodeResult.getData().getImage());
            return ResultVOUtil.create(CodeEnum.NeedCaptch.getCode(), CodeEnum.NeedCaptch.getDesc(), model);
        }
        CheckVCodeRequest checkRequest = new CheckVCodeRequest();
        checkRequest.setKeyword(request.getCaptchKey());
        checkRequest.setMallId(request.getMallId());
        checkRequest.setScene(MobileType.BuyTuan);
        checkRequest.setType(2);
        checkRequest.setVCode(request.getCaptch());
        ResponseModel<Integer> checkResult = commonApiClient.checkVCodeSS(checkRequest);
        if (checkResult.getCode() != CodeEnum.SUCCESS.getCode()) {
            //校验不通过，生成新的图形验证码
            ResponseModel<GetVCodeModel> vcodeResult = newCaptcha(request.getMallId());
            CreateModel model = new CreateModel();
            model.setCaptchKey(vcodeResult.getData().getKeyword());
            model.setCaptch(vcodeResult.getData().getImage());
            return ResultVOUtil.create(CodeEnum.InvalidCaptch.getCode(), CodeEnum.InvalidCaptch.getDesc(), model);
        }

        return ResultVOUtil.success();
    }

    /**
     * 生成新验证码
     *
     * @param mallId 商场ID
     * @return 验证码响应
     */
    public ResponseModel<GetVCodeModel> newCaptcha(Long mallId) {
        GetVCodeRequest vcodeRequest = new GetVCodeRequest();
        vcodeRequest.setWidth(75);
        vcodeRequest.setHeight(24);
        vcodeRequest.setMallId(mallId);
        vcodeRequest.setScene(MobileType.BuyTuan.getCode());
        vcodeRequest.setType(2);
        return commonApiClient.getVCode(vcodeRequest);
    }
}
