package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.request.cddyc.DYCGiftPackageRequest;
import com.jd.mallcoo.custom.mp.contract.response.cddyc.DYCGiftPackageResponse;
import com.jd.mallcoo.custom.mp.contract.response.huiju.CouponInformationModel;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.cddyc.DYCGiftPackageRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.cddyc.DYCGiftPackage;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredValueCard;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Service
public class CDDYCService extends ServiceBase {

    @Autowired
    private DYCGiftPackageRepository dycGiftPackageRepository;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;

    /*获取全局新人礼配置*/
    public DYCGiftPackageResponse getGiftPackageConfig(BaseMallIDRequest request){
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        var config = dycGiftPackageRepository.queryOne(criteria);
        if(config != null){
            DYCGiftPackageResponse result = new DYCGiftPackageResponse();
            BeanUtils.copyProperties(config, result);
            //region 查询券中心剩余库存
            if(config.getCouponInfoList() != null && !config.getCouponInfoList().isEmpty()) {
                var couponList = RefreshCouponInfo(config.getCouponInfoList());
                List<CouponInformationModel> newCouponInfoList = ModelConverterUtil.toVos(couponList, CouponInformationModel.class);
                result.setCouponInfoList(newCouponInfoList);
            }
            //endregion

            return result;
        }
        throw new BizException(0, "未找到配置信息");
    }

    /*保存配置*/
    public DYCGiftPackageResponse saveGiftPackageConfig(DYCGiftPackageRequest request){
        //实体构建
        DYCGiftPackage entity = DYCGiftPackage.CreateEntity(DYCGiftPackage.class);
        BeanUtils.copyProperties(request, entity);
        entity.setMallid(request.getMallID());
        entity.setCouponInfoList(new ArrayList<>());
        for (var couponInfo : request.getCouponInfoList()) {
            CouponInfoModel couponModel = new CouponInfoModel();
            BeanUtils.copyProperties(couponInfo, couponModel);
            couponModel.setStoreOverCount(couponInfo.getStoreOverCount() - couponInfo.getPutInCount()); //总可用
            couponModel.setPutInCount(couponInfo.getPutInCount());//+ couponInfo.getUpdatePutInCount()
            couponModel.setRemainCount(couponInfo.getRemainCount());//+ couponInfo.getUpdatePutInCount()
            entity.getCouponInfoList().add(couponModel);
        }
        List<OperateLog> oldLogs = new ArrayList<>();

        //投放券  新增券可以投放
        try {
            List<CouponInformationModel> oldCouponInfo = new ArrayList<>();
            List<CouponInformationModel> newCouponInfo = new ArrayList<>();
            List<CouponInformationModel> oldActivityCoupon = new ArrayList<>();

            Criteria criteria = Criteria.where("MallID").is(request.getMallID());
            var oldActivity = dycGiftPackageRepository.queryOne(criteria);

            if(oldActivity != null){
                if(oldActivity.getLogs() != null){
                    oldLogs = oldActivity.getLogs();
                }
                var oaCoupon = oldActivity.getCouponInfoList().stream().filter(x -> x.getPutID() > 0).collect(Collectors.toList());
                if(oaCoupon != null && !oaCoupon.isEmpty()){
                    oldActivityCoupon = ModelConverterUtil.toVos(oaCoupon, CouponInformationModel.class);
                }
            }else{
                var itemNo = autoIncrementedStringRepository.getNextCode("GP"+request.getMallID(), request.getMallID(), JGHStoredValueCard.class.getName(),
                        "RuleNo", "00000");
                entity.setRuleNo(itemNo);
                OperateLog log = new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "新增 新人礼 配置");
                oldLogs.add(log);
            }

            for (var couponModel: request.getCouponInfoList()) {
                newCouponInfo.add(couponModel);
                if(couponModel.getPutID() > 0){
                    oldCouponInfo.add(couponModel);
                    if(couponModel.getUpdatePutInCount() != null && couponModel.getUpdatePutInCount() != 0){
                        OperateLog log = new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
                                StringUtils.join("调整券:", couponModel.getCouponName(),";券ID:",couponModel.getRuleID(),";投放库存:",couponModel.getUpdatePutInCount()));
                        oldLogs.add(log);

                        //数据库中原有券，当前最新剩余库存，调整投放量，特殊处理剩余库存字段
                        var oldCouponModel = oldActivityCoupon.stream().filter(x -> x.getRuleID() == couponModel.getRuleID()).findFirst().orElse(null);
                        if(oldCouponModel != null){
                            var entityCoupon = entity.getCouponInfoList().stream().filter(x -> x.getRuleID() == oldCouponModel.getRuleID()).findFirst().orElse(null);
                            if(entityCoupon != null){
                                entityCoupon.setRemainCount(oldCouponModel.getRemainCount() + couponModel.getUpdatePutInCount());
                            }
                        }
                    }

                }else{
                    OperateLog log = new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
                            StringUtils.join("新增券:", couponModel.getCouponName(),";券ID:",couponModel.getRuleID(),";投放库存:",couponModel.getPutInCount()));
                    oldLogs.add(log);
                }
            }

            //原有券
            if(oldActivityCoupon != null && !oldActivityCoupon.isEmpty()){
                for(var oldCouponModel: oldActivityCoupon){
                    var oldCoupon = request.getCouponInfoList().stream().filter(x -> x.getRuleID() == oldCouponModel.getRuleID()).collect(Collectors.toList());
                    if(oldCoupon == null || oldCoupon.isEmpty()){
                        //没有相等，删除操作
                        oldCouponInfo.add(oldCouponModel);
                        OperateLog log = new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
                                StringUtils.join("删除券:", oldCouponModel.getCouponName(),";券ID:",oldCouponModel.getRuleID(),";释放库存"));
                        oldLogs.add(log);
                    }

                }
            }

            List<CouponInformationModel> couponList = ChangeCouponInfo(oldCouponInfo, newCouponInfo, request.getMallID(), entity.getRuleNo(),  entity.getRuleNo(), 54);
            if(!couponList.isEmpty()){
                for (CouponInformationModel coupon : couponList) {
                    CouponInfoModel nCoupon = entity.getCouponInfoList().stream().filter(item -> item.getRuleID() == coupon.getRuleID()).findFirst().orElse(null);
                    if(nCoupon != null){
                        nCoupon.setPutID(coupon.getPutID());
                    }
                }
            }
        }catch (Exception ex){
//            throw new BizException(0, "券投放失败，请稍后重试！");
            throw new BizException(0, String.format("券投放失败：%s", ex.getMessage()));
        }
        entity.setLogs(oldLogs);
        defaualVal(entity);
        //修改或新增
        DYCGiftPackage globalConfigSaveOrUpdate = dycGiftPackageRepository.saveEntity(entity);
        DYCGiftPackageResponse result = new DYCGiftPackageResponse();
        BeanUtils.copyProperties(globalConfigSaveOrUpdate, result);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return result;
    }

}
