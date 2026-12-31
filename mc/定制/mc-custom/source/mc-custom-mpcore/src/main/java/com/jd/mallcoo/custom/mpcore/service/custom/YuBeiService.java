package com.jd.mallcoo.custom.mpcore.service.custom;

import com.alibaba.fastjson.JSONArray;
import com.google.common.base.Joiner;
import com.jd.mallcoo.custom.common.enums.CardVoucherType;
import com.jd.mallcoo.custom.common.enums.CommonEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.yubei.ExportPunchInRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.yubei.PunchInActivityDto;
import com.jd.mallcoo.custom.mp.contract.dto.yubei.PunchInConfigDto;
import com.jd.mallcoo.custom.mp.contract.dto.yubei.PunchInRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.yubei.*;
import com.jd.mallcoo.custom.mp.contract.response.huiju.CouponInformationModel;
import com.jd.mallcoo.custom.mp.contract.response.yubei.*;
import com.jd.mallcoo.custom.mpcore.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.*;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.BonusPostRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.wuyue.WYBestTradingRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.wuyue.WYDrawLotsConfigRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.wuyue.WYDrawLotsRecordRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.wuyue.WYDrawLotsRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.yubei.PunchInActivityRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.yubei.PunchInConfigRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.yubei.PunchInRecordRepository;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.*;
import com.jd.mallcoo.custom.pojo.mongo.custom.yubei.PunchInActivity;
import com.jd.mallcoo.custom.pojo.mongo.custom.yubei.PunchInConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.yubei.PunchInRecord;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.scheduling.annotation.Async;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.function.Function;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2022-05-31
 */
@Service
public class YuBeiService extends ServiceBase {

    //region 声明
    @Autowired
    private PunchInActivityRepository punchInActivityRepository;

    @Autowired
    private WYBestTradingRepository wyBestTradingRepository;

    @Autowired
    private ClientCoupon clientCoupon;

    @Autowired
    private PunchInRecordRepository punchInRecordRepository;

    @Autowired
    private WYDrawLotsRepository wyDrawLotsRepository;

    @Autowired
    private WYDrawLotsConfigRepository wyDrawLotsConfigRepository;

    @Autowired
    private WYDrawLotsRecordRepository wyDrawLotsRecordRepository;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;

    @Autowired
    private AsyncService asyncService;

    @Autowired
    private PunchInConfigRepository punchInConfigRepository;

    /**
     * 到店打卡投放渠道ID
     */
    private final  int putInChannelID=49;//发券渠道枚举 62;

    /**
     * 预约抽签投放渠道ID
     */
    private final int drawLotsChannelID=51; //发券渠道枚举 64；
    //endregion

    //region 打卡活动

    /**
     * 获取全局配置
     * @param request
     * @return
     */
    public BizResult getPunchInConfig(BaseMallIDRequest request){
        return new BizResult(ModelConverterUtil.toVo(punchInConfigRepository.getConfig(request.getMallID()), PunchInConfigDto.class) );
    }

    /**
     *编辑全局配置
     */
    public BizResult updatePunchInConfig(UpdatePunchInConfigRequest request){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var config=punchInConfigRepository.getConfig(request.getMallID());
        if(config==null){
            //新增
            config=ModelConverterUtil.toVo(request,PunchInConfig.class);
            config.setMallid(request.getMallID());
            config.setCreateTime(LocalDateTime.now());
            config.setCreator(currentUser.getName());
            config.setCreatorId(currentUser.getId());
            config.setUpdateTime(LocalDateTime.now());
            config.setUpdator(currentUser.getName());
            config.setUpdatorId(currentUser.getId());
            config=punchInConfigRepository.saveEntity(config);
            if(config.getId()<=0){
                return  new BizResult(0,"操作失败");
            }
        }else{
            config.setOpenStockReminder(request.isOpenStockReminder());
            config.setStockReminder(ModelConverterUtil.toVo(request.getStockReminder(),PunchInConfig.StockReminder.class));
            config.setPunchInSuccessTip(request.getPunchInSuccessTip());
            var isupdate=punchInConfigRepository.updateConfig(config);
            if(!isupdate){
                return  new BizResult(0,"操作失败");
            }

        }
        return new BizResult();
    }
    /**
     * 新增编辑活动
     * @return
     */
    public BizResult updatePunchInActivity(UpdatePunchInActivityRequest request){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var activity= ModelConverterUtil.toVo(request, PunchInActivity.class);
        activity.setMallid(request.getMallID());
        activity.setCreateTime(LocalDateTime.now());
        activity.setCreator(currentUser.getName());
        activity.setCreatorId(currentUser.getId());
        activity.setUpdateTime(LocalDateTime.now());
        activity.setUpdator(currentUser.getName());
        activity.setUpdatorId(currentUser.getId());
        activity.setRewardBonus(request.getRewardBonus());
        activity.setIsRewardBonus(request.isRewardBonus());
        activity.setIsRewardCoupon(request.isRewardCoupon());
        activity.setCouponRuleList(new ArrayList<>());
        activity.setOfflineAddress(request.getOfflineAddress());
        PunchInActivity oldActivity=null;
        if(request.getId()>0){
            oldActivity=punchInActivityRepository.getActivityById(request.getId(),request.getMallID());
            if(oldActivity==null){
                return  new BizResult(0,"该活动不存在");
            }
            if(oldActivity.getStatus()==-2){
                return  new BizResult(0,"该活动已下架，不支持编辑");
            }
            activity.setCouponRuleList(oldActivity.getCouponRuleList().stream().filter(x -> x.getPutID() > 0).collect(Collectors.toList()));
        }
        if(!request.isRewardCoupon()&&oldActivity!=null&&oldActivity.isRewardCoupon()){
            activity.setEstimatePunchInCount(oldActivity.getEstimatePunchInCount()+ request.getModifyEstimatePunchInCount());
            List<PunchInActivity.PutInCoupon> couponRuleList=CollectionUtils.isEmpty(activity.getCouponRuleList())?new ArrayList<>():activity.getCouponRuleList();
            List<PutInCouponEntity> AddPutInCoupon = new ArrayList<>();
            List<PutInCouponEntity> UpdatePutInCoupon = new ArrayList<>();
            List<PutInCouponEntity> DeletePutInCoupon = new ArrayList<>();
            //region 处理券投放
            for (UpdatePunchInActivityRequest.PutInCouponDto coupon: request.getCouponRuleList()) {
                PutInCouponEntity entity=new PutInCouponEntity();
                //投放券类型
                entity.setType(coupon.getType());
                couponRuleList=couponRuleList.stream().filter(x->x.getRuleID()!=coupon.getRuleID()).collect(Collectors.toList());
                if(CollectionUtils.isEmpty(couponRuleList) ){
                    couponRuleList=new ArrayList<>();
                }
                entity.setId(coupon.getPutID());
                entity.setPutInChannelID(putInChannelID);
                entity.setThirdPartyID(String.valueOf(activity.getId()));
                entity.setThirdPartyItemID(String.format("%s_%s",String.valueOf(activity.getId()),coupon.getRuleID()));
                entity.setThirdPartyName(activity.getName());
                DeletePutInCoupon.add(entity);
            }
            activity.setCouponRuleList(couponRuleList);
            activity.setEstimatePunchInCount(0);
            activity.setPunchInCount(0);
            //endregion
            if(AddPutInCoupon.size()>0||UpdatePutInCoupon.size()>0||DeletePutInCoupon.size()>0){
                var requestModel = new PutInCouponsParam();
                requestModel.setMallId(request.getMallID());
                requestModel.setUserId(getCurrUser().getId());
                requestModel.setUserName(getCurrUser().getName());
                requestModel.setAddPutInCoupon(AddPutInCoupon);
                requestModel.setUpdatePutInCoupon(UpdatePutInCoupon);
                requestModel.setDeletePutInCoupon(DeletePutInCoupon);
                var newPutInCoupon=activity.getCouponRuleList();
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
                    return  new BizResult(0,String.format("券投放失败：%s", putInRes.getMessage()));
                }
            }
        }else
        if(request.isRewardCoupon()&& !CollectionUtils.isEmpty(request.getCouponRuleList())){
            if(oldActivity!=null){
                activity.setEstimatePunchInCount((oldActivity.getEstimatePunchInCount()==null?0:oldActivity.getEstimatePunchInCount())+ request.getModifyEstimatePunchInCount());
            }else{
                activity.setEstimatePunchInCount(request.getEstimatePunchInCount());
            }
            List<PunchInActivity.PutInCoupon> couponRuleList=CollectionUtils.isEmpty(activity.getCouponRuleList())?new ArrayList<>():activity.getCouponRuleList();
            List<PutInCouponEntity> AddPutInCoupon = new ArrayList<>();
            List<PutInCouponEntity> UpdatePutInCoupon = new ArrayList<>();
            List<PutInCouponEntity> DeletePutInCoupon = new ArrayList<>();
            //region 处理券投放
            for (UpdatePunchInActivityRequest.PutInCouponDto coupon: request.getCouponRuleList()) {
                PutInCouponEntity entity = new PutInCouponEntity();
                coupon.setModifyRewardCount(coupon.getModifyRewardCount()==null?0:coupon.getModifyRewardCount());
                //投放券类型
                entity.setType(coupon.getType());
                if(coupon.getDel())
                {
                    if(coupon.getPutID()>0){
                        couponRuleList=couponRuleList.stream().filter(x->x.getRuleID()!=coupon.getRuleID()).collect(Collectors.toList());
                        if(CollectionUtils.isEmpty(couponRuleList) ){
                            couponRuleList=new ArrayList<>();
                        }
                        entity.setId(coupon.getPutID());
                        entity.setPutInChannelID(putInChannelID);
                        entity.setThirdPartyID(String.valueOf(activity.getId()));
                        entity.setThirdPartyItemID(String.format("%s_%s",String.valueOf(activity.getId()),coupon.getRuleID()));
                        entity.setThirdPartyName(activity.getName());
                        DeletePutInCoupon.add(entity);
                    }
                }else {
                    if(coupon.getPutID()<=0){
                        PunchInActivity.PutInCoupon activityCoupon=new PunchInActivity.PutInCoupon();
                        activityCoupon.setRuleID(coupon.getRuleID());
                        activityCoupon.setPutID(0);
                        activityCoupon.setPutInCount(coupon.getRewardCount()*(activity.getEstimatePunchInCount()- activity.getPunchInCount()));
                        activityCoupon.setRewardCount(coupon.getRewardCount());
                        activityCoupon.setName(coupon.getName());
                        couponRuleList.add(activityCoupon);
                        entity.setCardVoucherRuleID(coupon.getRuleID());
                        entity.setIsEPMaxGetInfinite(true);
                        entity.setIsEDMaxGetInfinite(true);
                        entity.setIsEPEDMaxGetInfinite(true);
                        entity.setPutInChannelID(putInChannelID);
                        entity.setStoreCount(coupon.getRewardCount()*(activity.getEstimatePunchInCount()- activity.getPunchInCount()));
                        entity.setThirdPartyID(String.valueOf(activity.getId()));
                        entity.setThirdPartyItemID(String.format("%s_%s",String.valueOf(activity.getId()),String.valueOf(coupon.getRuleID())));
                        entity.setThirdPartyName(activity.getName());
                        AddPutInCoupon.add(entity);
                    }
                    if(coupon.getPutID()>0){
                        PunchInActivity.PutInCoupon activityCoupon=new PunchInActivity.PutInCoupon();
                        activityCoupon=couponRuleList.stream().filter(x->x.getPutID()==coupon.getPutID()).findFirst().orElse(null);
                        if(activityCoupon==null){
                            continue;
                        }
                        var putInCount=activityCoupon.getPutInCount();
                        if(request.getModifyEstimatePunchInCount()>0){
                            putInCount=putInCount+activityCoupon.getRewardCount()*request.getModifyEstimatePunchInCount();
                        }
                        if(coupon.getModifyRewardCount()>0){
                            putInCount=putInCount+coupon.getModifyRewardCount()*(activity.getEstimatePunchInCount()- activity.getPunchInCount());
                        }
                        activityCoupon.setName(coupon.getName());
                        activityCoupon.setRewardCount(activityCoupon.getRewardCount()+coupon.getModifyRewardCount());
                        if(activityCoupon.getPutInCount()!=putInCount){
                            entity.setId(coupon.getPutID());
                            entity.setCardVoucherRuleID(coupon.getRuleID());
                            entity.setIsEPMaxGetInfinite(true);
                            entity.setIsEDMaxGetInfinite(true);
                            entity.setIsEPEDMaxGetInfinite(true);
                            entity.setPutInChannelID(putInChannelID);
                            entity.setStoreCount(putInCount-activityCoupon.getPutInCount());
                            entity.setThirdPartyID(String.valueOf(activity.getId()));
                            entity.setThirdPartyItemID(String.format("%s_%s",String.valueOf(activity.getId()),coupon.getRuleID()));
                            entity.setThirdPartyName(activity.getName());
                            UpdatePutInCoupon.add(entity);
                            activityCoupon.setPutInCount(putInCount);
                        }
                    }
                }
            }
            activity.setCouponRuleList(couponRuleList);
            //endregion
            if(AddPutInCoupon.size()>0||UpdatePutInCoupon.size()>0||DeletePutInCoupon.size()>0){
                var requestModel = new PutInCouponsParam();
                requestModel.setMallId(request.getMallID());
                requestModel.setUserId(getCurrUser().getId());
                requestModel.setUserName(getCurrUser().getName());
                requestModel.setAddPutInCoupon(AddPutInCoupon);
                requestModel.setUpdatePutInCoupon(UpdatePutInCoupon);
                requestModel.setDeletePutInCoupon(DeletePutInCoupon);
                var newPutInCoupon=activity.getCouponRuleList();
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
                    return  new BizResult(0,String.format("券投放失败：%s", putInRes.getMessage()));
                }
            }
        }
        if(activity.getStartTime().isAfter(LocalDateTime.now())){
            activity.setStatus(0);
        }else if(activity.getEndTime().isBefore(LocalDateTime.now())){
            activity.setStatus(-1);
        }else{
            activity.setStatus(1);
        }
        if(request.getId()<=0){
            activity=punchInActivityRepository.saveEntity(activity);
            if(activity.getId()>0){
                return  new BizResult();
            }else{
                return  new BizResult(0,"新增失败");
            }
        }else{
            var isUpdate=punchInActivityRepository.updateActivity(activity);
            if(isUpdate){
                return  new BizResult();
            }else{
                return  new BizResult(0,"编辑失败");
            }
        }
    }

    /**
     * 变更打卡数量
     * @return
     */
    public BizResult updateCount(UpdateCountRequest request){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var activity=punchInActivityRepository.getActivityById(request.getId(),request.getMallID());
        if(activity==null){
            return  new BizResult<>(0,"活动不存在");
        }
        if(activity.isRewardCoupon()&&!CollectionUtils.isEmpty(activity.getCouponRuleList())){
            List<PutInCouponEntity> UpdatePutInCoupon = new ArrayList<>();
            for (PunchInActivity.PutInCoupon coupon:
            activity.getCouponRuleList()) {
                //region 变更数据库信息
                 coupon.setPutInCount(coupon.getPutInCount()+request.getUpdateCount()* coupon.getRewardCount());
                //endregion
                PutInCouponEntity updateEntity = new PutInCouponEntity();
                updateEntity.setId(coupon.getPutID());
                updateEntity.setCardVoucherRuleID(coupon.getRuleID());
                updateEntity.setIsEPMaxGetInfinite(true);
                updateEntity.setIsEDMaxGetInfinite(true);
                updateEntity.setIsEPEDMaxGetInfinite(true);
                updateEntity.setPutInChannelID(putInChannelID);
                updateEntity.setStoreCount(request.getUpdateCount()* coupon.getRewardCount());
                updateEntity.setThirdPartyID(String.valueOf(activity.getId()));
                updateEntity.setThirdPartyItemID(String.format("%s_%s",String.valueOf(activity.getId()),coupon.getRuleID()));
                updateEntity.setThirdPartyName(activity.getName());
                //updateEntity.setType(coupon.getType());
                UpdatePutInCoupon.add(updateEntity);
            }
            var requestModel = new PutInCouponsParam();
            requestModel.setMallId(request.getMallID());
            requestModel.setUserId(getCurrUser().getId());
            requestModel.setUserName(getCurrUser().getName());
            requestModel.setUpdatePutInCoupon(UpdatePutInCoupon);
            var updatePutInRes = clientCoupon.putInCouponBatch(requestModel);
            if (updatePutInRes.getCode() == 1)
            {
                if (StringUtils.isNotEmpty(updatePutInRes.getData().getFailKey()))
                {
                    return  new BizResult(0, String.format("修改券投放失败：%s", updatePutInRes.getMessage()));
                }
            }
            else
            {
                return  new BizResult(0,String.format("修改券投放失败：%s", updatePutInRes.getMessage()));
            }
        }
        //region 更新券库存
        if(punchInActivityRepository.updateCount(activity.getId(), request.getUpdateCount(), activity.getCouponRuleList())){
            return  new BizResult(0,"更新成功");
        }else{
            return  new BizResult(0,"更新失败");
        }
        //endregion
    }
    /**
     * 获取活动详情
     * @return
     */
    public BizResult<PunchInActivityDto> getPunchInActivity(IdRequest request){
        var activity=punchInActivityRepository.getActivityById(request.getId(),request.getMallID());
        if(activity==null){
             return  new BizResult<>(0,"活动不存在");
        }
        var result=ModelConverterUtil.toVo(activity,PunchInActivityDto.class);
        result.setIsRewardBonus(activity.isRewardBonus());
        result.setIsRewardCoupon(activity.isRewardCoupon());
        //region 查询券信息
        try{
            if(result.isRewardCoupon()&&!CollectionUtils.isEmpty(result.getCouponRuleList())){
                for (var coupon: result.getCouponRuleList()) {
                    coupon.setRemainCount(coupon.getRewardCount()*(activity.getEstimatePunchInCount()-activity.getPunchInCount()));
                }
                List<GetCouponRuleListParam.GetCouponRuleList_In> list_new = result.getCouponRuleList().stream().map(new Function<PunchInActivityDto.PutInCouponDto, GetCouponRuleListParam.GetCouponRuleList_In>() {
                    @Override
                    public GetCouponRuleListParam.GetCouponRuleList_In apply(PunchInActivityDto.PutInCouponDto userEntity) {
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
                        var inviteCoupon = result.getCouponRuleList().stream().filter(item -> item.getRuleID() == ruleCoupon.ID).findFirst().orElse(null);
                        if (inviteCoupon != null)
                        {
                            inviteCoupon.setStoreCount(ruleCoupon.StoreCount);
                            inviteCoupon.setStoreOverCount(ruleCoupon.StoreOverGount);
                            inviteCoupon.setName(ruleCoupon.Name);
                            inviteCoupon.setType(ruleCoupon.Type);
                            inviteCoupon.setTypeName(CommonEnum.getEnum(ruleCoupon.Type, CardVoucherType.class).getDesc());
                        }
                    }
                }

            }
        }catch (Exception ex){

        }
        //endregion
        return  new BizResult<>(result);
    }
    /**
     * 获取活动列表
     * @return
     */
    public  BizResult<Pager<PunchInActivityDto>> getPunchInActivityList(PunchInActivityListRequest request)
    {
       return  new BizResult<>(punchInActivityRepository.getActivityPageList(request));
    }

    /**
     * 更新状态
     * @param request
     * @return
     */
    public BizResult updatePunchInActivityStatus(UpdateStatusRequest request){
        if(request.getStatus()!=-2){
            return  new BizResult<>(0,"参数异常");
        }
        var activity=punchInActivityRepository.getActivityById(request.getId(),request.getMallID());
        if(activity==null){
            return  new BizResult<>(0,"活动不存在");
        }
        if(punchInActivityRepository.updateStatus(activity.getId(),request.getStatus())){
            return  new BizResult<>();
        }else{
            return  new BizResult<>(0,"更新失败");
        }
    }

    /**
     * 分页获取打卡记录
     * @param request
     * @return
     */
    public BizResult<Pager<PunchInRecordDto>> getPunchInRecordList(PunchInRecordListRequest request)
    {
        return  new BizResult<>(punchInRecordRepository.getRecordPageList(request));
    }

    /**
     * 获取导出数据
     * @param request
     * @return
     */
    public List<ExportPunchInRecordDto> getPunchInRecordExportList(PunchInRecordListRequest request){
         return  punchInRecordRepository.getRecordPageExportList(request);
    }

    /***
     * 获取打卡详情
     * @return
     */
    public BizResult<PunchInRecordDto> getPunchInRecord(IdRequest request){
        var record=punchInRecordRepository.getRecordById(request.getId(),request.getMallID());
        var result=ModelConverterUtil.toVo(record,PunchInRecordDto.class);
        return  new BizResult<>(result);
    }
    /**
     * 审核
     * @return
     */
    public BizResult auditPunchIn(UpdateStatusRequest request){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var auditInfo=new OperateLog(currentUser.getId(),currentUser.getName(),LocalDateTime.now(), StringUtils.isBlank(request.getRemarks())?"":"审核备注：".concat(request.getRemarks()));
        var record=punchInRecordRepository.getRecordById(request.getId(),request.getMallID());
        if(record==null||record.getStatus()!=0){
           return new BizResult(0,"记录不存在或已审核");
        }
        var activity=punchInActivityRepository.getActivityById(record.getActivityId(),record.getMallid());
        if(activity.isRewardCoupon()&&activity.getEstimatePunchInCount()<=activity.getPunchInCount()){
            return new BizResult(0,"券库存不够");
        }
        record=punchInRecordRepository.addLogs(record.getId(),new OperateLog(auditInfo.getOperatorID(),auditInfo.getOperatorName(),LocalDateTime.now(),"审核处理中"));
        asyncService.asyncDo(() -> {
            autoAuditRecord(request.getId(),request.getMallID(),request.getStatus(),auditInfo);
        });
        return  new BizResult(1,"审核申请接收成功，处理中");
    }

    /**
     * 批量审核
     * @param request
     * @return
     */
    public BizResult batchAuditPunchIn(UpdateStatusRequest request){
        if(CollectionUtils.isEmpty(request.getIds())){
            return  new BizResult(0,"参数异常");
        }
        var records=punchInRecordRepository.getRecordByIds(request.getIds(),request.getMallID());
        if(records==null||records.size()!=request.getIds().size()){
            return  new BizResult(0,"参数异常");
        }
        var activityIds=records.stream().map(x->x.getActivityId()).distinct().collect(Collectors.toList());
        var activities=punchInActivityRepository.getActivityByIds(activityIds,request.getMallID());
        if(activities==null||activities.size()!=activityIds.size()){
            return  new BizResult(0,"参数异常");
        }
        List<String> activityList=new ArrayList<>();
        for (var activity:activities) {
            if(activity.isRewardCoupon()&&activity.getEstimatePunchInCount()>=activity.getPunchInCount()){
                activityList.add(activity.getName().concat("【").concat(String.valueOf(activity.getId()).concat("】")));
            }
        }
        if(activityList.size()>0){
            return new BizResult(1, Joiner.on(",").join(activityList).concat("券库存不够"));
        }
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var auditInfo=new OperateLog(currentUser.getId(),currentUser.getName(),LocalDateTime.now(),request.getRemarks());
        var ids=records.stream().map(x->x.getId()).collect(Collectors.toList());
        punchInRecordRepository.addLogsByIds(ids,new OperateLog(auditInfo.getOperatorID(),auditInfo.getOperatorName(),LocalDateTime.now(),"审核处理中"));
        for (var record:
        records) {
            asyncService.asyncDo(() -> {
                autoAuditRecord(record.getId(),record.getMallid(),request.getStatus(),auditInfo);
            });
        }
        return new BizResult();
    }

    /**
     * 审核
     * @param id
     * @param mallId
     * @param status
     * @param auditInfo
     */
    @Async
    public void autoAuditRecord(long id,long mallId,int status,OperateLog auditInfo)
    {
        var record=punchInRecordRepository.getRecordById(id,mallId);
        if(record==null||record.getStatus()!=0){
            return;
        }
        var activity=punchInActivityRepository.getActivityById(record.getActivityId(),record.getMallid());
        if(activity.isRewardCoupon()&&activity.getEstimatePunchInCount()<=activity.getPunchInCount()){
            punchInRecordRepository.addLogs(record.getId(),new OperateLog(auditInfo.getOperatorID(),auditInfo.getOperatorName(),LocalDateTime.now(),"审核失败：券库存不够"));
            return;
        }
        record=punchInRecordRepository.autoChangeStatus(
                record.getId(),status,auditInfo,auditInfo);
        if(record==null||record.getStatus()==-1) {
            punchInRecordRepository.addLogs(record.getId(),new OperateLog(auditInfo.getOperatorID(),auditInfo.getOperatorName(),LocalDateTime.now(),"审核结束"));
            return;
        }
        activity= punchInActivityRepository.changeCount(activity.getId(),activity.isRewardCoupon()?-1:null,activity.isRewardCoupon()?1:null,1,null);
        //region  发送积分
        if(activity.isRewardBonus()){
            //region 扣减积分
            BonusPostRequest bonusPost = new BonusPostRequest();
            bonusPost.setBonus(activity.getRewardBonus());
            bonusPost.setBonusAction(2000);
            bonusPost.setBonusTime(LocalDateTime.now());
            bonusPost.setMallID(record.getMallid());
            bonusPost.setReason("定制到店打卡-".concat(activity.getName()));
            bonusPost.setUserID(record.getUserId());
            bonusPost.setRefID("DZ_punchIn_"+record.getMallid() + "_" + record.getUserId() + "_" + record.getId() );
            try {
                var bonusResult = clientUser.ModifyVipBonus(bonusPost);
                if (bonusResult.getCode() != 1) {
                    record=punchInRecordRepository.autoChangeRewardBonusStatus(record.getId(),-1,new OperateLog(auditInfo.getOperatorID(),auditInfo.getOperatorName(),LocalDateTime.now(),"送积分失败：".concat(bonusResult.getMessage())));
                }else{
                    record= punchInRecordRepository.autoChangeRewardBonusStatus(record.getId(),1,new OperateLog(auditInfo.getOperatorID(),auditInfo.getOperatorName(),LocalDateTime.now(),"送积分成功"));
                }
            } catch (Exception ex) {
                record=punchInRecordRepository.autoChangeRewardBonusStatus(record.getId(),-2,new OperateLog(auditInfo.getOperatorID(),auditInfo.getOperatorName(),LocalDateTime.now(),"送积分失败：".concat(ex.getMessage())));
            }
            //endregion
        }else{
            record=punchInRecordRepository.autoChangeRewardBonusStatus(record.getId(),0,new OperateLog(auditInfo.getOperatorID(),auditInfo.getOperatorName(),LocalDateTime.now(),"该活动没有配置奖励积分"));
        }
        //endregion

        //region 发券
        if(activity.isRewardCoupon()&&activity.getCouponRuleList()!=null&&activity.getCouponRuleList().size()>0) {
            var userCouponList = new ArrayList<SendCouponUserInfo>();
            var coupons = new ArrayList<PunchInRecord.CouponInfo>();
            for (var coupon : activity.getCouponRuleList()) {
                SendCouponUserInfo userCoupon = new SendCouponUserInfo();
                userCoupon.CardNo = record.getCardNo();
                userCoupon.Mobile = record.getMobile();
                userCoupon.PICMID = coupon.getPutID();
                userCoupon.UserID = record.getUserId();
                userCoupon.UserName = record.getUserName();
                userCoupon.TraceID = record.getId() + "_" +
                        coupon.getRuleID();
                userCoupon.BussinessID = record.getId() + "_" + coupon.getRuleID();
                userCouponList.add(userCoupon);
                PunchInRecord.CouponInfo couponInfo = new PunchInRecord.CouponInfo();
                couponInfo.setPutID(coupon.getPutID());
                couponInfo.setRuleID(coupon.getRuleID());
                coupons.add(couponInfo);
            }
            SendCouponRequest sendCouponRequest = new SendCouponRequest();
            sendCouponRequest.MallID = record.getMallid();
            sendCouponRequest.ReceiveState = 1;
            sendCouponRequest.ChangeChannel = 62;
            sendCouponRequest.IsAllSuccess = true;
            sendCouponRequest.ChangePlatform = 11;
            sendCouponRequest.UserList = userCouponList;
            try {
                var sendCoupon = clientCoupon.SendCoupon(sendCouponRequest);
                var sendCouponThirdMsg = JSONArray.toJSON(sendCoupon).toString();
                if (sendCoupon.getCode() != 1) {
                    //发券失败
                    record=punchInRecordRepository.autoChangeRewardCouponStatus(
                            record.getId(),
                            -1,
                            new OperateLog(auditInfo.getOperatorID(),auditInfo.getOperatorName(), LocalDateTime.now(), "发券失败：".concat(sendCoupon.getMessage()).concat(";返回值:").concat(sendCouponThirdMsg)), coupons
                    );
                } else if (sendCoupon.getData() == null || sendCoupon.getData().size() <= 0) {
                    record=punchInRecordRepository.autoChangeRewardCouponStatus(
                            record.getId(),
                            -1,
                            new OperateLog(auditInfo.getOperatorID(),auditInfo.getOperatorName(), LocalDateTime.now(), "发券失败：".concat(sendCoupon.getMessage()).concat(";返回值:").concat(sendCouponThirdMsg)), coupons
                    );
                } else {
                    for (var sendCouponItem : sendCoupon.getData()) {
                        var couponItem= coupons.stream().filter(x->x.getRuleID()==sendCouponItem.CVRID).findFirst().orElse(null);
                        if(couponItem!=null){
                            couponItem.setvCode(sendCouponItem.VCode);
                        }
                    }
                    record=punchInRecordRepository.autoChangeRewardCouponStatus(
                            record.getId(),
                            1,
                            new OperateLog(auditInfo.getOperatorID(),auditInfo.getOperatorName(), LocalDateTime.now(), "发券成功："), coupons
                    );
                }
            } catch (Exception ex) {
                record=punchInRecordRepository.autoChangeRewardCouponStatus(
                        record.getId(),
                        -2,
                        new OperateLog(auditInfo.getOperatorID(),auditInfo.getOperatorName(), LocalDateTime.now(), "发券失败：".concat(ex.getMessage()).concat(";请求值:").concat(JSONArray.toJSON(sendCouponRequest).toString())), coupons
                );
            }
        }else{
            record=punchInRecordRepository.autoChangeRewardCouponStatus(record.getId(),0,new OperateLog(auditInfo.getOperatorID(),auditInfo.getOperatorName(),LocalDateTime.now(),"该活动没有配置奖励券"),new ArrayList<>());
        }
        record=punchInRecordRepository.addLogs(record.getId(),new OperateLog(auditInfo.getOperatorID(),auditInfo.getOperatorName(),LocalDateTime.now(),"审核结束"));
        //endregion
    }
    /**
     * 获取保级记录日志
     *
     * @param request
     * @return
     */
    public BizResult<List<OperateLogDto>> getPunchInRecordLogs(IdRequest request) {
        var record=punchInRecordRepository.getRecordById(request.getId(),request.getMallID());
        if (record == null) {
            return new BizResult<>(0, "未查询到打卡记录");
        }
        return new BizResult<>(ModelConverterUtil.toVos(record.getLogs(), OperateLogDto.class));
    }
    //endregion 打卡活动

    //region 潮物交易
    /**
     * 新增潮物
     * @return
     */
    public BizResult updateBestTrading(SaveBestTradingRequest request){

        //实体构建
        WYBestTrading entity = WYBestTrading.CreateEntity(WYBestTrading.class);
        BeanUtils.copyProperties(request, entity);
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        WYBestTrading wyBestTrading = wyBestTradingRepository.saveEntity(entity);
        if(wyBestTrading == null){
            //判断是否是修改
            if(request.getId()>0) {
                return  new BizResult(0,"编辑失败");
            }
            return  new BizResult(0,"新增失败");
        }
        return  new BizResult();

    }

    /**
     * 获取潮物详情
     * @return
     */
    public BizResult<WYBestTradingResponse> getBestTradingDetail(IdRequest request){
        var activity=wyBestTradingRepository.getBestTradingByID(request.getId());
        if(activity==null){
            return  new BizResult<>(0,"潮物不存在");
        }
        return  new BizResult<>(ModelConverterUtil.toVo(activity,WYBestTradingResponse.class));
    }

    /**
     * 获取潮物列表
     * @return
     */
    public  BizResult<Pager<WYBestTradingResponse>> getBestTradingList(WYBestTradingListRequest request)
    {
        return  new BizResult<>(wyBestTradingRepository.qryBestTradingPage(request));
    }

    /* 删除潮物 */
    public BizResult<Boolean> delBestTrading(IdRequest request){
        WYBestTrading entity = WYBestTrading.CreateEntity(WYBestTrading.class);
        entity.setId(request.getId());
        return new BizResult<>(wyBestTradingRepository.delById(entity));
    }

    /* 更新潮物权重值 */
    public BizResult<Boolean> updateBestTradingRank(UpdateBestTradingRankRequest request){
        WYBestTrading entity = WYBestTrading.CreateEntity(WYBestTrading.class);
        entity.setId(request.getId());
        entity.setRank(request.getRank());
        defaualVal(entity);
        return new BizResult<>(wyBestTradingRepository.updateById(entity));
    }

    //endregion 潮物交易

    //region 抽签

    /**
     * 抽签配置
     * @return
     */
    public BizResult<WYDrawLotsConfigResponse> getDrawLotsConfig(BaseMallIDRequest request){
        var activity= wyDrawLotsConfigRepository.getWYDrawLotsConfigByMallID(request.getMallID());
        if(activity==null){
            return  new BizResult<>(0,"抽签配置不存在");
        }
        return  new BizResult<>(ModelConverterUtil.toVo(activity,WYDrawLotsConfigResponse.class));
    }

    /**
     * 保存抽签配置
     * @return
     */
    public BizResult saveDrawLotsConfig(WYDrawLotsConfigRequest request){
        //实体构建
        WYDrawLotsConfig entity = WYDrawLotsConfig.CreateEntity(WYDrawLotsConfig.class);
        BeanUtils.copyProperties(request, entity);
        entity.setMallid(request.getMallID());
        defaualVal(entity);
        //判断是否是修改
        WYDrawLotsConfig globalConfig = wyDrawLotsConfigRepository.getWYDrawLotsConfigByMallID(request.getMallID());
        if (globalConfig != null) {
            entity.setId(globalConfig.getId());
        }
        //修改或新增
        WYDrawLotsConfig globalConfigSaveOrUpdate = wyDrawLotsConfigRepository.saveEntity(entity);
        //修改操作
        if (globalConfig != null && globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return new BizResult<>();
    }

    /**
     * 获取抽签商品列表
     * @return
     */
    public  BizResult<Pager<WYDrawLotsResponse>> getDrawLotsList(WYDrawLotsRequest request)
    {
        return  new BizResult<>(wyDrawLotsRepository.qryWYDrawLotsPage(request));
    }

    /**
     * 获取商品详情
     * @return
     */
    public BizResult<WYDrawLotsDetailResponse> getDrawLotsDetail(IdRequest request){
        var activity= wyDrawLotsRepository.getWYDrawLotsByID(request.getId());
        if(activity==null){
            return  new BizResult<>(0,"抽签活动商品不存在");
        }
        //region 查询券最新信息
        try{
            GetCouponRuleListParam.GetCouponRuleList_In couponModel = new GetCouponRuleListParam.GetCouponRuleList_In();
            couponModel.CVRID = activity.getCouponInfo().getRuleID();
            List<GetCouponRuleListParam.GetCouponRuleList_In> list_new = new ArrayList<>();
            list_new.add(couponModel);
            var ruleInList = new GetCouponRuleListParam();
            ruleInList.GetCouponRuleInList = list_new;
            var rulesRes = clientCoupon.GetCouponRuleList(ruleInList);
            if (rulesRes.getCode() == 1)
            {
                for (var ruleCoupon: rulesRes.getData().GetCouponRuleOutList) {
                    if(ruleCoupon.ID == activity.getCouponInfo().getRuleID()){
                        activity.getCouponInfo().setStoreCount(ruleCoupon.StoreCount);
                        activity.getCouponInfo().setStoreOverCount(ruleCoupon.StoreOverGount);
                    }
                }
            }
        }catch (Exception ex){

        }
        //endregion
        return  new BizResult<>(ModelConverterUtil.toVo(activity,WYDrawLotsDetailResponse.class));
    }


    /**
     * 保存抽签活动信息
     * @return
     */
    public BizResult saveDrawLotsInfo(SaveDrawLotsInfoRequest request){
        //实体构建
        WYDrawLots entity = WYDrawLots.CreateEntity(WYDrawLots.class);
        BeanUtils.copyProperties(request, entity);
        entity.setMallid(request.getMallID());
        if(request.getCouponInfo() != null){
            var couponInfo = ModelConverterUtil.toVo(request.getCouponInfo(), CouponInfoModel.class);
            entity.setCouponInfo(couponInfo);
        }
        if(request.getGoodsSpecModelList() != null && !request.getGoodsSpecModelList().isEmpty()){
            var specList = ModelConverterUtil.toVos(request.getGoodsSpecModelList(), GoodsSpecModel.class);
            entity.setGoodsSpecModelList(specList);
        }
        if(request.getMemberCardConfigList() != null && !request.getMemberCardConfigList().isEmpty()){
            var cardList = ModelConverterUtil.toVos(request.getMemberCardConfigList(), Integer.class);
            entity.setMemberCardConfigList(cardList);
        }

        //验证 开奖时间 > 预约截止时间
        if (entity.getDrawTime().isBefore(entity.getEndTime())) {
            return new BizResult<>(0,"开奖时间需大于预约截止时间");
        }

        defaualVal(entity);

        List<CouponInformationModel> oldCouponInfo = new ArrayList<>();
        List<CouponInformationModel> newCouponInfo = new ArrayList<>();

        if(request.getId() <= 0){
            var rno = autoIncrementedRepository.getNextCode("", 0,"WYDrawLots", "ItemNo", 10000000L, "00000000");
            entity.setItemNo(rno);
        }else{
            //查询抽签 原有商品券
            Criteria criteria = Criteria.where(DBConsts.ID).is(request.getId()).and("MallID")
                    .is(request.getMallID());
            var content = wyDrawLotsRepository.queryOne(criteria);
            if(content == null){
                return new BizResult<>(0,"未找到抽签商品信息信息");
            }
            if(content.getDrawStatus() != 0){
                return new BizResult<>(0,"已开奖抽签商品不可编辑修改");
            }
            if(content.getCouponInfo() != null){
                var oldCoupon = ModelConverterUtil.toVo(content.getCouponInfo(), CouponInformationModel.class);
                oldCouponInfo.add(oldCoupon);
            }
        }


        //region 发券
        try {
            if(request.getCouponInfo() != null){
                //投放券  新增券可以投放
                entity.getCouponInfo().setStoreOverCount(request.getCouponInfo().getStoreOverCount() - request.getStoreCount());
                entity.getCouponInfo().setPutInCount(request.getStoreCount());
                entity.getCouponInfo().setRemainCount(request.getStoreCount());

                var couponInfo = ModelConverterUtil.toVo(request.getCouponInfo(), CouponInformationModel.class);
                couponInfo.setPutInCount(request.getStoreCount());
                couponInfo.setRemainCount(request.getStoreCount());

                if(couponInfo != null && couponInfo.getPutID() > 0){
                    entity.getCouponInfo().setStoreOverCount(request.getCouponInfo().getStoreOverCount() - request.getUpdatePutInCount());
                    couponInfo.setUpdatePutInCount(request.getUpdatePutInCount());
                    newCouponInfo.add(couponInfo);
                }else{
                    newCouponInfo.add(couponInfo);
                }
                List<CouponInformationModel> couponList = ChangeCouponInfo(oldCouponInfo, newCouponInfo, request.getMallID(), entity.getItemNo(),  entity.getTitle(), drawLotsChannelID);
                if(!couponList.isEmpty()){
                    for (CouponInformationModel coupon : couponList) {
                        if(coupon.getRuleID() == entity.getCouponInfo().getRuleID()){
                            entity.getCouponInfo().setPutID(coupon.getPutID());
                        }
                    }
                }
            }

        }catch (Exception ex){
//            throw new BizException(0, String.format("券投放失败：%s", ex.getMessage()));
            return  new BizResult<>(0,String.format("券投放失败：%s", ex.getMessage()));
        }
        //endregion
        //修改或新增
        WYDrawLots globalConfigSaveOrUpdate = wyDrawLotsRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
//            throw new BizException(0, "操作失败，请稍后重试！");
            return  new BizResult<>(0,"操作失败，请稍后重试！");

        }
        return new BizResult<>();
    }



    /**
     * 更新状态
     * @param request
     * @return
     */
    public BizResult updateDrawLotsStatus(UpdateDrawLotsStatusRequest request){

        if(CollectionUtils.isEmpty(request.getIdList())){
            return new BizResult<>(0,"参数异常");
        }
        var listRes= wyDrawLotsRepository.query(Criteria.where(DBConsts.ID).in(request.getIdList()).and(DBConsts.MAll_ID).is(request.getMallID()));
        if(listRes == null || listRes.size() != request.getIdList().size()){
            return new BizResult<>(0,"参数异常，导致未查询到所有订单");
        }else{
            var update = wyDrawLotsRepository.BatchUpdateStatus(listRes.stream().map(WYDrawLots::getId).collect(Collectors.toList()), request.getMallID(), request.getStatus());
            if(update){
                return  new BizResult();
            }else{
                return  new BizResult(0,"操作失败");
            }
        }

    }

    /* 删除抽奖 */
    public BizResult<Boolean> delDrawLots(IdRequest request){
        WYDrawLots entity = WYDrawLots.CreateEntity(WYDrawLots.class);
        entity.setId(request.getId());
        //region 释放库存
        var content = wyDrawLotsRepository.queryById(entity);
        if(content == null){
            return new BizResult<>(0,"未找到抽签商品信息信息");
        }
        if(content.getCouponInfo() != null){
            //释放已投放券渠道库存
            List<CouponInformationModel> oldCouponInfo = new ArrayList<>();
            List<CouponInformationModel> newCouponInfo = new ArrayList<>();
            var oldCoupon = ModelConverterUtil.toVo(content.getCouponInfo(), CouponInformationModel.class);
            oldCouponInfo.add(oldCoupon);
            List<CouponInformationModel> couponList = ChangeCouponInfo(oldCouponInfo, newCouponInfo, content.getMallid(), content.getItemNo(),  content.getTitle(), drawLotsChannelID);
        }
        //endregion
        return new BizResult<>(wyDrawLotsRepository.delById(entity));
    }

    /* 更新抽奖权重值 */
    public BizResult<Boolean> updateDrawLotsRank(UpdateBestTradingRankRequest request){
        WYDrawLots entity = WYDrawLots.CreateEntity(WYDrawLots.class);
        entity.setId(request.getId());
        entity.setRank(request.getRank());
        defaualVal(entity);
        return new BizResult<>(wyDrawLotsRepository.updateById(entity));
    }

    /**
     * 获取抽签记录列表
     * @return
     */
    public Pager<WYDrawLotsRecordResponse> getDrawLotsRecord(WYDrawLotsRecordRequest request)
    {
        Pager<WYDrawLotsRecordResponse> pagerInfo = wyDrawLotsRecordRepository.qryWYDrawLotsRecordPage(request);
        for (WYDrawLotsRecordResponse recordResponse : pagerInfo.getData()) {
            if(recordResponse.getHasWhiteList()){
                recordResponse.setHasWhiteListStr("是");
            }else{
                recordResponse.setHasWhiteListStr("否");
            }
        }
        return pagerInfo;
    }



    /**
     * 获取抽签商品列表
     * @return
     */
    public  BizResult<WYDrawLotsUserResponse> getDrawLotsListByUser(WYDrawLotsUserRequest request)
    {
        var result = new WYDrawLotsUserResponse();
        //region 查询用户基础信息
        if(StringUtils.isNotEmpty(request.getMobile()) || StringUtils.isNotEmpty(request.getCardNo())){ //在预约范围，校验卡级和积分
            var memberInfo = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), 0, request.getCardNo(), request.getMobile()));
            if(memberInfo.getCode() == 1 && memberInfo.getData() != null){
                result.setBonus(memberInfo.getData().getBonus());
                result.setCardNo(memberInfo.getData().getCardNo());
                result.setCardTitle(memberInfo.getData().getCardTitle());
                result.setMobile(memberInfo.getData().getMobile());
                result.setUserId(memberInfo.getData().getUID());

                //region 查询用户参与抽奖记录
                Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
                criteria.and("UserID").is(result.getUserId());
                criteria.and("HasWhiteList").ne(true);
                criteria.and("HasWon").ne(true);
                LocalDateTime nowDate = LocalDateTime.now();
                Criteria endTime = Criteria.where("DrawTime").gt(nowDate); //开奖时间 大于 当前时间、未开奖
                criteria.andOperator(endTime);

                var listRes= wyDrawLotsRecordRepository.query(criteria);
                if(listRes.isEmpty()){
                    return new BizResult<>(0, "当前用户没有待开奖的参与记录");
                }
                //endregion

                List<Long> idList = listRes.stream().map(WYDrawLotsRecord::getId).collect(Collectors.toList());
                request.setIdList(idList);

                //region 根据抽奖记录 商品ID，查询商品详情
                Pager<WYDrawLotsResponse> pageInfo = wyDrawLotsRepository.qryWYDrawLotsPageByUser(request);
                result.setDrawLotsList(pageInfo.getData());
                //endregion

            }
        }else{
            return new BizResult<>(0, "未查询到用户信息");
        }
        //endregion

        return  new BizResult<>(result);
    }

    /**
     * 添加白名单
     * @param request
     * @return
     */
    public BizResult addDrawLotsWhiteList(WYDrawLotsWhiteListRequest request){

        //region 参数校验
        if(request.getMallID() == null || request.getItemID() == null || request.getUserID() == null){
            return new BizResult<>(2, "参数错误");
        }
        //endregion
        //region 商品校验
        var itemInfo = wyDrawLotsRepository.queryById(request.getItemID());
        if(itemInfo == null){
            return new BizResult<>(0, "未查询到预约商品信息");
        }
        if(itemInfo.getHasWhiteList() != true){
            return new BizResult<>(0, "当前商品不支持设置白名单");
        }
        if(itemInfo.getDrawStatus() != 0){
            return new BizResult<>(0, "当前商品已开奖");
        }
        if(itemInfo.getDrawTime().isBefore(LocalDateTime.now().plusMinutes(30))){
            return new BizResult<>(0, "商品开奖前30分钟禁止添加白名单");
        }
        //endregion

        //region 用户校验
        Criteria recordCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        recordCriteria.and("UserID").is(request.getUserID());
        if(request.getHasWhiteList() == true){
            recordCriteria.and("HasWhiteList").ne(true);
        }else{
            recordCriteria.and("HasWhiteList").is(true);
        }
        recordCriteria.and("HasWon").ne(true);
        recordCriteria.and("ItemID").is(request.getItemID());
        if(request.getRecordID() != null && request.getRecordID() > 0){
            recordCriteria.and(DBConsts.ID).is(request.getRecordID());
        }
        var recordInfo = wyDrawLotsRecordRepository.query(recordCriteria).stream().findFirst().orElse(null);
        if(recordInfo == null){
            return new BizResult<>(0, "当前用户没有该商品的参与记录");
        }
        //endregion

        //region 校验当前规格剩余库存，已被设为白名单数量
        Criteria whiteCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ItemID").is(request.getItemID()).and("SpecId").is(recordInfo.getSpecId());
        whiteCriteria.and("HasWhiteList").is(true);
        var whiteRecord = wyDrawLotsRecordRepository.query(whiteCriteria);
        var specOneModel = itemInfo.getGoodsSpecModelList().stream().filter(x -> x.getSpecId().equals(recordInfo.getSpecId())).findFirst().orElse(null);
        if(specOneModel != null && specOneModel.getSpecNum() <= whiteRecord.size()){
            return new BizResult<>(0, "当前商品白名单设置已超库存");
        }
        for (var specOne : itemInfo.getGoodsSpecModelList()) {
            if(specOne.getHasSecondSpec()){
                var specTwoInfo = specOne.getSecondSpec().stream().filter(x -> x.getSpecId().equals(recordInfo.getSpecId())).findFirst().orElse(null);
                if(specTwoInfo != null && specTwoInfo.getSpecNum() <= whiteRecord.size()){
                    return new BizResult<>(0, "当前商品白名单设置已超库存");
                }
            }
        }
        //endregion
        
        //region 添加白名单
        WYDrawLotsRecord recordEntity = WYDrawLotsRecord.CreateEntity(WYDrawLotsRecord.class);
        recordEntity.setId(recordInfo.getId());
        recordEntity.setHasWhiteList(request.getHasWhiteList());
        Boolean result = wyDrawLotsRecordRepository.updateById(recordEntity);
        if(result != null && result == true){
            return new BizResult();
        }
        //endregion
        return new BizResult<>(0, "添加白名单失败");
    }
    //endregion

}
