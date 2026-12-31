package com.jd.mallcoo.open.api.web.controllers.mall.v1;

import com.jd.mallcoo.open.api.web.client.mall.MallClient;
import com.jd.mallcoo.open.api.web.client.mall.request.MallApplicationRequest;
import com.jd.mallcoo.open.api.web.client.mall.response.MallApplicationResponse;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.client.user.UserApiClient;
import com.jd.mallcoo.open.api.web.client.user.request.MemberCardConfigRequest;
import com.jd.mallcoo.open.api.web.client.user.response.MemberCardConfigModel;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.mall.CreateMallApplicationModel;
import com.jd.mallcoo.open.api.web.model.mall.GetCardTypeModel;
import com.jd.mallcoo.open.api.web.model.mall.MallApplicationParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.util.ImageUtil;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.io.UnsupportedEncodingException;
import java.net.URLDecoder;
import java.util.ArrayList;
import java.util.List;

/**
 * 商场接口
 */
@Api(tags = "商场接口")
@RestController
@RequestMapping("Mall/V1")
public class MallController extends BaseController {

    @Autowired
    private UserApiClient userApiClient;

    @Autowired
    private MallClient mallClient;

    /**
     * 获取商场详情
     * @return 商场详情
     */
    @ApiOperation("获取商场详情")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/Detail")
    public APIResponse<Void> getDetail() {
        return null;
    }

    /**
     * 获取商场会员卡列表
     * @return 会员卡类型列表
     */
    @ApiOperation("获取商场会员卡列表")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/CardTypeList")
    public APIResponse<List<GetCardTypeModel>> getCardTypeList() {
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (List<GetCardTypeModel>) null);
        }

        MemberCardConfigRequest request = new MemberCardConfigRequest();
        request.setMallID(basicInfo.getMallID());
        List<MemberCardConfigModel> cardListResult = userApiClient.getMemberCardConfig(request);

        if (cardListResult == null || cardListResult.isEmpty()) {
            return ResponseBuilder.create(ClientCode.DATA_IS_NULL, (List<GetCardTypeModel>) null);
        }

        List<GetCardTypeModel> cardList = new ArrayList<>();
        for (var c : cardListResult) {
            GetCardTypeModel cardTypeModel = new GetCardTypeModel();
            cardTypeModel.setMallCardTypeID(c.getId());
            cardTypeModel.setMallCardName(c.getTitle());
            cardTypeModel.setCardCode(c.getCode());
            cardTypeModel.setPhoto(ImageUtil.getPhotoByUrl(c.getPhoto()));
            cardTypeModel.setIsDefault(c.getIsDefault());
            cardList.add(cardTypeModel);
        }

        return ResponseBuilder.create(ClientCode.SUCCESS, cardList);
    }

    /**
     * 创建商场申请工单
     * @param param 参数
     * @return 创建结果
     */
    @ApiOperation("创建商场申请工单")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Create/MallApplication")
    public APIResponse<CreateMallApplicationModel> createMallApplication(
            @RequestBody @Validated MallApplicationParam param) {
        if (param == null || param.getMallName() == null || param.getMallName().trim().isEmpty() ||
                param.getPrivateCRMMallID() == null || param.getMainMallID() == null || param.getMainMallID().trim().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (CreateMallApplicationModel) null);
        }

        try {
            var basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (CreateMallApplicationModel) null);
            }
            if (basicInfo.getOrgType() == null || basicInfo.getOrgType() != 1) {
                return ResponseBuilder.create(ClientCode.NOT_PERMISSION, (CreateMallApplicationModel) null);
            }

            String mallName = param.getMallName();
            try {
                mallName = URLDecoder.decode(param.getMallName(), "UTF-8");
            } catch (UnsupportedEncodingException e) {
                logger.error("解码商场名称失败", e);
            }

            MallApplicationRequest request = new MallApplicationRequest();
            request.setMallName(mallName);
            request.setPrivateCRMMallID(param.getPrivateCRMMallID());
            request.setMainID(param.getMainMallID());
            request.setCreatorID(0L);
            request.setCreator("开放平台接口:" + basicInfo.getAppID());

            ResultVO<MallApplicationResponse> res = mallClient.createMallApplication(request);

            if (res == null) {
                return ResponseBuilder.create(ClientCode.FAIL,
                        (CreateMallApplicationModel) null, "创建商场工单失败:服务调用失败");
            }

            if (res.code == null || res.code != 1 || res.data == null) {
                if (res.code != null && res.code == 3 && res.data != null
                        && res.data.getMallID() != null && res.data.getMallID() > 0) {
                    CreateMallApplicationModel resultData = new CreateMallApplicationModel(res.data.getMallID());
                    return ResponseBuilder.create(ClientCode.MALL_NAME_IS_EXIST, resultData, "创建商场工单失败:" + res.msg);
                } else {
                    return ResponseBuilder.create(ClientCode.FAIL, (CreateMallApplicationModel) null, "创建商场工单失败:" + res.msg);
                }
            }

            CreateMallApplicationModel result = new CreateMallApplicationModel(res.data.getMallID());
            return ResponseBuilder.create(ClientCode.SUCCESS, result);
        } catch (Exception ex) {
            logger.error("创建商场申请工单异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR,
                    (CreateMallApplicationModel) null,
                    "接口异常:" + ex.getMessage());
        }
    }
}
