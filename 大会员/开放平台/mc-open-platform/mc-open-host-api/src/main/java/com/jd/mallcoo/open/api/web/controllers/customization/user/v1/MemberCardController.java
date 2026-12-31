package com.jd.mallcoo.open.api.web.controllers.customization.user.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.customization.user.GetMemberCardInfoModel;
import com.jd.mallcoo.open.api.web.model.customization.user.GetMemberCardInfoParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.customization.MemberCardService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 会员卡相关信息
 */
@Api(tags = "会员卡相关信息")
@RestController
@RequestMapping("Customization/User/MemberCard/V1")
public class MemberCardController extends BaseController {

    @Autowired
    private MemberCardService memberCardService;

    /**
     * 根据手机号或者会员卡号查询对应卡等级和折扣率
     *
     * @param param 参数
     * @return 会员卡信息
     */
    @ApiOperation("根据手机号或者会员卡号查询对应卡等级和折扣率")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByMobileOrMallCardNo")
    public APIResponse<GetMemberCardInfoModel> getByMobileOrMallCardNo(
            @RequestBody @Validated GetMemberCardInfoParam param) {
        try {
            // 参数判断
            if (param == null) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (GetMemberCardInfoModel) null);
            }

            if (StringUtils.isBlank(param.getMobile()) && StringUtils.isBlank(param.getMallCardNo())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (GetMemberCardInfoModel) null);
            }

            // 获取基础信息
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (GetMemberCardInfoModel) null);
            }

            // 调用服务
            return memberCardService.getMemberInfoByMobileOrMallCardNo(param, basicInfo.getMallID());

        } catch (Exception ex) {
            logger.error("查询会员卡信息异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, (GetMemberCardInfoModel) null, "接口异常:" + ex.getMessage());
        }
    }
}
