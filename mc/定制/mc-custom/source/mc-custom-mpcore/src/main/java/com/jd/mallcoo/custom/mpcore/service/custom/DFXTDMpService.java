package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.enums.PayTypeEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.dfxtd.GetInviteActivityListRequest;
import com.jd.mallcoo.custom.mp.contract.request.dfxtd.GetInviteRecordListRequest;
import com.jd.mallcoo.custom.mp.contract.request.dfxtd.SaveInviteActivityRequest;
import com.jd.mallcoo.custom.mp.contract.request.dfxtd.UpdateActivityStatusRequest;
import com.jd.mallcoo.custom.mp.contract.request.xingheCZK.GetShoppingCardOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.response.dfxtd.GetInviteRecordResponse;
import com.jd.mallcoo.custom.mp.contract.response.dfxtd.InviteActivityDtoResponse;
import com.jd.mallcoo.custom.mp.contract.response.huiju.CouponInformationModel;
import com.jd.mallcoo.custom.mp.contract.response.xingheCZK.RewardRecordDTO;
import com.jd.mallcoo.custom.mp.contract.response.xingheCZK.ShoppingCardOrderResponse;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.dfxtd.InviteActivityRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.dfxtd.InviteRecordRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.dfxtd.InviteRewardRecordRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.dfxtd.DFXTDInviteActivity;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;
import java.util.stream.Collectors;

@Service
public class DFXTDMpService extends ServiceBase {

    @Autowired
    private InviteActivityRepository activityRepository;
    @Autowired
    private InviteRecordRepository inviteRecordRepository;
    @Autowired
    private InviteRewardRecordRepository rewardRecordRepository;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;

    /**
     * 定制项目统一 券投放渠道ID
     * 定制发券
     * 投放渠道 57
     * 发券/核销枚举 71
     */
    private final int inviteChannelID = 57;


    /**
     * 查询活动列表
     */
    public Pager<InviteActivityDtoResponse> getActivityList(GetInviteActivityListRequest request){

        Pager<InviteActivityDtoResponse> pageInfo = activityRepository.qryInviteActivityPage(request);

        return pageInfo;
    }

    /**
     * 查询活动详情
     */
    public InviteActivityDtoResponse getActivityDetail(IdRequest request){

        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getId()).and("MallID")
                .is(request.getMallID());
        var activity = activityRepository.queryOne(criteria);
        if(activity != null){
            //region 查询券中心剩余库存
            if(!CollectionUtils.isEmpty(activity.getRewardCouponInfoList())){
                var couponList = RefreshCouponInfo(activity.getRewardCouponInfoList());
                if(!CollectionUtils.isEmpty(couponList)){
                    for(var couponInfo : activity.getRewardCouponInfoList()){
                        var rewardCoupon = couponList.stream().filter(dbCoupon -> dbCoupon.getRuleID() == couponInfo.getRuleID()).findFirst().orElse(null);
                        if(rewardCoupon != null){
                            couponInfo.setStoreOverCount(rewardCoupon.getStoreOverCount());
                            couponInfo.setStoreCount(rewardCoupon.getStoreCount());
                        }
                    }
                }
            }
            //endregion

            return ModelConverterUtil.toVo(activity, InviteActivityDtoResponse.class);
        }

        throw new BizException(0, "未查询到提货卡详情！");
    }


    /**
     * 保存/更新配置
     */
    public Boolean saveActivityConfig(SaveInviteActivityRequest request){

        //实体构建
        DFXTDInviteActivity entity = ModelConverterUtil.toVo(request, DFXTDInviteActivity.class);
        entity = entity.CreateEntity(true);
        entity.setId(request.getId());
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        if (entity.getStartTime().compareTo(entity.getEndTime()) == 0) {
            throw new BizException(0, "操作失败，活动有效期异常！");
        }

        if (request.getId() <= 0) {
            var itemNo = autoIncrementedStringRepository.getNextCode(""+ DateTimeUtil.getCurrentTimeStampOfSec(), request.getMallID(), DFXTDInviteActivity.class.getName(),
                    "ActivityNo", "0");
            entity.setActivityNo(itemNo);
            entity.setJoinCount(0);
        }
        if(request.getId() > 0 || entity.getJoinCount() > 0){
            entity.delChange("JoinCount");
        }

        List<CouponInformationModel> oldCouponInfo = new ArrayList<>();
        List<CouponInformationModel> newCouponInfo = new ArrayList<>();
        //无奖励券，去除券配置
        if(!request.isHasRewardCoupon()){
            request.setRewardCouponInfoList(null);
            entity.setRewardCouponInfoList(null);
        }
        //计算 多券，投放量
        if(!CollectionUtils.isEmpty(request.getRewardCouponInfoList())){
            for (CouponInformationModel couponModel : request.getRewardCouponInfoList()) {
                couponModel.setPutInCount(request.getLimitCount());
                if(couponModel.getSendCount() != null && couponModel.getSendCount() > 0){
                    couponModel.setPutInCount(couponModel.getSendCount() * request.getLimitCount());
                }
            }
        }

        if(request.getId() > 0){
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
            DFXTDInviteActivity dbCard = activityRepository.queryOne(criteria, true);

            if(!CollectionUtils.isEmpty(dbCard.getRewardCouponInfoList())){
                Set<Long> requestRuleIDs = new HashSet<>();
                if(!CollectionUtils.isEmpty(request.getRewardCouponInfoList())){
                    requestRuleIDs = request.getRewardCouponInfoList().stream()
                            .map(CouponInformationModel::getRuleID)
                            .collect(Collectors.toSet());
                }
                Set<Long> finalRequestRuleIDs = requestRuleIDs;
                List<CouponInfoModel> oldCouponInfoList = dbCard.getRewardCouponInfoList().stream()
                        .filter(couponModel -> couponModel!= null && couponModel.getPutID() > 0)
                        .filter(couponModel ->!finalRequestRuleIDs.contains(couponModel.getRuleID()))
                        .collect(Collectors.toList());
                oldCouponInfo = ModelConverterUtil.toVos(oldCouponInfoList, CouponInformationModel.class);
            }
            if(!CollectionUtils.isEmpty(request.getRewardCouponInfoList()) && !CollectionUtils.isEmpty(dbCard.getRewardCouponInfoList())){
                for (CouponInformationModel couponModel : request.getRewardCouponInfoList()) {
                    var oldCoupon = dbCard.getRewardCouponInfoList().stream()
                            .filter(dbCoupon -> dbCoupon != null && dbCoupon.getPutID() > 0)
                            .filter(dbCoupon -> dbCoupon.getRuleID() == couponModel.getRuleID()).findFirst().orElse(null);
                    if(oldCoupon != null){
                        couponModel.setUpdatePutInCount(request.getLimitCount() * couponModel.getSendCount() - dbCard.getLimitCount() * oldCoupon.getSendCount() );
                    }
                }
            }
        }
        //投放券  新增券可以投放
        try {
            if(!CollectionUtils.isEmpty(request.getRewardCouponInfoList())){
                newCouponInfo = ModelConverterUtil.toVos(request.getRewardCouponInfoList(), CouponInformationModel.class);
                List<CouponInformationModel> hasPutIDList = newCouponInfo.stream().filter(cModel -> cModel!= null && cModel.getPutID() > 0).collect(Collectors.toList());
                if(!CollectionUtils.isEmpty(hasPutIDList)){
                    oldCouponInfo.addAll(hasPutIDList);
                }
            }
            List<CouponInformationModel> couponList = ChangeCouponInfo(oldCouponInfo, newCouponInfo, request.getMallID(), entity.getActivityNo(),  entity.getCardTitle(), inviteChannelID);
            if(!couponList.isEmpty()){
                for(CouponInfoModel coupon : entity.getRewardCouponInfoList()){
                    var rewardCoupon = couponList.stream().filter(cModel -> cModel.getRuleID() == coupon.getRuleID()).findFirst().orElse(null);
                    if(rewardCoupon != null){
                        coupon.setPutID(rewardCoupon.getPutID());
                    }
                }
            }
        }catch (Exception ex){
            throw new BizException(0, String.format("券投放失败：%s", ex.getMessage()));
        }

        //修改或新增
        DFXTDInviteActivity globalConfigSaveOrUpdate = activityRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }

        return true;
    }


    /**
     * 复制活动配置
     */
    public Long copyActivityByID(IdRequest request){

        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getId()).and("MallID")
                .is(request.getMallID());
        var activity = activityRepository.queryOne(criteria);
        if (activity == null) {
            throw new BizException(0, "此活动信息不存在！");
        }
        DFXTDInviteActivity entity = activity.CreateEntity(true);
        entity.setId(0);
        entity.setStatus(2);
        var itemNo = autoIncrementedStringRepository.getNextCode(""+ DateTimeUtil.getCurrentTimeStampOfSec(), request.getMallID(), DFXTDInviteActivity.class.getName(),
                "ActivityNo", "0");
        entity.setActivityNo(itemNo);
        if(entity.getRewardCouponInfoList() != null){
            entity.setRewardCouponInfoList(null);
        }
        defaualVal(entity);
        entity = activityRepository.saveEntity(entity);
        return entity.getId();
    }


    /**
     * 修改活动状态
     */
    public Boolean changeActivityStatus(UpdateActivityStatusRequest request){

        DFXTDInviteActivity entity = DFXTDInviteActivity.CreateEntity(DFXTDInviteActivity.class);
        if (request.getStatus() != null) {
            if (request.getStatus() == 1) {
                //上架
                entity.setStatus(1);
            } else if (request.getStatus() == 2) {
                //下架
                entity.setStatus(2);
            } else if (request.getStatus() == -1) {
                //删除
                entity.setIsDel(true);
            }
            entity.setId(request.getId());
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
            DFXTDInviteActivity queryById = activityRepository.queryOne(criteria);
            if (queryById == null) {
                throw new BizException(0, "此活动信息不存在！");
            }
            defaualVal(entity);
            if (activityRepository.updateById(entity)) {
                //todo 还原 已投放券
                if(!CollectionUtils.isEmpty(queryById.getRewardCouponInfoList()) && request.getStatus() == -1){
                    //释放已投放券渠道库存
                    List<CouponInformationModel> oldCouponInfo = new ArrayList<>();
                    List<CouponInformationModel> newCouponInfo = new ArrayList<>();
                    var oldCoupon = ModelConverterUtil.toVos(queryById.getRewardCouponInfoList(), CouponInformationModel.class);
                    oldCouponInfo.addAll(oldCoupon);
                    ChangeCouponInfo(oldCouponInfo, newCouponInfo, request.getMallID(), queryById.getActivityNo(),  queryById.getCardTitle(), inviteChannelID);
                }

                return true;
            }
            throw new BizException(0, "操作失败！");
        }
        throw new BizException(0, "此操作不存在！");

    }


    /**
     * 获取活动记录列表
     */
    public Pager<GetInviteRecordResponse> getInviteRecordList(GetInviteRecordListRequest request) {
        Pager<GetInviteRecordResponse> pageInfo = inviteRecordRepository.qryInviteRecordListPage(request);
        return pageInfo;
    }



    /**
     * 获取订单奖励日志
     */
    public List<RewardRecordDTO> getInviteRecordRewardList(IdRequest request) {
        var records = rewardRecordRepository.query(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("OrderID").is(request.getId()));
        if (records == null) {
            throw new BizException(0, "订单奖励不存在");
        }
        return ModelConverterUtil.toVos(records, RewardRecordDTO.class);
    }

}
