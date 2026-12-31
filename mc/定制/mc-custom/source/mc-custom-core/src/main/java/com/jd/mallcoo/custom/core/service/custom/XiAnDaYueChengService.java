package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.util.StrUtil;
import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.contract.base.*;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.contract.base.mq.MQBonusChangeModel;
import com.jd.mallcoo.custom.contract.dto.xadyc.CardLevelMappingResponse;
import com.jd.mallcoo.custom.contract.dto.xadyc.GetFreeSpaceNumByMallIDListResponse;
import com.jd.mallcoo.custom.contract.dto.xadyc.MemberDiscountRequest;
import com.jd.mallcoo.custom.contract.dto.xadyc.MemberDiscountResponse;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.park.ClientPark;
import com.jd.mallcoo.custom.core.client.park.dto.GetFreeSpaceNumByMallIDRequest;
import com.jd.mallcoo.custom.core.client.park.dto.GetFreeSpaceNumByMallIDResponse;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.QueryMemberParam;
import com.jd.mallcoo.custom.core.client.thirdapi.response.AnyResponse;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.repository.mongo.xadyc.XADYCMemberDiscountRepository;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class XiAnDaYueChengService extends ServiceBase {
    @Autowired
    private ThirdApi thirdApi;
    @Autowired
    private ClientUser clientUser;

    @Autowired
    private XADYCMemberDiscountRepository xadycMemberDiscountRepository;
    @Resource
    private ClientPark clientPark;
    @Autowired
    private RedisUtils redisTemplate;

    public BizResult<Boolean> openAndBindMallCard(MQOpenOrBindingMallCardModel request) {
        if (getExtConfig(request.MallID, "SyncYueYun", x -> x != null && x.equals("1"))) {
            var userRequest = new BaseUserIdRequest() {{
                setUserId(request.UID);
                setMallID(request.MallID);
            }};
            var user = getCurrUser(userRequest);
            MemberInfoOtherModel other = new MemberInfoOtherModel() {{
                setWeiXinOpenID(user.OpenID);
            }};
            CreateMemberParam param = new CreateMemberParam() {{
                setOther(JSON.toJSONString(other));
                setBirthday(user.getBirthday());
                setEmail(user.getEmail());
                setIDCard(user.getIDNum());
                setMobile(user.getMobile());
                setUserName(user.getUserName());
                setGender(user.getGender_New());
            }};
            var res = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.MallID);
                setMethod("CreateMemberV2");
                setArgs(new ArrayList<>() {{
                    add(JSON.toJSONString(param));
                }});
            }});
            var mallcard = getMallcard(userRequest);
            Map<String, String> map = new HashMap<>();
            map.put("Remark20", res.getFormatData(RefIDResponse.class).getVipCode());
            PostMallCardRequest postMallCardRequest = new PostMallCardRequest();
            postMallCardRequest.setUserInfo(JsonUtil.obj2String(map));
            MallCardPostCModel mallCardPostCModel = new MallCardPostCModel();
            mallCardPostCModel.setMallID(request.MallID);
            mallCardPostCModel.setMobile(user.getMobile());
            mallCardPostCModel.setUID(user.getID());
            mallCardPostCModel.setID(mallcard.getID());
            postMallCardRequest.setMallCardPostCModel(mallCardPostCModel);
            clientUser.postMallCard(postMallCardRequest);
        }
        return new BizResult<>(true);
    }

    public BizResult<Boolean> UpdateMemberNotify(UpdateMemberNotifyRequest request) {
        if (getExtConfig(request.getMallID(), "SyncYueYun", x -> x != null && x.equals("1"))) {
            var useridRequest = new BaseUserIdRequest() {{
                setUserId(request.getUserID());
                setMallID(request.getMallID());
            }};
            var user = getCurrUser(useridRequest);
            var mallcard = getMallcard(useridRequest);
            MemberInfoOtherModel other = new MemberInfoOtherModel() {{
                setNickName(user.getNickName());
            }};
            UpdateMemberParam param = new UpdateMemberParam() {{
                setOther(JSON.toJSONString(other));
                setCardNo(user.getRemark20());
                setAddress(user.getAddress());
                setGender(user.getGender_New());
                setBirthday(user.getBirthday());
                setEmail(user.getEmail());
                setUserName(user.getUserName());
            }};
            var res = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("UpdateMemberV2");
                setArgs(new ArrayList<>() {{
                    add(JSON.toJSONString(param));
                }});
            }});
        }
        return new BizResult<>(true);

    }

    private Map<String, Integer> ConsBonusOrigin = new HashMap<>() {{
        put("Scan", 0);
        put("Photo", 1);
        put("Service ", 2);
        put("PosBox ", 3);
        put("Pos", 4);
        put("CRM", 5);
        put("AliPay", 6);
        put("PaPay", 7);
        put("MeiTuan", 9);
        put("TMallCloudMall", 10);
        put("WeiXinMall", 11);
        put("BonusMall", 12);
        put("PayBill", 13);
        put("Yunshanfu", 14);
    }};
    private Map<Integer, String> qrBonusType = new HashMap<>() {{
        put(1, "PosBox");
        put(2, "Scan");
        put(3, "Service");
        put(4, "Photo");
        put(5, "Pos");
        put(6, "CRM");
        put(7, "AliPay");
        put(8, "PaPay");
        put(9, "MeiTuan");
        put(10, "TMallCloudMall");
        put(11, "WeiXinMall");
        put(12, "BonusMall");
        put(13, "PayBill");
        put(14, "Yunshanfu");
    }};

    public BizResult<Boolean> ConsumeBonus(MQConsumeBonus request) {
        if (getExtConfig(request.MallID, "SyncYueYun", x -> x != null && x.equals("1"))) {
            var useridRequest = new BaseUserIdRequest() {{
                setUserId(request.UserID);
                setMallID(request.MallID);
            }};
            var user = getCurrUser(useridRequest);
            QrCodeBonusParam param = new QrCodeBonusParam() {{
                setType(ConsBonusOrigin.get(qrBonusType.get(request.ConsBonusOrigin)));
                setSerialNo(request.TradeSerialNo);
                setRefID(request.TradeID);
                setPosNo(request.DeviceID);
                setAmount(request.Amount);
                setShopCode(request.ShopCode);
                setTranslateTime(DateTimeUtil.getLocalDateTimeFromStr(request.TradeTime.replace("T", " ").replace("+08:00", ""), ""));
            }};
            MemberInfoModel memberInfoModel = new MemberInfoModel() {{
                setDisplayCardNo(user.getRemark20());
                setCardNo(user.getRemark20());
            }};
            var res = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.MallID);
                setMethod("QrCodeBonusV2");
                setArgs(new ArrayList<>() {{
                    add(JSON.toJSONString(param));
                    add(JSON.toJSONString(memberInfoModel));
                }});
            }});
        }
        return new BizResult<>(true);
    }

    public BizResult<Boolean> MQBonusChange(MQBonusChangeModel request) {

        var hasDeal =  redisTemplate.getLock("CustomMQSwitchXADYC:"+request.MallID+"_"+request.EventID,request.EventID,1000*60*5L);
        if(!hasDeal){
            return new BizResult<>(true);
        }

        if (getExtConfig(request.MallID, "SyncYueYun", x -> x != null && x.equals("1"))) {
            var useridRequest = new BaseUserIdRequest() {{
                setUserId(request.UserID);
                setMallID(request.MallID);
            }};
            var user = getCurrUser(useridRequest);
            MemberInfoModel memberInfoModel = new MemberInfoModel() {{
                setCardNo(user.getRemark20());
            }};
            ModifyBonusParam param = new ModifyBonusParam() {{
                setBonus(request.GetBonus);
            }};
            var res = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.MallID);
                setMethod("ModifyBonusV2");
                setArgs(new ArrayList<>() {{
                    add(JSON.toJSONString(param));
                    add(JSON.toJSONString(memberInfoModel));
                }});
            }});
        }
        return new BizResult<>(true);
    }

    public Pager<MemberDiscountResponse> getMemberDiscount(BasePageRequest<MemberDiscountRequest> request) {
        var where = createMallIdCriteria(request);
        if (request.getQueryModel().getPointPay() != null) {
            where = where.and("IsPointPay").is(request.getQueryModel().getPointPay());
        }
        if (!StrUtil.isBlank(request.getQueryModel().getCardName())) {
            where = where.andOperator(Criteria.where(request.getQueryModel().getCardName()).ne(null), Criteria.where(request.getQueryModel().getCardName()).ne(""));
        }
        if (!StrUtil.isBlank(request.getQueryModel().getFloor())) {
            where = where.and("Floor").is(request.getQueryModel().getFloor());
        }
        if (!StrUtil.isBlank(request.getQueryModel().getSearchKey())) {
            where = where.orOperator(contain(Criteria.where("Floor"), request.getQueryModel().getSearchKey()), contain(Criteria.where("Brands"), request.getQueryModel().getSearchKey()), contain(Criteria.where("StoreLocation"), request.getQueryModel().getSearchKey()));
        }
        return xadycMemberDiscountRepository.getPage(request.getPageIndex(), request.getPageSize(), where, MemberDiscountResponse.class, "", null);
    }

    /**
     * 获取线下CRM会员卡等级
     *
     * @param request
     * @return
     */
    public Boolean updateMemberCardLevel(BaseUserIdRequest request) {
        if (LoginUtil.getUserId() == null || LoginUtil.getUserId() <= 0) {
            return false;
        }
        var mallCardData = clientUser.getMallCard(new GetMallCardRequest(
                request.getMallID(), LoginUtil.getUserId(), null, null));
        if (mallCardData.getCode() != 1 || mallCardData.getData() == null) {
            throw new BizException(mallCardData.getCode(), mallCardData.getMessage());
        }
        //拿手机号获取线下卡级
        var res = thirdApi.QueryUser(new QueryMemberParam() {{
            setMallID(request.getMallID());
            setQueryType(0);
            setQuery(mallCardData.getData().getMobile());
        }});
        if (res.getCode() == 1 && res.getData() != null) {
            //线下卡信息
            var memberInfo = res.getData();
            //查询卡级相关映射
            var cardLevelConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(
                    request.getMallID(), "XADYC_CardLevelMappingConfig"));
            if (cardLevelConfig.getCode() == 1 && cardLevelConfig.getData() != null && StringUtils.isNotEmpty(cardLevelConfig.getData().getConfigValue())) {
                var cardLevel = com.jd.mallcoo.framework.utils.JsonUtil.json2List(cardLevelConfig.getData().getConfigValue(), CardLevelMappingResponse.class);
                var cardInfo = cardLevel.stream().filter(x -> x.getVipGrade().equals(memberInfo.VipGrade)).findFirst().orElse(null);
                if (cardInfo != null && !cardInfo.getCardTypeID().equals(mallCardData.getData().getCardTypeID())) {
                    //卡级不同，更新线上会员卡级
                    UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
                    updateMallCardRequest.setMallId(request.getMallID());
                    updateMallCardRequest.setuId(mallCardData.getData().getUID());
                    updateMallCardRequest.setDesc("定制获取线下卡等级并更新线上卡级信息");
                    Map<String, String> map = new HashMap<>();
//                    map.put("VipGrade", memberInfo.getVipGrade());
                    map.put("MemberCardConfigID", cardInfo.getCardTypeID().toString());
                    map.put("GraderecordRemark", "定制功能：更新线上卡等级信息");
                    updateMallCardRequest.setUpdateDic(map);
                    var updateCardRes = clientUser.updateMallCard(updateMallCardRequest);
                    if (updateCardRes.getCode() != 1) {
                        throw new BizException(updateCardRes.getCode(), updateCardRes.getMessage());
                    }
                }

            }

        }

        return true;
    }

    public Boolean bindMiniOpenId(BaseUserIdRequest request) {
        var user = getUserSNSInfo(request, 3, false);
        var mallcard = getCurrUser(request, false);
        Boolean result = false;
        AnyResponse resp = new AnyResponse();
        if (user != null && mallcard != null) {
            UserSNSInfoModel finalUser = user;
            if (!StrUtil.isEmpty(user.WxMiniOpenID)) {
                resp = thirdApi.AnyMallCard(new AnyRequest() {{
                    setMethod("bindMiniOpenId");
                    setMallID(request.getMallID());
                    setArgs(new ArrayList<>() {{
                        add(mallcard.getMobile());
                        add(finalUser.WxMiniOpenID);
                        add("04");
                    }});
                }});
            }
            if (!StrUtil.isEmpty(user.OpenID)) {
                resp = thirdApi.AnyMallCard(new AnyRequest() {{
                    setMethod("bindMiniOpenId");
                    setMallID(request.getMallID());
                    setArgs(new ArrayList<>() {{
                        add(mallcard.getMobile());
                        add(finalUser.OpenID);
                        add("02");
                    }});
                }});
            }
            result = (resp.getCode() == 1) || Objects.equals(resp.getMessage(), "第三方ID已被当前用户绑定！请勿重复绑定！");
        }
        user = getUserSNSInfo(request, 6, false);
        if (user != null && mallcard != null) {
            if (!StrUtil.isEmpty(user.OpenID)) {
                UserSNSInfoModel finalUser1 = user;
                resp = thirdApi.AnyMallCard(new AnyRequest() {{
                    setMethod("bindMiniOpenId");
                    setMallID(request.getMallID());
                    setArgs(new ArrayList<>() {{
                        add(mallcard.getMobile());
                        add(finalUser1.OpenID);
                        add("01");
                    }});
                }});
                result =result&& (resp.getCode() == 1) || Objects.equals(resp.getMessage(), "第三方ID已被当前用户绑定！请勿重复绑定！");
            }
        }
        return result;
    }


    public GetFreeSpaceNumByMallIDListResponse<GetFreeSpaceNumByMallIDResponse> GetFreeSpaceNumByMallID(BaseMallIDRequest request) {
        GetFreeSpaceNumByMallIDListResponse<GetFreeSpaceNumByMallIDResponse> result = new GetFreeSpaceNumByMallIDListResponse<>();
        var resp = clientPark.GetFreeSpaceNumByMallID(new GetFreeSpaceNumByMallIDRequest() {{
            setMallID(request.getMallID());
        }});
        if (resp.getCode() != 1) {
            throw new BizException(0, resp.getMessage());
        }
        result.setList(resp.getData().stream().filter(x -> x.getParkID() != 0).sorted(Comparator.comparingInt(x -> x.getParkName().charAt(0))).collect(Collectors.toList()));
        result.setSum(result.getList().stream().mapToLong(GetFreeSpaceNumByMallIDResponse::getFreeSpaceNum).sum());
        return result;
    }
}
