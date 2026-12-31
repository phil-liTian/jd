package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.contract.request.LoginOffRequest;
import com.jd.mallcoo.custom.core.client.imssend.ImsSendClient;
import com.jd.mallcoo.custom.core.client.imssend.dto.GetConsumeRecordRequest;
import com.jd.mallcoo.custom.core.client.imssend.dto.ResourceRecordUnitDto;
import com.jd.mallcoo.custom.core.client.imssend.dto.ResponseListModel;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopListByIDsRequest;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopListByIDsResponse;
import com.jd.mallcoo.custom.core.client.mall.dto.ResponseModel;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.collections4.CollectionUtils;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.Duration;
import java.time.LocalDateTime;
import java.util.Collection;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2023-03-01
 */
@Service
public class UserService extends ServiceBase {
    @Autowired
    private ClientUser clientUser;

    @Autowired
    private MallClient clientMall;

    @Autowired
    private ImsSendClient imsSendClient;

    /**
     * 获取清零积分计划
     * @param mallId
     * @param userId
     * @param clearTime
     * @return
     */
    public Double getUsableBonus(long mallId, long userId, LocalDateTime clearTime,Integer clearPlanType) {
        Double bonus = 0D;
        UserExpiredBonusPlanRequest userExpiredBonusPlanRequest = new UserExpiredBonusPlanRequest();
        userExpiredBonusPlanRequest.setUserId(userId);
        userExpiredBonusPlanRequest.setMallId(mallId);
        userExpiredBonusPlanRequest.setClearTime(clearTime);
        userExpiredBonusPlanRequest.setClearPlanType(clearPlanType);
        var result =
                clientUser.getUserExpiredBonusPlan(userExpiredBonusPlanRequest);
        if (result.getCode() != 1) {
            throw new BizException(result.getCode(), result.getMessage());
        }
        if (!CollectionUtils.isEmpty(result.getData())) {
            bonus = result.getData().stream().mapToDouble(p -> p.getBonus()).sum();
        }
        return bonus;
    }

    /**
     * 用户注销
     * @param request
     * @return
     */
    public BizResult loginOff(LoginOffRequest request){
        var user=clientUser.getMallCard(new GetMallCardRequest(request.getMallId(),0,"", request.getMobile() ));
        if(user.getCode()!=1){
            return new BizResult(user.getCode(),user.getMessage());
        }
        var loginOffRequest=new com.jd.mallcoo.custom.core.client.user.dto.LoginOffRequest();
        loginOffRequest.setMallId(request.getMallId());
        loginOffRequest.setUserId(user.getData().getUID());
        loginOffRequest.setLoginOffType(0);
        loginOffRequest.setUserLoginOffWays(1);
        var loginOffRes=clientUser.loginOff(loginOffRequest);
        return new BizResult(loginOffRes.getCode(),loginOffRes.getMessage());
    }

    /**
     * 分页查询用户消费流水
     * @param request
     * @return
     */
    public BizResult<ConsumeBonusListModel> getConsumeBonusList(GetConsumeBonusListRequest request) {
        if(request.getPageSize() == 0 || request.getPageSize() > 100){
            return BizResultUtil.fail("单次最多仅支持查询100条数据");
        }
        // 仅支持查询时间范围为90天内的数据
        if(request.getConsumeStartTime() == null || request.getConsumeEndTime() == null)
            return BizResultUtil.fail("请传入查询的时间范围,最多支持90天");
        long days = Duration.between(request.getConsumeStartTime(), request.getConsumeEndTime()).toDays();
        if(days>90){
            return BizResultUtil.fail("请传入查询的时间范围,最多支持90天");
        }
        UserBaseResponse<ConsumeBonusListModel> consumeBonusListRes = clientUser.GetConsumeBonusList(request);
        if(consumeBonusListRes.getCode()!=1)
            return BizResultUtil.fail(consumeBonusListRes.getMessage());
        // 查询对应商户的二级业态
        if(consumeBonusListRes.getData()!=null && CollectionUtils.isNotEmpty(consumeBonusListRes.getData().getConsBonusDetailList())){
            List<Long> shopIds = consumeBonusListRes.getData().getConsBonusDetailList().stream()
                    .map(e -> e.getShopID()).collect(Collectors.toList());
            ResponseModel<GetShopListByIDsResponse> shopListRes = clientMall.GetShopListByIDs(new GetShopListByIDsRequest(request.getMallId(), shopIds));
            if(shopListRes.getCode() == 1 && shopListRes.getData()!=null && CollectionUtils.isNotEmpty(shopListRes.getData().ShopList)){
                var shopList = shopListRes.getData().ShopList;
                consumeBonusListRes.getData().getConsBonusDetailList().parallelStream().forEach(e->{
                    var shop = shopList.stream()
                            .filter(s->s.ShopID == e.getShopID())
                            .findFirst().orElse(null);
                    if(shop!=null)
                    {
                        e.setCommercialTypeID(shop.CommercialTypeID);
                        e.setCommercialTypeName(shop.CommercialTypeName);
                        e.setSubCommercialTypeName(shop.SubCommercialTypeName);
                        e.setSubCommercialTypeID(shop.SubCommercialTypeID);
                        e.setSubCommercialTypeName(shop.SubCommercialTypeName);
                    }
                });
            }
        }
        return BizResultUtil.success(consumeBonusListRes.getData());
    }

    /**
     * 校验消费是否参与过满赠
     * @param request
     * @return
     */
    public BizResult<ConsumeBonusListModel.ConsBonusDetailModel> checkConsumeForIMS(GetConsumeBonusRequest request) {
        // 流水号码
        if(StringUtils.isBlank(request.getTradeSerialNo())){
            return BizResultUtil.fail("流水号码不能为空");
        }
        GetConsumeBonusListRequest getConsumeBonusListRequest = new GetConsumeBonusListRequest();
        getConsumeBonusListRequest.setMallId(request.getMallId());
        getConsumeBonusListRequest.setPageSize(1);
        getConsumeBonusListRequest.setPagingId(0);
        getConsumeBonusListRequest.setTradeSerialNo(request.getTradeSerialNo());

        UserBaseResponse<ConsumeBonusListModel> consumeBonusListRes = clientUser.GetConsumeBonusList(getConsumeBonusListRequest);
        if(consumeBonusListRes.getCode()!=1
                || consumeBonusListRes.getData() == null
                || CollectionUtils.isEmpty(consumeBonusListRes.getData().getConsBonusDetailList()))
            return BizResultUtil.fail(0,"未参与满赠活动");


        // 查询消费详情
        ConsumeBonusListModel.ConsBonusDetailModel consBonusDetail = consumeBonusListRes.getData()
                .getConsBonusDetailList().get(0);
        // 查询用户信息
        UserBaseResponse<UserCModel> user_res = clientUser.getUser(new GetUserRequest(request.getMallId(), consBonusDetail.getMobile(), 0));
        if(user_res.getCode() !=1 || user_res.getData() == null || user_res.getData().getID() == 0)
        {
            return BizResultUtil.fail(0,"未参与满赠活动");
        }
        // 校验是否参与满赠活动
        ResponseListModel<ResourceRecordUnitDto> imsSend_res = imsSendClient.GetConsumeRecords(new GetConsumeRecordRequest(request.getMallId(),
                user_res.getData().getID(),
                consBonusDetail.getTradeID(),
                consBonusDetail.getTradeTime()));
        if (imsSend_res.getCode() == 1 && CollectionUtils.isNotEmpty(imsSend_res.getData())) {
            if(imsSend_res.getData().stream()
                    .anyMatch(e -> CollectionUtils.isNotEmpty(e.getCoupons()))){
                 return BizResultUtil.success(consBonusDetail);
             }
        }
        return BizResultUtil.fail(0,"未参与满赠活动");
    }
}
