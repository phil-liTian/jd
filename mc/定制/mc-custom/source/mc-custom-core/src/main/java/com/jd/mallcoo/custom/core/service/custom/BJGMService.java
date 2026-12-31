package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.dto.bjgm.*;
import com.jd.mallcoo.custom.contract.base.mq.MQBonusChangeModel;
import com.jd.mallcoo.custom.core.client.bi.BIClient;
import com.jd.mallcoo.custom.core.client.bi.dto.ImportEventRequest;
import com.jd.mallcoo.custom.core.client.bi.dto.NTraceIDImportEventRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardResponse;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;

@Service
public class BJGMService extends ServiceBase {
    @Resource
    private ThirdApi thirdApi;
    @Resource
    private BIClient biClient;

    public List<NEW_GetTicketTypeResponse> NEW_GetTicketType(BaseMallIDRequest request) {
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("NEW_GetTicketType");
            setArgs(new ArrayList<>());
        }});
        resp.success();
        TicketBase<List<NEW_GetTicketTypeResponse>> data = resp.getFormatData(TicketBase.class, List.class);
        return data.Data;
    }

    public List<NEW_GetTicketBonusTypeResponse> NEW_GetTicketBonusType(BaseMallIDRequest request) {
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("NEW_GetTicketBonusType");
            setArgs(new ArrayList<>());
        }});
        resp.success();
        TicketBase<List<NEW_GetTicketBonusTypeResponse>> data = resp.getFormatData(TicketBase.class, List.class);
        return data.Data;
    }


    public List<NEW_GetTicketCatalogTypeResponse> NEW_GetTicketCatalogType(BaseMallIDRequest request) {
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("NEW_GetTicketCatalogType");
            setArgs(new ArrayList<>());
        }});
        resp.success();
        TicketBase<List<NEW_GetTicketCatalogTypeResponse>> data = resp.getFormatData(TicketBase.class, List.class);
        return data.Data;
    }

    public List<NEW_GetTicketListResponse> NEW_GetTicketList(NEW_GetTicketListRequest request) {
        var mallcard = getCurrUserCard(request);
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("NEW_GetTicketList");
            setArgs(new ArrayList<>() {{
                add(mallcard.getRefID());
//                add("101063991");
                add(request.getTypeId());
                add(request.getBonusTypeId());
                add(request.getNewSort());
                add(request.getBonusSort());
                add(request.getCanExchange());
                add(request.getRankingSort());
                add(request.getCatalogTypeId());
                add(request.getPageIndex());
                add(request.getPageSize());
            }});
        }});
        resp.success();
        TicketBase<List<NEW_GetTicketListResponse>> data = resp.getFormatData(TicketBase.class, List.class);
        return data.Data;
    }

    public List<GM_GetVipTicketNumResponse> GM_GetVipTicketNum(BaseUserIdRequest request) {
        var mallcard = getCurrUserCard(request);
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GM_GetVipTicketNum");
            setArgs(new ArrayList<>() {{
                add(mallcard.getRefID());
//                add("101064052");
            }});
        }});
        resp.success();
        TicketBase<List<GM_GetVipTicketNumResponse>> data = resp.getFormatData(TicketBase.class, List.class);
        return data.Data;
    }
    public NEW_GetTicketDdetailResponse NEW_GetTicketDdetail(NEW_GetTicketDdetailRequest request) {
        var mallcard = getCurrUserCard(request);
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("NEW_GetTicketDdetail");
            setArgs(new ArrayList<>() {{
                add(request.getAtivityId());
                add(mallcard.getRefID());
//                add("101063991");
            }});
        }});
        resp.success();
        TicketBase<NEW_GetTicketDdetailResponse> data = resp.getFormatData(TicketBase.class, NEW_GetTicketDdetailResponse.class);
        return data.Data;
    }

    public Boolean NEW_GiftCollection(NEW_GiftCollectionRequest request) {
        var mallcard = getCurrUserCard(request);
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("NEW_GiftCollection");
            setArgs(new ArrayList<>() {{
                add(mallcard.getRefID());
//                add("101063991");
                add(request.getAtivityId());
                add(request.getType());
            }});
        }});
        resp.success();
        TicketBase<Boolean> data = resp.getFormatData(TicketBase.class, Boolean.class);
        return data.Data;
    }

    public Boolean NEW_BonusOfGift(NEW_BonusOfGiftRequest request) {
        var mallcard = getCurrUserCard(request);
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("NEW_BonusOfGift");
            setArgs(new ArrayList<>() {{
                add(mallcard.getRefID());
                add("000001");
                add(mallcard.getMobile());
                add(request.getAtivityId());
                add(request.getNum() + "");
                add(request.getSeasonId());
            }});
        }});
        resp.success();
        TicketBase<Boolean> data = resp.getFormatData(TicketBase.class, Boolean.class);
        return data.Data;
    }

    public List<NEW_GetCollectedListResponse> NEW_GetCollectedList(BaseUserIdRequest request) {
        var mallcard = getCurrUserCard(request);
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("NEW_GetCollectedList");
            setArgs(new ArrayList<>() {{
                add(mallcard.getRefID());
//                add("101063991");
            }});
        }});
        resp.success();
        TicketBase<List<NEW_GetCollectedListResponse>> data = resp.getFormatData(TicketBase.class, List.class);
        return data.Data;
    }


    public List<ShopData> ShopList(ShopListRequest request) {
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("ShopDataListV2");
            setArgs(new ArrayList<>() {{
                add(request.getStoreName());
                add(request.getRegionId());
                add(request.getFloorId());
                add(request.getCatalogId());
                add(request.getInitials());
                add(request.getPageIndex());
                add(request.getPageSize());
                add(request.getStoreInfoId());
            }});
        }});
        resp.success();
        TicketBase<List<ShopData>> data = resp.getFormatData(TicketBase.class, List.class);
        if (data.success) {
            return data.Data;
        }
        return new ArrayList<>();
    }

    public List<Region> GM_GetRegionList(BaseMallIDRequest request) {
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GM_GetRegionList");
            setArgs(new ArrayList<>() {{
            }});
        }});
        resp.success();
        TicketBase<List<Region>> data = resp.getFormatData(TicketBase.class, List.class);
        if (data.success) {
            return data.Data;
        }
        return new ArrayList<>();
    }


    public List<Catalog> GM_GetCatalogList(BaseMallIDRequest request) {
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GM_GetCatalogList");
            setArgs(new ArrayList<>() {{
            }});
        }});
        resp.success();
        TicketBase<List<Catalog>> data = resp.getFormatData(TicketBase.class, List.class);
        if (data.success) {
            return data.Data;
        }
        return new ArrayList<>();
    }


    public List<Floor> GM_GetFloorList(BaseMallIDRequest request) {
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GM_GetFloorList");
            setArgs(new ArrayList<>() {{
            }});
        }});
        resp.success();
        TicketBase<List<Floor>> data = resp.getFormatData(TicketBase.class, List.class);
        if (data.success) {
            return data.Data;
        }
        return new ArrayList<>();
    }

    public GetUpConditionResponse GetUpCondition(BaseUserIdRequest request) {
        var mallcard = getCurrUserCard(request);
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetUpCondition");
            setArgs(new ArrayList<>() {{
                add(mallcard.getRefID());
            }});
        }});
        resp.success();
        TicketBase<GetUpConditionResponse> data = resp.getFormatData(TicketBase.class, GetUpConditionResponse.class);

        return data.Data;
    }

    public TicketResponse GM_GetTicketList(GM_GetTicketListRequest request) {
        var mallcard = getCurrUserCard(request);
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GM_GetTicketList");
            setArgs(new ArrayList<>() {{
                add(mallcard.getMobile());
                add(request.getTicketState());
                add(request.getTicketType());
                add(request.getPageIndex() + "");
                add(request.getPageSize() + "");
                add(request.getSerialId());
                add(request.getAction());
            }});
        }});
        resp.success();
        TicketBase<TicketResponse> data = resp.getFormatData(TicketBase.class, TicketResponse.class);
        if (data.success) {
            return data.Data;
        }
        return null;
    }

    public GM_GetTicketDetailsResponse GM_GetTicketDetails(GM_GetTicketDetailsRequest request) {
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GM_GetTicketDetails");
            setArgs(new ArrayList<>() {{
                add(request.getTicketId());
            }});
        }});
        resp.success();
        TicketBase<GM_GetTicketDetailsResponse> data = resp.getFormatData(TicketBase.class, GM_GetTicketDetailsResponse.class);
        if (data.success) {
            return data.Data;
        }
        return null;
    }


    public GetMemberByCardNoResponse GetMemberByCardNo2(BaseUserIdRequest request) {
        var mallcard = getCurrUserCard(request);
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetMemberByCardNo2");
            setArgs(new ArrayList<>() {{
                add(mallcard.getRefID());
            }});
        }});
        resp.success();
        return resp.getFormatData(GetMemberByCardNoResponse.class);
    }

    public Boolean VipBuffetBonus_MK(VipBuffetBonus_MKRequest request) {
        var mallcard = getCurrUserCard(request);
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("VipBuffetBonus_MK");
            setArgs(new ArrayList<>() {{
                add(mallcard.getRefID());
                add(request.getSalesImg());
                add(request.getPayImg());
            }});
        }});
        return resp.success();
    }

    public List<GetVipBuffetBonusListResponse> GetVipBuffetBonusList(GetVipBuffetBonusListRequest request) {
        var mallcard = getCurrUserCard(request);
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetVipBuffetBonusList");
            setArgs(new ArrayList<>() {{
                add(mallcard.getRefID());
                add(request.getStartDate());
                add(request.getEndDate());
                add(request.getPageIndex());
                add(request.getPageSize());
                add(request.getBuffetCode());
            }});
        }});
        resp.success();

        return resp.getFormatDataList(GetVipBuffetBonusListResponse.class);
    }

    public String GetTicketPayGave(GetTicketPayGaveRequest request) {
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetTicketPayGave");
            setArgs(new ArrayList<>() {{
                add(request.getSerialId());
            }});
        }});
        resp.success();

        return resp.getData();
    }

    public String VipTicketPayGave(VipTicketPayGaveRequest request) {
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("VipTicketPayGave");
            setArgs(new ArrayList<>() {{
                add(request.getSerialId());
                add(request.getNum());
            }});
        }});
        resp.success();

        return resp.getData();
    }


    public Boolean gradeChange(BJGMMQGradeChangeModel request) {
        NTraceIDImportEventRequest importEventData = new NTraceIDImportEventRequest() {{
            setMallId(request.MallID);
            setAppId(request.getAppId());
            setEventType(502002L);
//            setTraceID("");
            setData(new HashMap<>() {{
                put("time", request.CreateTime);
                put("member_card_id", request.CardNo);
                put("card_grade_type", request.GradeType == 0 ? "升级" : "降级");
                put("card_type", request.TitleAfter);
                put("card_type_before", request.TitleBefore);
                put("grade_rule_desc", request.Desc);
                put("grade_rule_id", request.GradeChangeID);
                put("grade_rule_type", request.GradeChangeType);
                put("unique_id", request.EventID);
            }});
        }};
        var resp = biClient.ImportEvent(importEventData);
        int count = 0;
        while (!resp.success() && count <= 2) {
            resp = biClient.ImportEvent(importEventData);
            count += 1;
        }
        return true;
    }

    public Boolean MQBonusChange(BJGMMQBonusChangeModel request) {
//        if (request.BonusAction != 1 && request.BonusAction != 2101) {
            NTraceIDImportEventRequest importEventData = new NTraceIDImportEventRequest() {{
                setMallId(request.MallID);
                setAppId(request.getAppId());
                setEventType(503001L);
//                setTraceID("");
                setData(new HashMap<>() {{
                    put("time", request.CreateTime);
                    put("unique_id", request.EventID);
                    put("member_card_id", request.CardNo);
                    put("user_id", request.UserID);
                    put("order_id", request.RefID);
                    put("bonus_type", request.Desc);
                    put("bonus", request.GetBonus);
                }});
            }};
            var resp = biClient.ImportEvent(importEventData);
            int count = 0;
            while (!resp.success() && count <= 2) {
                resp = biClient.ImportEvent(importEventData);
                count += 1;
            }
//        }
        return true;
    }

    /**
     * 实名认证状态查询接口
     * @param request
     * @return
     */
    public Boolean realNameStatus(BaseUserIdRequest request) {
        // 查询会员信息
        GetMallCardResponse mallcard = getMallcard(request, true);
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("CheckRealName");
            setArgs(new ArrayList<>() {{
                add(mallcard.getRefID());
            }});
        }});
        return resp.success();
    }

    /**
     * 实名认证接口
     * @param request
     * @return
     */
    public Boolean realNameVerify(RealNameVerifyRequest request) {
        String validate = request.validate();
        if(StringUtils.isNotBlank(validate)){
            throw new BizException(validate);
        }
        // 查询会员信息
        GetMallCardResponse mallcard = getMallcard(request, true);
        // 身份证查重接口
        var check_res = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("CheckVipId");
            setArgs(new ArrayList<>() {{
                add(mallcard.getRefID());
                add(request.getIdCard());
            }});
        }});
        check_res.success();
        // 京东云实名认证
        var verify_res = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("JDCloud_PersonalAuth");
            setArgs(new ArrayList<>() {{
                add(request.getName());
                add(request.getIdCard());
            }});
        }});
        verify_res.success();
        PersonalCheckResult checkResult = verify_res.getFormatData(PersonalCheckResult.class);
        if(checkResult.getCode()!=1)
        {
            throw new BizException(checkResult.getMessage());
        }
        // 同步认证状态
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("RealNameVerify");
            setArgs(new ArrayList<>() {{
                add(mallcard.getRefID());
                add(request.getName());
                add(request.getIdCard());
            }});
        }});
        return resp.success();
    }
}
