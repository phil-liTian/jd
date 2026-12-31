package com.jd.mallcoo.custom.mpcore.service.custom;

import com.alibaba.fastjson.JSONArray;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ExchangeStatusEnum;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ReduceFeeStatusEnum;
import com.jd.mallcoo.custom.common.enums.dlsdgc.SendCouponStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.response.dlsdgc.UserInfoAndUsableBonusResponse;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.*;
import com.jd.mallcoo.custom.mpcore.client.custom.CustomClient;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.GetMallNameRequest;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.dlsdgc.*;
import com.jd.mallcoo.custom.mp.contract.response.dlsdgc.GiftActivityResponse;
import com.jd.mallcoo.custom.mp.contract.response.dlsdgc.GiftCouponInfoResponse;
import com.jd.mallcoo.custom.mp.contract.response.dlsdgc.GiftExchangeOrderResponse;
import com.jd.mallcoo.custom.mpcore.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.mpcore.client.user.dto.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.dlsdgc.GiftActivityRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.dlsdgc.GiftCouponInfoRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.dlsdgc.GiftExchangeOrderRepository;
import com.jd.mallcoo.custom.mpcore.service.RedisUtils;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.dlsdgc.GiftActivity;
import com.jd.mallcoo.custom.pojo.mongo.custom.dlsdgc.GiftBonusBand;
import com.jd.mallcoo.custom.pojo.mongo.custom.dlsdgc.GiftCouponInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.dlsdgc.GiftExchangeOrder;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.collections4.CollectionUtils;
import org.apache.commons.lang3.StringUtils;
import org.apache.kafka.common.protocol.types.Field;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.function.Function;
import java.util.stream.Collectors;

@Service
public class DLSDGCService extends ServiceBase {

    @Autowired
    private GiftActivityRepository giftActivityRepository;

    @Autowired
    private GiftCouponInfoRepository giftCouponInfoRepository;

    @Autowired
    private GiftExchangeOrderRepository giftExchangeOrderRepository;

    @Autowired
    private ClientCoupon clientCoupon;

    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private CustomClient customClient;

    @Autowired
    private RedisUtils redisTemplate;

    /** 分页 获取 积分兑换活动列表*/
    public BizResult<Pager<GiftActivityResponse>> getGiftActivityList(GiftActivityListRequest request){
        Pager<GiftActivityResponse> pageInfo = giftActivityRepository.qryGiftActivityListPage(request);
        for (GiftActivityResponse activity : pageInfo.getData()) {
            if (activity.getStartTime() != null) {
                activity.setStartTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getStartTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (activity.getEndTime() != null) {
                activity.setEndTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getEndTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (activity.getUpdateTime() != null) {
                activity.setUpdateTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getUpdateTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (activity.getCreateTime() != null) {
                activity.setCreateTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getCreateTime(), DateTimeUtil.DATETIME_FORMAT));
            }
        }
        return new BizResult<>(pageInfo);
    }

    /** 修改积分兑换活动 状态*/
    public BizResult<Boolean> changeGiftActivityStatus(ChangeGiftActivityRequest request){

        GiftActivity entity = GiftActivity.CreateEntity(GiftActivity.class);
        if (request.getStatus() != null){
            if (request.getStatus() == 1) {
                //上线
                entity.setStatus(1);
            }else if (request.getStatus() == 0){
                //下线
                entity.setStatus(0);
            }else if (request.getStatus() == -1){
                //删除
                entity.setIsDel(true);
            }
            entity.setId(request.getId());
            GiftActivity queryById = giftActivityRepository.queryById(entity);
            if (queryById == null) {
                throw new BizException(0, "此活动信息不存在！");
            }
            defaualVal(entity);
            if (giftActivityRepository.updateById(entity)) {
                return new BizResult<>(true);
            }
            throw new BizException(0, "操作失败！");
        }
        throw new BizException(0, "此操作不存在！");

    }

    /** 保存积分换礼 活动配置 */
    public BizResult<Boolean> saveGiftActivityConfig(SaveGiftActivityRequest request){
        GiftActivity activity = GiftActivity.CreateEntity(GiftActivity.class);
        BeanUtils.copyProperties(request, activity);
        activity.setMallid(request.getMallID());
        activity.setBonusBandList(new ArrayList<>());
        for (var band : request.getBonusBandList()) {
            GiftBonusBand bonusBand = new GiftBonusBand();
            bonusBand.setMinBonus(band.getMinBonus());
            bonusBand.setMaxBonus(band.getMaxBonus());
            if(band.getIdentifier().isEmpty()){
                bonusBand.setIdentifier();
            }else{
                bonusBand.setIdentifier(band.getIdentifier());
            }
            activity.getBonusBandList().add(bonusBand);
        }
        if (StringUtils.isNotEmpty(request.getStartTimeStr())){
            activity.setStartTime(DateTimeUtil.getLocalDateTimeFromStr(request.getStartTimeStr(), DateTimeUtil.DATETIME_FORMAT));
        }
        if (StringUtils.isNotEmpty(request.getEndTimeStr())){
            activity.setEndTime(DateTimeUtil.getLocalDateTimeFromStr(request.getEndTimeStr(), DateTimeUtil.DATETIME_FORMAT));
        }
        if (StringUtils.isNotEmpty(request.getClearTimeStr())){
            activity.setClearTime(DateTimeUtil.getLocalDateTimeFromStr(request.getClearTimeStr(), DateTimeUtil.DATETIME_FORMAT));
        }
        if(request.getId()<= 0){
            var avtivityNo = autoIncrementedRepository.getNextCode("DLSDGC", request.getMallID(), GiftActivity.class.getName(),
                    "ActivityNo", "000000000000000");
            activity.setActivityNo(avtivityNo);
            activity.setStatus(0);//默认已下线
        }
        defaualVal(activity);
        //修改或新增
        GiftActivity newActivity = giftActivityRepository.saveEntity(activity);
        //获取活动Id  newActivity.id 存或更新 券信息
//        if(!request.getGiftCouponInfoList().isEmpty()){
//            for (GiftCouponInfoResponse couponInfo: request.getGiftCouponInfoList()
//                 ) {
//                GiftCouponInfo info = GiftCouponInfo.CreateEntity(GiftCouponInfo.class);
//                BeanUtils.copyProperties(couponInfo, info);
//                info.setActivityID(newActivity.getId());
//                giftCouponInfoRepository.saveXADYCMemberDiscount(info);
//            }
//        }

        return new BizResult<>(true);

    }

    /** 保存积分换礼活动 券 配置 */
    public BizResult<Boolean> saveGiftCouponInfo(SaveGiftCouponInfoRequest request){
        GiftCouponInfo entity = GiftCouponInfo.CreateEntity(GiftCouponInfo.class);
        BeanUtils.copyProperties(request, entity);
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        //查询活动
        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getActivityID()).and("MallID")
                .is(request.getMallID());
        var content = giftActivityRepository.queryOne(criteria);
        if(content == null){
            throw new BizException(0, "未找到活动信息");
        }
        //投放券
        try {
            List<GiftCouponInfoResponse> oldCouponInfo = new ArrayList<>();
            List<GiftCouponInfoResponse> newCouponInfo = new ArrayList<>();

            GiftCouponInfoResponse couponInfo = ModelConverterUtil.toVo(request, GiftCouponInfoResponse.class);

            if(request.getPutID() > 0){
                oldCouponInfo.add(couponInfo);
            }else{
                newCouponInfo.add(couponInfo);
            }

            var couponList = ChangeCoupon(oldCouponInfo, newCouponInfo, request.getMallID(), content.getActivityNo(), content.getName(), 46);
            if(!couponList.isEmpty()){
                for (GiftCouponInfoResponse coupon : couponList) {
                    if(coupon.getRuleID() == entity.getRuleID()){
                        entity.setPutID(coupon.getPutID());
                    }
                }
            }
        }catch (Exception ex){
//            throw new BizException(0, "券投放失败，请稍后重试！");
            throw new BizException(0, String.format("券投放失败：%s", ex.getMessage()));
        }
        //修改或新增
        GiftCouponInfo newEntity = giftCouponInfoRepository.saveEntity(entity);
        //修改操作
        if (newEntity == null ) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }

        return new BizResult<>(true);
    }

    /** 更新礼品信息 配置 */
    public BizResult<Boolean> updateGiftInfo(SaveGiftCouponInfoRequest request){
        GiftCouponInfo entity = GiftCouponInfo.CreateEntity(GiftCouponInfo.class);
        entity.setMallid(request.getMallID());
        entity.setId(request.getId());
        entity.setGiftIdentifier(request.getGiftIdentifier());
        entity.setGiftName(request.getGiftName());
        entity.setRemarks(request.getRemarks());
        defaualVal(entity);
        //修改
        GiftCouponInfo newEntity = giftCouponInfoRepository.saveEntity(entity);
        //修改操作
        if (newEntity == null ) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return new BizResult<>(true);
    }


    /** 更新礼品券投放数量 */
    public BizResult<Boolean> updateGiftCouponPutInNum(SaveGiftCouponInfoRequest request){
        GiftCouponInfo entity = GiftCouponInfo.CreateEntity(GiftCouponInfo.class);
        entity.setMallid(request.getMallID());
        entity.setId(request.getId());
        entity.setPutID(request.getPutID());
        entity.setStoreOverCount(request.getStoreOverCount());
        entity.setPutInCount(request.getPutInCount());
        entity.setRemainCount(request.getRemainCount());
        defaualVal(entity);

        //查询活动
        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getActivityID()).and("MallID")
                .is(request.getMallID());
        var content = giftActivityRepository.queryOne(criteria);
        if(content == null){
            throw new BizException(0, "未找到活动信息");
        }
        //投放券
        try {
            List<GiftCouponInfoResponse> oldCouponInfo = new ArrayList<>();
            List<GiftCouponInfoResponse> newCouponInfo = new ArrayList<>();
            GiftCouponInfoResponse couponInfo = ModelConverterUtil.toVo(request, GiftCouponInfoResponse.class);
            if(request.getPutID() > 0){
                oldCouponInfo.add(couponInfo);
                newCouponInfo.add(couponInfo);
            }else{
                newCouponInfo.add(couponInfo);
            }

            var couponList = ChangeCoupon(oldCouponInfo, newCouponInfo, request.getMallID(), content.getActivityNo(), content.getName(), 46);
            if(!couponList.isEmpty()){
                for (GiftCouponInfoResponse coupon : couponList) {
                    if(coupon.getRuleID() == entity.getRuleID()){
                        entity.setPutID(coupon.getPutID());
                    }
                }
            }
        }catch (Exception ex){
            throw new BizException(0, String.format("券投放失败：%s", ex.getMessage()));
        }
        //修改
        GiftCouponInfo newEntity = giftCouponInfoRepository.saveEntity(entity);
        //修改操作
        if (newEntity == null ) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return new BizResult<>(true);
    }


    /** 获取 积分兑换活动详情*/
    public BizResult<GiftActivityResponse> getGiftActivityDetail(GiftActivityDetailRequest request){
        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getActivityId()).and("MallID")
                .is(request.getMallID());
        var content = giftActivityRepository.queryOne(criteria);
        if(content != null){
            GiftActivityResponse result = ModelConverterUtil.toVo(content, GiftActivityResponse.class);

            Criteria couponCriteria = Criteria.where("ActivityID").is(request.getActivityId()).and("MallID")
                    .is(request.getMallID());
            var couponInfos = giftCouponInfoRepository.query(couponCriteria);
            if(couponInfos != null && !couponInfos.isEmpty()){
                List<GiftCouponInfoResponse> infos = ModelConverterUtil.toVos(couponInfos, GiftCouponInfoResponse.class);
                result.setGiftCouponInfoList(infos);
            }

            if (content.getStartTime() != null) {
                result.setStartTimeStr(DateTimeUtil.getLocalDateTimeToStr(content.getStartTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (content.getEndTime() != null) {
                result.setEndTimeStr(DateTimeUtil.getLocalDateTimeToStr(content.getEndTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (content.getClearTime() != null) {
                result.setClearTimeStr(DateTimeUtil.getLocalDateTimeToStr(content.getClearTime(), DateTimeUtil.DATETIME_FORMAT));
            }

            return new BizResult<>(result);
        }
        throw new BizException(0, "未找到活动信息");
    }

    /** 获取 查询礼品券列表*/
    public BizResult<Pager<GiftCouponInfoResponse>> getGiftCouponList(GiftCouponInfoListRequest request){
        if(StringUtils.isNotEmpty(request.getId())){
            Pager<GiftCouponInfoResponse> pageInfo = giftCouponInfoRepository.qryGiftCouponListPage(request);

            for (GiftCouponInfoResponse activity : pageInfo.getData()) {
                if (activity.getUpdateTime() != null) {
                    activity.setUpdateTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getUpdateTime(), DateTimeUtil.DATETIME_FORMAT));
                }
                if (activity.getCreateTime() != null) {
                    activity.setCreateTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getCreateTime(), DateTimeUtil.DATETIME_FORMAT));
                }
            }

            if(pageInfo.getData() != null && !pageInfo.getData().isEmpty()){
                try{
                    List<GetCouponRuleListParam.GetCouponRuleList_In> list_new = pageInfo.getData().stream().map(new Function<GiftCouponInfoResponse, GetCouponRuleListParam.GetCouponRuleList_In>() {
                        @Override
                        public GetCouponRuleListParam.GetCouponRuleList_In apply(GiftCouponInfoResponse userEntity) {
                            GetCouponRuleListParam.GetCouponRuleList_In map = new GetCouponRuleListParam.GetCouponRuleList_In();
                            map.CVRID = userEntity.getRuleID();
                            return map;
                        }
                    }).collect(Collectors.toList());

                    var ruleInList = new GetCouponRuleListParam();
                    ruleInList.GetCouponRuleInList = list_new;
                    var rulesRes = clientCoupon.GetCouponRuleList(ruleInList);
                    if (rulesRes.getCode() == 1)
                    {
                        for (var ruleCoupon: rulesRes.getData().GetCouponRuleOutList) {
                            var inviteCoupon = pageInfo.getData().stream().filter(item -> item.getRuleID() == ruleCoupon.ID).findFirst().orElse(null);
                            if (inviteCoupon != null)
                            {
                                inviteCoupon.setStoreCount(ruleCoupon.StoreCount);
                                inviteCoupon.setStoreOverCount(ruleCoupon.StoreOverGount);
                            }
                        }
                    }
                }catch (Exception ex){

                }
            }

            return new BizResult<>(pageInfo);
        }
        throw new BizException(0, "未找到活动信息");
    }

    /** 删除礼品券 状态*/
    public BizResult<Boolean> deleteGiftCouponStatus(ChangeGiftActivityRequest request){

        GiftCouponInfo entity = GiftCouponInfo.CreateEntity(GiftCouponInfo.class);
        if (request.getStatus() != null){
            if (request.getStatus() == -1){//删除
                entity.setIsDel(true);
            }
            entity.setId(request.getId());
            GiftCouponInfo queryById = giftCouponInfoRepository.queryById(entity);
            if (queryById == null) {
                throw new BizException(0, "此礼品信息不存在！");
            }
            defaualVal(entity);

            //查询活动
            Criteria criteria = Criteria.where(DBConsts.ID).is(queryById.getActivityID()).and("MallID")
                    .is(request.getMallID());
            var activity = giftActivityRepository.queryOne(criteria);
            if(activity == null){
                throw new BizException(0, "未找到活动信息");
            }

            //删除礼品 释放剩余投放券
            try {
                List<GiftCouponInfoResponse> oldCouponInfo = new ArrayList<>();
                List<GiftCouponInfoResponse> newCouponInfo = new ArrayList<>();

                GiftCouponInfoResponse couponInfo = ModelConverterUtil.toVo(queryById, GiftCouponInfoResponse.class);

                if(couponInfo.getPutID() > 0){
                    oldCouponInfo.add(couponInfo);
                }else{
                    newCouponInfo.add(couponInfo);
                }

                var couponList = ChangeCoupon(oldCouponInfo, newCouponInfo, request.getMallID(), activity.getActivityNo(), activity.getName(), 46);

                if (giftCouponInfoRepository.updateById(entity)) {
                    return new BizResult<>(true);
                }
            }catch (Exception ex){
                throw new BizException(0, String.format("投放券释放失败：%s", ex.getMessage()));
            }
        }

        throw new BizException(0, "此操作不存在！");

    }

    /** 分页 获取 积分兑换活动兑换记录*/
    public BizResult<Pager<GiftExchangeOrderResponse>> getGiftExchangeOrderList(GiftExchangeOrderListRequest request){
        Pager<GiftExchangeOrderResponse> pageInfo = giftExchangeOrderRepository.qryGiftExchangeOrderListPage(request);
        for (GiftExchangeOrderResponse activity : pageInfo.getData()) {
            if (activity.getExchangeTime() != null) {
                activity.setExchangeTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getExchangeTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (activity.getCreateTime() != null) {
                activity.setCreateTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getCreateTime(), DateTimeUtil.DATETIME_FORMAT));
            }
        }
        return new BizResult<>(pageInfo);
    }

    /** 分页 获取 积分兑换 礼品列表*/
    public BizResult<Pager<GiftExchangeOrderResponse>> getGiftList(GiftExchangeOrderListRequest request){
        Pager<GiftExchangeOrderResponse> pageInfo = giftExchangeOrderRepository.qryGiftExchangeOrderListPage(request);
        for (GiftExchangeOrderResponse activity : pageInfo.getData()) {
            if (activity.getExchangeTime() != null) {
                activity.setExchangeTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getExchangeTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (activity.getCreateTime() != null) {
                activity.setCreateTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getCreateTime(), DateTimeUtil.DATETIME_FORMAT));
            }
        }
        return new BizResult<>(pageInfo);
    }


    /**
     *
    <summary>
    /// 券库存等调整
    /// </summary>
    /// <param name="oldPutInCoupon">已经申请的券</param>
    /// <param name="newPutInCoupon">新修改的券</param>
    /// <param name="mallid">商场id</param>
    /// <param name="ThirdPartyID">第三方id</param>
    /// <param name="ThirdPartyName">第三方名称</param>
    /// <param name="PutInChannelID">投放渠道id</param>
    /// <returns></returns>
    ///定制积分换礼活动、CustomGiftActivity,渠道名称、投放渠道id=46
     */
    protected List<GiftCouponInfoResponse> ChangeCoupon(List<GiftCouponInfoResponse> oldPutInCoupon, List<GiftCouponInfoResponse> newPutInCoupon, long mallid, String ThirdPartyID, String ThirdPartyName, long PutInChannelID)
    {
        List<PutInCouponEntity> AddPutInCoupon = new ArrayList<>();
        List<PutInCouponEntity> UpdatePutInCoupon = new ArrayList<>();
        List<PutInCouponEntity> DeletePutInCoupon = new ArrayList<>();
        if (newPutInCoupon.size() > 0)
        {
            newPutInCoupon.forEach(coupon ->{
                if(coupon.getPutID() == 0){
                    PutInCouponEntity entity = new PutInCouponEntity();
                    entity.setCardVoucherRuleID(coupon.getRuleID());
                    entity.setIsEPMaxGetInfinite(true);
                    entity.setIsEDMaxGetInfinite(true);
                    entity.setIsEPEDMaxGetInfinite(true);
                    entity.setPutInChannelID(PutInChannelID);
                    entity.setStoreCount(coupon.getPutInCount());
                    entity.setThirdPartyID(ThirdPartyID);
                    entity.setThirdPartyItemID(String.format("%s_%s",ThirdPartyID,coupon.getRuleID()));
                    entity.setThirdPartyName(ThirdPartyName);
                    entity.setType(coupon.getType());//投放券类型
                    AddPutInCoupon.add(entity);
                }else{
                    var oldCoupon = oldPutInCoupon.stream().filter(item -> item.getPutID() == coupon.getPutID()).findFirst().orElse(null);
                    if(oldCoupon != null){
                        var UpdatePutInCount = coupon.getUpdatePutInCount() != null ? coupon.getUpdatePutInCount().intValue() : 0;
                        PutInCouponEntity updateEntity = new PutInCouponEntity();
                        updateEntity.setId(coupon.getPutID());
                        updateEntity.setCardVoucherRuleID(coupon.getRuleID());
                        updateEntity.setIsEPMaxGetInfinite(true);
                        updateEntity.setIsEDMaxGetInfinite(true);
                        updateEntity.setIsEPEDMaxGetInfinite(true);
                        updateEntity.setPutInChannelID(PutInChannelID);
                        updateEntity.setStoreCount(UpdatePutInCount);
                        updateEntity.setThirdPartyID(ThirdPartyID);
                        updateEntity.setThirdPartyItemID(String.format("%s_%s",ThirdPartyID,coupon.getRuleID()));
                        updateEntity.setThirdPartyName(ThirdPartyName);
                        updateEntity.setType(coupon.getType());//投放券类型
                        UpdatePutInCoupon.add(updateEntity);
                    }

                }
            });
        }

        if (oldPutInCoupon.size() > 0)
        {
            oldPutInCoupon.forEach(coupon ->{
                if(newPutInCoupon.stream().filter(x -> x.getPutID() == coupon.getPutID()).count() == 0){
                    PutInCouponEntity deleteEntity = new PutInCouponEntity();
                    deleteEntity.setId(coupon.getPutID());
                    deleteEntity.setPutInChannelID(PutInChannelID);
                    deleteEntity.setThirdPartyID(ThirdPartyID);
                    deleteEntity.setThirdPartyItemID(String.format("%s_%s",ThirdPartyID,coupon.getRuleID()));
                    deleteEntity.setThirdPartyName(ThirdPartyName);
                    deleteEntity.setType(coupon.getType());//投放券类型
                    DeletePutInCoupon.add(deleteEntity);
                }
            });
        }

        var requestModel = new PutInCouponsParam();
        requestModel.setMallId(mallid);
        requestModel.setUserId(getCurrUser().getId());
        requestModel.setUserName(getCurrUser().getName());
        requestModel.setAddPutInCoupon(AddPutInCoupon);
        requestModel.setUpdatePutInCoupon(UpdatePutInCoupon);
        requestModel.setDeletePutInCoupon(DeletePutInCoupon);

        boolean needpost = false;
        if (AddPutInCoupon.size() > 0)
        {
            needpost = true;
        }
        if (UpdatePutInCoupon.size() > 0)
        {
            needpost = true;
        }
        if (DeletePutInCoupon.size() > 0)
        {
            needpost = true;
        }
        if (needpost)
        {
            var putInRes = clientCoupon.putInCouponBatch(requestModel);
            if (putInRes.getCode() == 1)
            {
                if (StringUtils.isNotEmpty(putInRes.getData().getFailKey()))
                {
                    throw new BizException(0, String.format("券投放失败：%s", putInRes.getMessage()));
                }
                if (AddPutInCoupon.size() > 0)
                { //新增需要 更新 投放ID
                    putInRes.getData().getItemResult().forEach((key, val) -> {
                        var putInCoupon = newPutInCoupon.stream().filter(item -> item.getRuleID() == val.getCardVoucherRuleID()).findFirst().orElse(null);
                        if(putInCoupon != null){
                            putInCoupon.setPutID(val.getPutInID());
                        }
                    });
                }
            }
            else
            {
                throw new BizException(0, String.format("券投放失败：%s", putInRes.getMessage()));
            }
        }
        return newPutInCoupon;
    }
    /**
     * 获取订单日志
     * @param request
     * @return
     */
    public BizResult<List<OperateLogDto>> getGiftExchangeOrderLogs(IdRequest request){
        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getId()).and("MallID")
                .is(request.getMallID());
        var giftExchangeOrder = giftExchangeOrderRepository.queryOne(criteria);
        if(giftExchangeOrder==null){
            return new BizResult<>(0,"未找到当前订单");
        }
        return  new BizResult<>(ModelConverterUtil.toVos(giftExchangeOrder.getLogs(),OperateLogDto.class));
    }

    /**
     * 获取可参与的积分
     * @param request
     * @return
     */
    public Double getUsableBonus(UsableBonusRequest request) {
        Double bonus = 0D;
        var activity = giftActivityRepository.getGiftActivity(request.getId());
        if (activity == null) {
            throw new BizException(0, "未找到活动配置信息");
        }
        //获取用户信息
        try {
            //region 查询用户信息
            var user = clientUser.getUser(new GetUserRequest(request.getMallID(), request.getMobile()));
            //表示成功
            if (user.getCode()==1)
            {
                var userId=user.getData().getId();
                UserExpiredBonusPlanRequest userExpiredBonusPlanRequest = new UserExpiredBonusPlanRequest();
                userExpiredBonusPlanRequest.setUserId(userId);
                userExpiredBonusPlanRequest.setMallId(request.getMallID());
                userExpiredBonusPlanRequest.setClearTime(activity.getClearTime());
                var result = clientUser
                        .getUserExpiredBonusPlan(userExpiredBonusPlanRequest);
                if (result.getCode() != 1) {
                    throw new BizException(result.getCode(), result.getMessage());
                }
                if (!CollectionUtils.isEmpty(result.getData())) {
                    bonus = result.getData().stream().mapToDouble(p -> p.getBonus()).sum();
                }
                return bonus;
                //endregion
            }else{
                throw new BizException(user.getCode(), user.getMessage());
            }
        }catch (Exception ex){
            throw new BizException(0, ex.getMessage());
        }
    }

    /**
     * 获取可参与积分及礼品兑换券信息
     * @param request
     * @return
     */
    public GiftActivityResponse getGiftCouponInfo(UsableBonusRequest request) {
        var activity = giftActivityRepository.getGiftActivity(request.getId());
        if (activity == null) {
            throw new BizException(0, "未找到活动配置信息");
        }
        if(activity.getStatus()==null||activity.getStatus()!=1){
            throw new BizException(0, "未找到活动配置信息");
        }

        var userAndBonusData = getUserInfoAndUsableBonus(request);
        if (userAndBonusData == null) {
            throw new BizException(0, "未找到相关用户信息");
        }

        //region 加缓存 单用户15秒限制
//        var redisKey = String.format("DLSDGC_ExchangeGift:%d_%d", request.getMallID(), userAndBonusData.getUserID());
//        if(redisTemplate.exists(redisKey)){
//            throw new BizException(0, "同一用户请勿频繁操作,请稍后再试");
//        }
        //endregion

//        var bonus = getUsableBonus(request);
        var bonus = userAndBonusData.getUsableBonus();
        GiftActivityResponse result = new GiftActivityResponse();
        BeanUtils.copyProperties(activity, result);
        result.setUsableBonus(bonus);
        result.setLevel(userAndBonusData.getCardTitle());
        result.setCardNo(userAndBonusData.getCardNo());
        result.setNickName(StringUtils.isEmpty(userAndBonusData.getUserName())?userAndBonusData.getNickName(): userAndBonusData.getUserName());

        if (activity.getStartTime() != null) {
            result.setStartTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getStartTime(), DateTimeUtil.DATETIME_FORMAT));
        }
        if (activity.getEndTime() != null) {
            result.setEndTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getEndTime(), DateTimeUtil.DATETIME_FORMAT));
        }
        if (activity.getClearTime() != null) {
            result.setClearTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getClearTime(), DateTimeUtil.DATETIME_FORMAT));
        }
        List<String> giftIdentity = new ArrayList<>();
        result.setBonusBandList(new ArrayList<>());
        if (bonus != null && bonus >= 0) {
            //判断档位
            for (var bonusBand : activity.getBonusBandList()
            ) {
                if (bonus >= bonusBand.getMinBonus() && bonus < bonusBand.getMaxBonus()) {
                    //拿到对应 identity
                    giftIdentity.add(bonusBand.getIdentifier());
                    var bonusInfo = new com.jd.mallcoo.custom.mp.contract.response.dlsdgc.GiftBonusBand();
                    BeanUtils.copyProperties(bonusBand, bonusInfo);
                    result.getBonusBandList().add(bonusInfo);
                }
            }
        }
        result.setGiftCouponInfoList(new ArrayList<>());
        //查询礼品券列表
        if (CollectionUtils.isNotEmpty(giftIdentity)) {
            Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and("ActivityID").is(request.getId());
            criteria.and("GiftIdentifier").in(giftIdentity);
            var couponInfos = giftCouponInfoRepository.query(criteria);
            if (!couponInfos.isEmpty()) {
                var couponList = ModelConverterUtil.toVos(couponInfos, GiftCouponInfoResponse.class);
                result.setGiftCouponInfoList(couponList);
            }
        }
        return result;
    }

    public UserInfoAndUsableBonusResponse getUserInfoAndUsableBonus(UsableBonusRequest request){

        Double bonus = 0D;
        UserInfoAndUsableBonusResponse result = new UserInfoAndUsableBonusResponse();

        var activity = giftActivityRepository.getGiftActivity(request.getId());
        if (activity == null) {
            throw new BizException(0, "未找到活动配置信息");
        }

        //获取用户信息
        try {
            //region 获取会员信息
            var cardData = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), 0, request.getCardNO(), request.getMobile()));
            if (cardData.getCode() != 1) {
                throw new BizException(cardData.getCode(), cardData.getMessage());
            }
            var userId=cardData.getData().getUID();
            //endregion

            //region 获取用户信息
            var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), request.getMobile(), userId));
            if (userData.getCode() != 1) {
                throw new BizException(userData.getCode(), userData.getMessage());
            }
            //endregion
//            var userId=userData.getData().getId();

            //region 获取会员信息

            result.setCardTitle(cardData.getData().getCardTitle());
            result.setNickName(userData.getData().getNickName());
            result.setUserName(userData.getData().getUserName());
            result.setUserID(cardData.getData().getUID());
            result.setCardNo(cardData.getData().getCardNo());
            result.setMobile(cardData.getData().getMobile());

            UserExpiredBonusPlanRequest userExpiredBonusPlanRequest = new UserExpiredBonusPlanRequest();
            userExpiredBonusPlanRequest.setUserId(userId);
            userExpiredBonusPlanRequest.setMallId(request.getMallID());
            userExpiredBonusPlanRequest.setClearTime(activity.getClearTime());
            var resultPlan = clientUser
                    .getUserExpiredBonusPlan(userExpiredBonusPlanRequest);
            if (resultPlan.getCode() != 1) {
                throw new BizException(resultPlan.getCode(), resultPlan.getMessage());
            }
            if (!CollectionUtils.isEmpty(resultPlan.getData())) {
                bonus = resultPlan.getData().stream().mapToDouble(p -> p.getBonus()).sum();
            }
            result.setUsableBonus(bonus);

            return result;
            //endregion
        }catch (Exception ex){
            throw new BizException(0, ex.getMessage());
        }

    }

    /**
     * 兑换礼品
     *
     * @param request
     * @return
     */
    public Boolean doExchangeGift(DoExchangeGiftRequest request) {


        //region 礼品活动校验
        var activity = giftActivityRepository.getGiftActivity(request.getActivityId());
        var now= LocalDateTime.now();
        if (activity == null) {
            throw new BizException(0, "未找到活动配置信息");
        }
        if(activity.getStartTime().isAfter(now)){
            throw new BizException(0, "活动未开始");
        }
        if(activity.getEndTime().isBefore(now)){
            throw new BizException(0, "活动已结束");
        }
        if(activity.getBonusBandList().isEmpty()){
            throw new BizException(0, "礼品信息有误");
        }
        var gift = giftCouponInfoRepository.getGiftCoupon(request.getGiftId());
        if (gift == null) {
            throw new BizException(0, "未找到礼品配置信息");
        }
        if (gift.getRemainCount()==null||gift.getRemainCount() < 1) {
            throw new BizException(0, "礼品库存不足");
        }
        //endregion

        //region 用户信息及可用积分
        var bonusRequest = new UsableBonusRequest();
        bonusRequest.setId(request.getActivityId());
        bonusRequest.setMobile(request.getMobile());
        bonusRequest.setCardNO(request.getCardNO());
        bonusRequest.setMallID(request.getMallID());

        var userAndBonusData = getUserInfoAndUsableBonus(bonusRequest);
        if (userAndBonusData == null) {
            throw new BizException(0, "未找到相关用户信息");
        }

        //region 加缓存 单用户15秒限制
        var redisKey = String.format("DLSDGC_ExchangeGift:%d_%d_%d", request.getMallID(), request.getActivityId(), userAndBonusData.getUserID());
        if(redisTemplate.exists(redisKey)){
            throw new BizException(0, "请勿频繁操作");
        }
        //记录兑换，防止频繁操作
        redisTemplate.set(redisKey, userAndBonusData.getUserID(),2L);//15s
        //endregion

        //region  是否兑换过
        if(giftExchangeOrderRepository.existsOrderByUserID(activity.getId(), userAndBonusData.getUserID())){
            throw new BizException(0, "当前用户已参加过该活动");
        }
        //endregion



        var bonus = userAndBonusData.getUsableBonus();
        if (bonus != request.getBonus()) {
            throw new BizException(0, "积分异常，请刷新重试");
        }

        var bonusBand = activity.getBonusBandList().stream().filter(e -> e.getIdentifier().equals(gift.getGiftIdentifier())).findFirst().get();
        if (bonusBand == null) {
            throw new BizException(0, "礼品信息有误");
        }
        if (bonus < bonusBand.getMinBonus() || bonus > bonusBand.getMaxBonus()) {
            throw new BizException(0, "您没有兑换的权限");
        }
        //endregion

        //region 扣减库存
        var giftExchange = giftCouponInfoRepository.UpdateCouponCount(gift.getId(), 1);
        //endregion

        //region 初始化订单数据
        var orderNo = autoIncrementedRepository.getNextCode("DaLianShiDai", 1000000, GiftExchangeOrder.class.getName(),
                "OrderNum", "000000000000000");
        GiftExchangeOrder giftExchangeOrder = new GiftExchangeOrder();
        giftExchangeOrder.setUpdateTime(LocalDateTime.now());
        giftExchangeOrder.setCreateTime(LocalDateTime.now());
        giftExchangeOrder.setMallid(request.getMallID());
        giftExchangeOrder.setOrderNum(orderNo);
        giftExchangeOrder.setUserId(userAndBonusData.getUserID());
        giftExchangeOrder.setMemberCard(userAndBonusData.getCardNo());
        giftExchangeOrder.setMobile(userAndBonusData.getMobile());
        giftExchangeOrder.setActivityID(request.getActivityId());
        giftExchangeOrder.setActivityName(activity.getName());
        giftExchangeOrder.setGiftId(gift.getId());
        giftExchangeOrder.setGiftName(gift.getGiftName());
        giftExchangeOrder.setCouponName(gift.getCouponName());
        giftExchangeOrder.setRuleNo(gift.getRuleNo());
        giftExchangeOrder.setExchangeTime(LocalDateTime.now());
        giftExchangeOrder.setDeductBonus(request.getBonus());
        giftExchangeOrder.setExchangeStatus(ExchangeStatusEnum.EXCHANGING.getCode());
        giftExchangeOrder.setReduceFeeStatus(ReduceFeeStatusEnum.UnReduce.getCode());
        giftExchangeOrder.setSendCouponStatus(SendCouponStatusEnum.UN_SEND_COUPON.getCode());
        giftExchangeOrder.setIsDel(false);
        giftExchangeOrder.setLogs(new ArrayList<>() {{
            add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), StringUtils.join("uid:",userAndBonusData.getUserID(),";name:",userAndBonusData.getUserName(),"创建订单成功,扣减礼品库存：1")));
        }});
        giftExchangeOrder = giftExchangeOrderRepository.saveEntity(giftExchangeOrder);
        //endregion

        //region 扣减积分
        ReduceFeeStatusEnum reduceFeeStatus = ReduceFeeStatusEnum.Reduced;
        String reduceFeeMsg = "";
        BonusPostRequest bonusPost = new BonusPostRequest();
        bonusPost.setBonus(-request.getBonus());
        bonusPost.setBonusAction(1000);
        bonusPost.setBonusTime(LocalDateTime.now());
        bonusPost.setCreatorID(userAndBonusData.getUserID());
        bonusPost.setCreator(userAndBonusData.getUserName());
        bonusPost.setMallID(request.getMallID());
        bonusPost.setReason("定制积分换礼-".concat(activity.getName()).concat(gift.getGiftName()));
        bonusPost.setUserID(userAndBonusData.getUserID());
        bonusPost.setCost(0);
        bonusPost.setPwd("");
        bonusPost.setRefID(request.getMallID() + "_" + userAndBonusData.getUserID() + "_" + giftExchangeOrder.getUserId() + "_" + giftExchangeOrder.getOrderNum());
        try {
            var bonusResult = clientUser.ModifyVipBonus(bonusPost);
            if (bonusResult.getCode() != 1) {
                reduceFeeStatus = ReduceFeeStatusEnum.Failed;
                reduceFeeMsg = bonusResult.getMessage();
            }
        } catch (Exception ex) {
            reduceFeeStatus = ReduceFeeStatusEnum.Timeout;
            reduceFeeMsg = ex.getMessage();
        }
        if (reduceFeeStatus == ReduceFeeStatusEnum.Failed) {
            //扣减积分异常
            giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), ExchangeStatusEnum.FAILED,
                    ReduceFeeStatusEnum.Failed, null,
                    new OperateLog(userAndBonusData.getUserID(), userAndBonusData.getUserName(), LocalDateTime.now(),
                            StringUtils.join("uid:",userAndBonusData.getUserID(),";name:",userAndBonusData.getUserName(),"积分扣减失败:",reduceFeeMsg)));
            //region 恢复库存
            var giftExchangeAdd = giftCouponInfoRepository.UpdateCouponCount(gift.getId(), -1);
            //endregion
            giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), null, null, null,
                    new OperateLog(getCurrUser().getId(),
                            getCurrUser().getName(),
                            LocalDateTime.now(),
                            StringUtils.join("uid:",userAndBonusData.getUserID(),";name:",userAndBonusData.getUserName(),"积分扣减失败,".concat(giftExchangeAdd ? "恢复礼品库存：1" : "恢复礼品库存失败")))
            );
            throw new BizException(0, "礼品兑换失败，请详询客服");
        } else if (reduceFeeStatus == ReduceFeeStatusEnum.Timeout) {
            giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), null,
                    ReduceFeeStatusEnum.Timeout, null,
                    new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
                            StringUtils.join("uid:",userAndBonusData.getUserID(),";name:",userAndBonusData.getUserName(),"积分扣减失败:".concat(reduceFeeMsg))));
            throw new BizException(0, "礼品兑换失败，请详询客服");
        }else{
            giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), null,
                    ReduceFeeStatusEnum.Reduced, null,
                    new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
                            StringUtils.join("uid:",userAndBonusData.getUserID(),";name:",userAndBonusData.getUserName(),"积分扣减成功:".concat(String.valueOf(request.getBonus())))));
        }
        //endregion

        //region 发券
        SendCouponStatusEnum sendCouponStatus = SendCouponStatusEnum.SENT_COUPON;
        String sendCouponMsg = "";
        LocalDateTime expiredTime=null;
        String vCode="";
        String sendCouponThirdMsg="";
        var userCouponList = new ArrayList<SendCouponUserInfo>();
        SendCouponUserInfo userCoupon = new SendCouponUserInfo();
        userCoupon.CardNo = userAndBonusData.getCardNo();
        userCoupon.Mobile = userAndBonusData.getMobile();
        userCoupon.PICMID = gift.getPutID();
        userCoupon.UserID = userAndBonusData.getUserID();
        userCoupon.UserName = userAndBonusData.getUserName();
        userCoupon.TraceID = activity.getId() + "_" +
                gift.getId() + "_" + giftExchangeOrder.getId();
        userCoupon.BussinessID = giftExchangeOrder.getOrderNum();
        userCouponList.add(userCoupon);
        SendCouponRequest sendCouponRequest =new SendCouponRequest();
        sendCouponRequest.MallID=request.getMallID();
        sendCouponRequest.ReceiveState=1;
        sendCouponRequest.ChangeChannel=59;
        sendCouponRequest.IsAllSuccess=true;
        sendCouponRequest.ChangePlatform=11;
        sendCouponRequest.UserList=userCouponList;
        try {
            var sendCoupon=clientCoupon.SendCoupon(sendCouponRequest);
            sendCouponThirdMsg= JSONArray.toJSON(sendCoupon).toString();
            if(sendCoupon.getCode()!=1) {
                //发券失败
                sendCouponStatus = SendCouponStatusEnum.SEND_COUPON_FAILED;
                sendCouponMsg = sendCoupon.getMessage();
            }else if(sendCoupon.getData()==null||sendCoupon.getData().size()!=1)
            {
                sendCouponStatus = SendCouponStatusEnum.SEND_COUPON_FAILED;
                sendCouponMsg = "券返回参数异常".concat(JSONArray.toJSON(sendCoupon).toString());
            }else{
                expiredTime=sendCoupon.getData().get(0).OverdueTime;
                vCode=sendCoupon.getData().get(0).VCode;
            }
        }catch (Exception ex)
        {
            sendCouponStatus = SendCouponStatusEnum.SEND_COUPON_TIMEOUT;
            sendCouponMsg = ex.getMessage();
            sendCouponThirdMsg=JSONArray.toJSON(sendCouponRequest).toString();
        }
        if(sendCouponStatus==SendCouponStatusEnum.SEND_COUPON_FAILED){
            giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), ExchangeStatusEnum.FAILED,
                    null, SendCouponStatusEnum.SEND_COUPON_FAILED,
                    new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
                            StringUtils.join("uid:",userAndBonusData.getUserID(),";name:",userAndBonusData.getUserName(),"发券失败:".concat(sendCouponMsg).concat(sendCouponThirdMsg))));
            //region 回滚库存
            boolean giftExchangeAdd = giftCouponInfoRepository.UpdateCouponCount(gift.getId(), -1);
            giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), null, null, null,
                    new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
                            StringUtils.join("uid:",userAndBonusData.getUserID(),";name:",userAndBonusData.getUserName(),"发券失败,".concat(giftExchangeAdd ? "恢复礼品库存：1" : "恢复礼品库存失败")))
            );
            //endregion
            //region 回滚积分
            try {
                ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest=new ModifyVipBonusRevokeRequest();
                modifyVipBonusRevokeRequest.setMallID(bonusPost.getMallID());
                modifyVipBonusRevokeRequest.setUserID(bonusPost.getUserID());
                modifyVipBonusRevokeRequest.setBonusAction(bonusPost.getBonusAction());
                modifyVipBonusRevokeRequest.setBonus(-bonusPost.getBonus());
                modifyVipBonusRevokeRequest.setRollBackRefID(bonusPost.getRefID()+"_Revoke");
                modifyVipBonusRevokeRequest.setRefID(bonusPost.getRefID());
                var revokeResult=clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
                if(revokeResult.getCode()==1){
                    giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), null, ReduceFeeStatusEnum.Returned, null,
                            new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
                                    StringUtils.join("uid:",userAndBonusData.getUserID(),";name:",userAndBonusData.getUserName(),"发券失败,回滚积分成功:".concat(revokeResult.getMessage()).concat("请求参数：").concat(JSONArray.toJSON(modifyVipBonusRevokeRequest).toString()).concat(";返回值:")
                                            .concat(JSONArray.toJSON(revokeResult).toString()).concat(";"))));
                }else{
                    giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), null, ReduceFeeStatusEnum.ReturnedFail, null,
                            new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
                                    StringUtils.join("uid:",userAndBonusData.getUserID(),";name:",userAndBonusData.getUserName(),"发券失败,回滚积分失败;请求参数：".concat(JSONArray.toJSON(modifyVipBonusRevokeRequest).toString()).concat(";返回值:")
                                            .concat(JSONArray.toJSON(revokeResult).toString()).concat(";"))));
                }
            }catch (Exception ex){
                giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), null, ReduceFeeStatusEnum.ReturnedFail, null,
                        new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
                                StringUtils.join("uid:",userAndBonusData.getUserID(),";name:",userAndBonusData.getUserName(),"发券失败,回滚积分失败:".concat(ex.getMessage()))));
            }
            //endregion
            throw new BizException(0, "礼品兑换失败，请详询客服");
        }else if (sendCouponStatus==SendCouponStatusEnum.SEND_COUPON_TIMEOUT){

            giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), ExchangeStatusEnum.FAILED,
                    null, SendCouponStatusEnum.SEND_COUPON_TIMEOUT,
                    new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
                            StringUtils.join("uid:",userAndBonusData.getUserID(),";name:",userAndBonusData.getUserName(),"发券超时:".concat(sendCouponMsg).concat(sendCouponThirdMsg))));
            throw new BizException(0, "礼品兑换失败，请详询客服");
        }
        giftExchangeOrderRepository.updateCouponVCode(giftExchangeOrder.getId(),expiredTime,vCode);
        giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), ExchangeStatusEnum.SUCCESS,
                ReduceFeeStatusEnum.Reduced, SendCouponStatusEnum.SENT_COUPON,
                new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
                        StringUtils.join("uid:",userAndBonusData.getUserID(),";name:",userAndBonusData.getUserName(),"扣减积分成功，发券成功")));
        //endregion

        //region 核销券
        try {

            //查询商场名称
            var mallNameRequest = new GetMallNameRequest();
            mallNameRequest.setMallID(request.getMallID());
            var mallName = customClient.GetMallName(mallNameRequest);
            if(mallName.getCode() != 1){
                giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), ExchangeStatusEnum.SUCCESS,
                        ReduceFeeStatusEnum.Reduced, SendCouponStatusEnum.USE_COUPON_FAILED,
                        new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
                                StringUtils.join("uid:", userAndBonusData.getUserID(), ";name:", userAndBonusData.getUserName(), "礼品兑换成功，获取商场名称，核销失败")));

                throw new BizException(0, "礼品兑换成功，获取商场名称，核销失败");
            }

            UseCouponRequest useCouponRequest = new UseCouponRequest();
            useCouponRequest.MallID = giftExchangeOrder.getMallid();
            useCouponRequest.MallName = mallName.getData();// getCurrUser().getMallName();
            useCouponRequest.UseShopID = 0L;
            useCouponRequest.UseShopName = null;
            useCouponRequest.IsAllSuccess = true;
            useCouponRequest.ChangeChannel = 59;
            useCouponRequest.ChangePlatform = 2;
            List<UseCouponInputModel> useInfoList = new ArrayList<>();
            var useInfo = new UseCouponInputModel();
            useInfo.VCode = vCode ;//giftExchangeOrder.getCouponVCode();
            useInfoList.add(useInfo);
            useCouponRequest.UseInfoList = useInfoList;
            useCouponRequest.OperatorID = getCurrUser().getId();
            useCouponRequest.OperatorName = getCurrUser().getName();
            useCouponRequest.OrderNo = giftExchangeOrder.getOrderNum();

            var useRes=clientCoupon.UseCoupon(useCouponRequest);

            if (useRes.getCode() == 1)
            { //核销成功

                giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), ExchangeStatusEnum.SUCCESS,
                        ReduceFeeStatusEnum.Reduced, SendCouponStatusEnum.USE_COUPON,
                        new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
                                StringUtils.join("uid:",userAndBonusData.getUserID(),";name:",userAndBonusData.getUserName(),"核销券成功")));

                return true;
            }
            else {
                giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), ExchangeStatusEnum.SUCCESS,
                        ReduceFeeStatusEnum.Reduced, SendCouponStatusEnum.USE_COUPON_FAILED,
                        new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
                                StringUtils.join("uid:", userAndBonusData.getUserID(), ";name:", userAndBonusData.getUserName(), "发券成功，券核销失败")));

                throw new BizException(0,  useRes.getMessage());

            }
        }catch (Exception ex)
        {
            giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), ExchangeStatusEnum.SUCCESS,
                    ReduceFeeStatusEnum.Reduced, SendCouponStatusEnum.USE_COUPON_FAILED,
                    new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
                            StringUtils.join("uid:", userAndBonusData.getUserID(), ";name:", userAndBonusData.getUserName(), "礼品兑换成功，核销失败; ")));

            throw new BizException(0, ex.getMessage());
        }
        //endregion
//        return true;
    }


}
