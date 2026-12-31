package com.jd.mallcoo.task.core.objmapping;

import com.jd.mallcoo.pojo.entity.*;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.info.CouponAffiliate;
import com.jd.mallcoo.pojo.keep.SendCouponSyncTask_Keep;
import com.jd.mallcoo.pojo.keep.SendCouponTaskDetail_Keep;
import com.jd.mallcoo.pojo.keep.SendCouponTask_Keep;
import com.jd.mallcoo.pojo.taskz.SendCouponSyncTask;
import com.jd.mallcoo.pojo.taskz.SendCouponTask;
import com.jd.mallcoo.pojo.taskz.SendCouponTaskDetail;
import com.jd.mallcoo.pojo.taskz.ShopRelationTask;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.SendCoupon_UserInfo;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.SendCouponParam;
import com.jd.mallcoo.service.inner.contract.v1.taskz.entity.ChannelInformEntity_In;
import com.jd.mallcoo.service.inner.contract.v1.taskz.model.ShopRelationMqModel;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

/**
 * 优惠券映射配置类
 * 基于AutoMapper的C#配置转换而来
 * @author gelian
 * @date 2025/2/27
 */
@Mapper
public interface CouponMapping {
    CouponMapping INSTANCE = getMapper(CouponMapping.class);

    // 公用映射
    GraphicDesc mapGraphicDesc(GraphicDesc source);
    List<GraphicDesc> mapGraphicDescs(List<GraphicDesc> source);
    
    JoinShop mapJoinShop(JoinShop source);
    List<JoinShop> mapJoinShops(List<JoinShop> source);
    
    JoinMall mapJoinMall(JoinMall source);
    List<JoinMall> mapJoinMalls(List<JoinMall> source);
    
    DailyPartTime mapDailyPartTime(DailyPartTime source);
    List<DailyPartTime> mapDailyPartTimes(List<DailyPartTime> source);
    
    UseButton mapUseButton(UseButton source);
    List<UseButton> mapUseButtons(List<UseButton> source);

    // 异步发券映射
    SendCouponTask_Keep mapSendCouponTaskToSendCouponTaskKeep(SendCouponTask source);
    List<SendCouponTask_Keep> mapSendCouponTasksToSendCouponTaskKeeps(List<SendCouponTask> source);
    
    SendCouponTaskDetail_Keep mapSendCouponTaskDetailToSendCouponTaskDetailKeep(SendCouponTaskDetail source);
    List<SendCouponTaskDetail_Keep> mapSendCouponTaskDetailsToSendCouponTaskDetailKeeps(List<SendCouponTaskDetail> source);
    
    SendCouponParam mapSendCouponTaskToSendCouponParam(SendCouponTask source);
    List<SendCouponParam> mapSendCouponTasksToSendCouponParams(List<SendCouponTask> source);
    
    SendCoupon_UserInfo mapSendCouponTaskDetailToSendCouponUserInfo(SendCouponTaskDetail source);
    List<SendCoupon_UserInfo> mapSendCouponTaskDetailsToSendCouponUserInfos(List<SendCouponTaskDetail> source);
    
    @Mapping(target = "CVIID", source = "id")
    @Mapping(target = "CVRID", source = "couponCenterRuleID")
    @Mapping(target = "PICMID", source = "putInCouponManageID")
    ChannelInformEntity_In mapCardVoucherInfoToChannelInformEntityIn(CardVoucherInfo source);
    
    List<ChannelInformEntity_In> mapCardVoucherInfosToChannelInformEntityIns(List<CardVoucherInfo> source);
    
    ChannelInformEntity_In mapSendCouponTaskDetailToChannelInformEntityIn(SendCouponTaskDetail source);
    List<ChannelInformEntity_In> mapSendCouponTaskDetailsToChannelInformEntityIns(List<SendCouponTaskDetail> source);

    // 商户关联业务任务映射
    ShopRelationMqModel mapShopRelationTaskToShopRelationMqModel(ShopRelationTask source);
    List<ShopRelationMqModel> mapShopRelationTasksToShopRelationMqModels(List<ShopRelationTask> source);

    // 大数据表刷数据映射
    CouponAffiliate mapCouponAffiliate(CouponAffiliate source);
    List<CouponAffiliate> mapCouponAffiliates(List<CouponAffiliate> source);

    SendCouponSyncTask_Keep mapSendCouponSyncTaskToKeep(SendCouponSyncTask task);
}