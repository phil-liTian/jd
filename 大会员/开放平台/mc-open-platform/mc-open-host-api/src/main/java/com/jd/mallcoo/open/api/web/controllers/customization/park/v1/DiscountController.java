package com.jd.mallcoo.open.api.web.controllers.customization.park.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.customization.park.DzMemberRight;
import com.jd.mallcoo.open.api.web.model.customization.park.DzMemberRightsParam;
import com.jd.mallcoo.open.api.web.model.customization.park.UseDzMemberRightParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.customization.DzDiscountService;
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
 * 第三方优惠
 */
@Api(tags = "第三方优惠")
@RestController
@RequestMapping("Customization/Discount/V1")
public class DiscountController extends BaseController {

    @Autowired
    private DzDiscountService dzDiscountService;

    /**
     * 获取会员权益
     *
     * @param param 参数
     * @return 会员权益
     */
    @ApiOperation("获取会员权益")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetMemberRight")
    public APIResponse<DzMemberRight> getMemberRight(@RequestBody @Validated DzMemberRightsParam param) {
        try {
            if (param == null) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (DzMemberRight) null);
            }

            if (StringUtils.isBlank(param.getCardNo()) && StringUtils.isBlank(param.getMobile())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (DzMemberRight) null, "参数异常：会员卡号和手机号必须二选一");
            }

            if (StringUtils.isBlank(param.getParkCode())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (DzMemberRight) null, "参数异常：车场编号为空");
            }

            if (StringUtils.isBlank(param.getPlateNo())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (DzMemberRight) null, "参数异常：车牌号为空");
            }

            // 获取基础信息
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (DzMemberRight) null);
            }

            // 调用服务获取会员权益
            return dzDiscountService.getMemberRight(
                    basicInfo.getMallID(),
                    param.getCardNo(),
                    param.getMobile(),
                    param.getParkCode(),
                    param.getPlateNo()
            );

        } catch (Exception ex) {
            logger.error("获取会员权益异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, (DzMemberRight) null, "接口异常:" + ex.getMessage());
        }
    }

    /**
     * 核销会员权益
     *
     * @param param 参数
     * @return 核销结果
     */
    @ApiOperation("核销会员权益")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/UseMemberRight")
    public APIResponse<Void> useMemberRight(@RequestBody @Validated UseDzMemberRightParam param) {
        try {
            if (param == null) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
            }

            if (StringUtils.isBlank(param.getRightID())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常：权益ID");
            }

            if (StringUtils.isBlank(param.getCardNo()) && StringUtils.isBlank(param.getMobile())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常：会员卡号和手机号必须二选一");
            }

            if (StringUtils.isBlank(param.getParkCode())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常：车场编号为空");
            }

            // 获取基础信息
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
            }

            // 调用服务核销会员权益
            return dzDiscountService.useMemberRight(
                    basicInfo.getMallID(),
                    param.getCardNo(),
                    param.getMobile(),
                    param.getRightID(),
                    param.getParkCode()
            );

        } catch (Exception ex) {
            logger.error("核销会员权益异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }
}
