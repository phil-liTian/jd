package com.jd.mallcoo.custom.core.service.comm;

import cn.hutool.core.date.LocalDateTimeUtil;
import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DESUtil;
import com.jd.mallcoo.custom.contract.base.AddUserTagRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.bi.GetUserTagsRequest;
import com.jd.mallcoo.custom.contract.dto.comm.MallCardUpGradeInfoRequest;
import com.jd.mallcoo.custom.contract.dto.hj.UserTagMobileChangeRequest;
import com.jd.mallcoo.custom.contract.dto.hj.UserTag_ChangeRequest;
import com.jd.mallcoo.custom.contract.dto.zhonghai.GetMemberCodeResponse;
import com.jd.mallcoo.custom.contract.request.BonusListRequest;
import com.jd.mallcoo.custom.contract.response.BonusHistoryCModel;
import com.jd.mallcoo.custom.contract.response.BonusListResult;
import com.jd.mallcoo.custom.contract.response.ConsumeSku;
import com.jd.mallcoo.custom.core.client.bi.BIClient;
import com.jd.mallcoo.custom.core.client.bi.BIOpenService;
import com.jd.mallcoo.custom.core.client.bi.dto.ChangetagModel;
import com.jd.mallcoo.custom.core.client.bi.dto.IsTagMatchRequest;
import com.jd.mallcoo.custom.core.client.bi.dto.UserTagsRequest;
import com.jd.mallcoo.custom.core.client.bi.dto.UserTagsResponse;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.response.MemberInfoModel;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.GetBonusListParam;
import com.jd.mallcoo.custom.core.client.thirdapi.request.QueryMemberParam;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Random;
import java.util.stream.Collectors;

@Service
public class SharedService extends ServiceBase {
    @Autowired
    private ThirdApi thirdApi;
    @Autowired
    private MallClient mallClient;

    @Resource
    private BIClient biClient;
    @Resource
    private BIOpenService biOpenService;

    @Autowired
    private RedisUtils redisUtils;

    public BonusListResult BonusList(BonusListRequest request) {
        var mallCard = getCurrUserCard(request);
        var data = thirdApi.QueryBonusListV1(new GetBonusListParam() {{
            setBonusListType(null);
            setChannel(null);
            setQuery(mallCard.getRefID());
            setQueryType(1);
            setMallID(request.getMallID());
            setStartTime(request.getBonusStartTime());
            setEndTime(request.getBonusEndTime());
            setPageIndex(request.getPageIndex());
            setPageSize(request.getPageSize());
        }});
        if (data.getCode() == 1) {
            var mallResp = mallClient.GetMallInfo(new GetMallInfoRequest() {{
                setMallid(request.getMallID());
            }});
            if (mallResp.getCode() != 1) {
                throw new BizException(mallResp.getCode(), mallResp.getMessage());
            }
            BonusListResult result = new BonusListResult() {{
                setTotalBonus(data.getData().getBonus());
                setTelPhone(mallResp.getData().Telphone);
                setExtends(data.getData().getExtends());
            }};
            result.setGetBonusHistoryList(data.getData().getDetails().stream().map(x -> {
                var shopName = x.getShopName() + "";
                var productname = x.getProductName() + "";
                if (!StrUtil.isBlank(shopName) && !StrUtil.isBlank(productname)) {
                    productname = "-" + productname;
                }
                var desc = shopName + productname;
                var d = new BonusHistoryCModel() {{
                    setBonus(x.getBonus());
                    setBonusTime(x.getTransactionTime() == null ? null : x.getTransactionTime().replace("T", " "));
                    setID(x.getBonusHistoryID());
                    setBonusType(x.getType());
                    setDesc(StrUtil.isBlank(desc) ? x.getType() : desc);
                    setRemark1(x.getTransactionNo());
                    setRemark2(x.getShopName());
                    setRemark3(x.getAmount() == 0 ? "" : x.getAmount() + "");
                    setRemark4(x.getConsumeTime() == null ? null : x.getConsumeTime().replace("T", " "));
                    setMallName(x.getMallName());
                    setTotalAmount(x.getTotalAmount());
                    setPromotionAmount(x.getPromotionAmount());
                    setOther(x.getOther());

                }};
                if (x.getConsumeSku() != null && !x.getConsumeSku().isEmpty()) {
                    d.setConsumeSkuList(x.getConsumeSku().stream().map(k -> new ConsumeSku() {{
                        setShopName(k.getShopName());
                        setSkuNumber(k.getSkuNumber());
                        setShopType(k.getShopType());
                        setShopNumber(k.getShopNumber());
                        setShopTotalPrice(k.getShopTotalPrice());
                        setShopUnitCost(k.getShopUnitCost());
                        setDealWithAmount(k.getDealWithAmount());
                        setDiscountsAmount(k.getDiscountsAmount());
                        setRemark(k.getRemark());
                    }}).collect(Collectors.toList()));
                }
                return d;

            }).collect(Collectors.toList()));
            return result;
        } else {
            throw new BizException(data.getCode(), data.getMessage());
        }
    }


    public MemberInfoModel getMember(BaseUserIdRequest request) {
        var mallCardData = getCurrUserCard(request);
        var res = thirdApi.QueryUser(new QueryMemberParam() {{
            setMallID(request.getMallID());
            setQueryType(0);
            setQuery(mallCardData.getMobile());
        }});
        if (res.getCode() != 1) {
            throw new BizException(res.getCode(), res.getMessage());
        }
        return res.getData();
    }


    public Boolean UserTag_Import(UserTag_ChangeRequest request) {
        var data = new ArrayList<ChangetagModel>() {{
            add(new ChangetagModel() {{
                setMallId(request.getMallID());
                setUserId(request.getUserId());
                setTagGroup(request.getTagGroup());
                setTagName(request.getTagName());
            }});
        }};
        var resp = biClient.UserTag_Import(data);
        return resp.success();
    }

    public Boolean UserTag_Delete(UserTag_ChangeRequest request) {
        var resp = biClient.UserTag_Delete(new ArrayList<>() {{
            add(new ChangetagModel() {{
                setMallId(request.getMallID());
                setUserId(request.getUserId());
                setTagGroup(request.getTagGroup());
                setTagName(request.getTagName());
            }});
        }});
        return resp.success();
    }

    public Boolean IsTagMatch(UserTag_ChangeRequest request) {
        var result = biOpenService.IsTagMatch(new IsTagMatchRequest() {{
            setTags(new ArrayList<>() {{
                add(new ArrayList<>() {{
                    add("CRM");
                    add(String.format("%s_%s", request.getTagGroup(), request.getTagName()));
                }});
            }});
            setUserID(request.getUserId());
            setMallID(request.getMallID());
        }});
        return result.getIsMatch();
    }

    public List<UserTagsResponse.TagItem> GetUserTags(GetUserTagsRequest request) {
        var result = biOpenService.GetUserTags(new UserTagsRequest() {{
            setUid(request.getUserId());
            setGroup(request.getGroup());
            setMallID(request.getMallID());
        }});
        return result.getTags();
    }


    public Boolean UserTag_Import(UserTagMobileChangeRequest request) {
        var userdata = clientuser.getUser(new GetUserRequest(request.getMallID(), request.getMobile(), 0));
        if (userdata.getCode() == 1) {
            var resp = biClient.UserTag_Import(new ArrayList<>() {{
                add(new ChangetagModel() {{
                    setMallId(request.getMallID());
                    setUserId(userdata.getData().getID());
                    setTagGroup(request.getTagGroup());
                    setTagName(request.getTagName());
                }});
            }});
            return resp.success();
        }
        throw new BizException(0, userdata.getMessage());
    }

    public GetNewMallCardPreDeConditionResponse GetNewMallCardPreDeCondition(BaseUserIdRequest request) {
        var data = clientuser.GetNewMallCardPreDeCondition(new GetNewMallCardPreDeConditionRequest() {{
            MallID = request.getMallID();
            UserID = request.getUserId();
        }});
        return data.getValidateData();
    }

    public GetMemberTagByUserIDResponse GetMemberTagByUserID(BaseUserIdRequest request) {
        var userTagData = clientuser.GetMemberTagByUserID(new GetMemberTagByUserIDRequest() {{
            setMallid(request.getMallID());
            setUserId(request.getUserId());
        }});
        return userTagData.getValidateData();
    }


    public Boolean addUserTag(AddUserTagRequest request) {
        var addTag = clientuser.addMemberTag(new AddMemberTagRequest() {{
            setMallID(request.getMallid());
            setMobile(request.getMobile());
            setMemberTagIDList(new ArrayList<>() {{
                add(request.getTagId());
            }});
            setRemark(request.getRemark());
        }});
        return addTag.success();
    }
    public Boolean removeUserTag(AddUserTagRequest request) {
        var addTag = clientuser.DeleteMemberTag(new DeleteMemberTagRequest() {{
            setMallID(request.getMallid());
            setMobile(request.getMobile());
            setMemberTagIDList(new ArrayList<>() {{
                add(request.getTagId());
            }});
            setRemark(request.getRemark());
        }});
        return addTag.success();
    }

    public GetMemberCodeResponse GetMemberCode(BaseUserIdRequest request) {
        var mallCardData = getCurrUserCard(request,true);
        GetMemberCodeResponse getMemberCodeResponse = new GetMemberCodeResponse();
        try {
            // 组合会员卡号和时间戳作为种子
            String dynamicKey = new Random().nextInt(10) +""+ mallCardData.getUID()+ "" + System.currentTimeMillis();
            String dynamicCode = DESUtil.encryptByDes(dynamicKey, DESUtil.defaultDesKey);
            getMemberCodeResponse.setQrCode(dynamicCode);
        } catch (Exception e) {
            getMemberCodeResponse.setQrCode(mallCardData.getCardNo());
        }
        getMemberCodeResponse.setSystemTime(LocalDateTime.now());
        getMemberCodeResponse.setQrcodeExpireTime(LocalDateTimeUtil.formatNormal(LocalDateTime.now().plusSeconds(30)));
        getMemberCodeResponse.setStatus(1);
        getMemberCodeResponse.setValidSecs(30);
        // 缓存code
        redisUtils.set("MemberCode:" + getMemberCodeResponse.getQrCode(),
                mallCardData.getCardNo(), getMemberCodeResponse.getValidSecs().longValue());
        return getMemberCodeResponse;
    }

    /**
     * 查询会员的升降级信息 返回值增加积分
     * @param request 请求
     * @return GetNewMallCardPreDeConditionResponse
     */
    public MallCardUpGradeInfoResponse mallCardUpGradeInfo(MallCardUpGradeInfoRequest request) {
        if(StringUtils.isEmpty(request.getMobile())){
            throw new BizException(0,"手机号不能为空");
        }
        // 查询会员信息
        UserBaseResponse<GetMallCardResponse> mallCard_res = clientuser.getMallCard(new GetMallCardRequest(request.getMallID(), 0, null, request.getMobile(), true));
        if(mallCard_res.getCode()!=1 || mallCard_res.getData() == null){
            throw new BizException(0,mallCard_res.getMessage());
        }
        MallCardUpGradeInfoResponse mallCardUpGradeInfoResponse = new MallCardUpGradeInfoResponse();
        GetNewMallCardPreDeConditionResponse getNewMallCardPreDeConditionResponse = GetNewMallCardPreDeCondition(new BaseUserIdRequest(request.getMallID(), mallCard_res.getData().getUID()));
        BeanUtils.copyProperties(getNewMallCardPreDeConditionResponse,
                mallCardUpGradeInfoResponse);
        // 截断到2位小数(不四舍五入)，并去掉末尾多余的0
        mallCardUpGradeInfoResponse.Bonus = BigDecimal.valueOf(mallCard_res.getData().getBonus())
                .setScale(2, RoundingMode.DOWN).stripTrailingZeros().toPlainString();
        // 查询商场升降级规则
        UserBaseResponse<List<GradeChangeRuleV2Model>> listUserBaseResponse = clientuser.GetGradeChangeRuleV2List(new GetGradeChangeRuleV2ListRequest(request.getMallID()));
        mallCardUpGradeInfoResponse.gradeChangeRuleList = listUserBaseResponse.getData();
        return mallCardUpGradeInfoResponse;
    }
}
