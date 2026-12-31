package com.jd.mallcoo.open.api.web.controllers.mall.v1;

import com.jd.mallcoo.open.api.web.client.user.UserApiClient;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.client.user.request.MemberCardConfigRequest;
import com.jd.mallcoo.open.api.web.client.user.response.MemberCardConfigModel;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.mall.GetCardTypeModel;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.util.ImageUtil;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.ArrayList;
import java.util.List;

/**
 * 商场会员卡接口
 */
@Api(tags = "商场会员卡接口")
@RestController
@RequestMapping("Mall/Card/v1")
public class CardController extends BaseController {

    @Autowired
    private UserApiClient userApiClient;

    /**
     * 获取商场会员卡列表 单日13000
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
            cardTypeModel.setCardLevel(c.getCardLevel());
            cardList.add(cardTypeModel);
        }

        return ResponseBuilder.create(ClientCode.SUCCESS, cardList);
    }
}