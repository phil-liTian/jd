package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.contract.dto.ljsg.LJSGExpressCardConfigModel;
import com.jd.mallcoo.custom.contract.response.ljsg.LJSGQueryMemberVerifyRes;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.*;
import java.util.concurrent.CompletableFuture;

@Service
public class LuJinShangGuanService extends ServiceBase {

    @Autowired
    private ClientUser clientUser;
    @Autowired
    private ThirdApi trdApiClient;


    public Boolean queryMemberVerify(BaseUserIdRequest request) {

        //查询业主卡配置
        var expressCardConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(
                request.getMallID(), "LJSG_ExpressCardConfig"));
        if (expressCardConfig.getCode() != 1 || expressCardConfig.getData() == null) {
            throw new BizException(-2, "相关配置为空");
        }
        var expressCardConfigModel = com.jd.mallcoo.framework.utils.JsonUtil.parseObject(expressCardConfig.getData().getConfigValue(), LJSGExpressCardConfigModel.class);
        if(expressCardConfigModel == null ){
            throw new BizException(-2, "相关配置为空");
        }

        //查询业主会员信息
        request.setUserId(LoginUtil.getUserId());
        var userCard = getMallcard(request, true);

        var consumeRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("QueryMemberVerify");
            setArgs(new ArrayList<>() {{
                add(userCard.getMobile());
            }});
        }});
        if (consumeRes.getCode() != 1 || consumeRes.getData() == null){
            throw new BizException(0, consumeRes.getMessage());
        }
        var cardRes = consumeRes.getFormatData(LJSGQueryMemberVerifyRes.class);
        if(cardRes == null || StringUtils.isEmpty(cardRes.getIsOwnerMember()) || !cardRes.getIsOwnerMember().equals("true")){
            throw new BizException(0, "非业主会员");
        }

        if(userCard.getCardLevel() >= expressCardConfigModel.getCardLevel()){
            return true;
        }

        if(expressCardConfigModel.getCardTypeID() > 0){
            UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
            updateMallCardRequest.setMallId(request.getMallID());
            updateMallCardRequest.setuId(request.getUserId());
            updateMallCardRequest.setDesc(String.format("业主会员卡等级变更"));
            Map<String, String> map = new HashMap<>();
            map.put("MemberCardConfigID", expressCardConfigModel.getCardTypeID().toString());
            map.put("GraderecordRemark", String.format("定制功能：业主会员更新线上卡等级"));
            updateMallCardRequest.setUpdateDic(map);

            UserBaseResponse<UserLoginCModel> response = clientUser.updateMallCard(updateMallCardRequest);

        }

        return true;
    }


    //region 开卡成功通知事件

    public Boolean openAndBindMallCard(MQOpenOrBindingMallCardModel request) {

        //查询业主卡配置
        var expressCardConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(
                request.MallID, "LJSG_ExpressCardConfig"));
        if (expressCardConfig.getCode() != 1 || expressCardConfig.getData() == null) {
            throw new BizException(-2, "相关配置为空");
        }

        //region 异步 升级
        CompletableFuture.runAsync(() -> {

            //查询业主会员信息
            var consumeRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("QueryMemberVerify");
                setArgs(new ArrayList<>() {{
                    add(request.getMobile());
                }});
            }});
            if (consumeRes.getCode() != 1 || consumeRes.getData() == null){
                throw new BizException(0, consumeRes.getMessage());
            }
            var cardRes = consumeRes.getFormatData(LJSGQueryMemberVerifyRes.class);
            if(cardRes == null || StringUtils.isEmpty(cardRes.getIsOwnerMember()) || !cardRes.getIsOwnerMember().equals("true")){
                throw new BizException(0, "非业主会员");
            }

            var expressCardConfigModel = com.jd.mallcoo.framework.utils.JsonUtil.parseObject(expressCardConfig.getData().getConfigValue(), LJSGExpressCardConfigModel.class);
            if(expressCardConfigModel != null && expressCardConfigModel.getCardTypeID() > 0){
                UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
                updateMallCardRequest.setMallId(request.getMallID());
                updateMallCardRequest.setuId(request.getUID());
                updateMallCardRequest.setDesc(String.format("业主会员卡等级变更"));
                Map<String, String> map = new HashMap<>();
                map.put("MemberCardConfigID", expressCardConfigModel.getCardTypeID().toString());
                map.put("GraderecordRemark", String.format("定制功能：业主会员更新线上卡等级"));
                updateMallCardRequest.setUpdateDic(map);

                UserBaseResponse<UserLoginCModel> response = clientUser.updateMallCard(updateMallCardRequest);

            }
        });
        //endregion

        return true;
    }

    //endregion

}
