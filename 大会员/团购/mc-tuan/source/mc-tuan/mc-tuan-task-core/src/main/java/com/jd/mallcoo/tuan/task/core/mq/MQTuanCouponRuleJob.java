package com.jd.mallcoo.tuan.task.core.mq;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.tuan.pojo.mongo.GoodsInfo;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.jd.mallcoo.tuan.pojo.mongo.model.TuanCoupon;
import com.jd.mallcoo.tuan.service.contract.request.RuleChangeNotifyMqModel;
import com.jd.mallcoo.tuan.task.core.client.dto.JoinShop;
import com.jd.mallcoo.tuan.task.core.client.request.GetJoinShopByRulesRequest;
import com.jd.mallcoo.tuan.task.core.client.response.GetJoinShopByRulesModel;
import com.jd.mallcoo.tuan.task.core.repository.mongo.GoodsInfoRepository;
import com.jd.mallcoo.tuan.task.core.repository.mongo.TuanRepository;
import com.jd.mallcoo.tuan.task.core.service.Coupon2Service;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.rabbit.annotation.Exchange;
import org.springframework.amqp.rabbit.annotation.Queue;
import org.springframework.amqp.rabbit.annotation.QueueBinding;
import org.springframework.amqp.rabbit.annotation.RabbitListener;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.util.Pair;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;
import java.util.stream.Collectors;

@Service
public class MQTuanCouponRuleJob {

    private final Logger logger = LoggerFactory.getLogger(MQTuanCouponRuleJob.class);
    @Autowired
    private TuanRepository tuanRep;
    @Autowired
    private GoodsInfoRepository goodInfoRep;
    @Autowired
    private Coupon2Service coupon2Service;

    @RabbitListener(bindings = @QueueBinding(value = @Queue("CouponCenter.RuleChange.TuanCouponRuleChange"),
            exchange = @Exchange(value = "CouponCenter", type = "direct"), key = "CouponCenter.RuleChange"))
    public void mqTuanCouponRuleJob(String message) {
        try {
            logger.info("MQTuanCouponRuleJob : {}", message);
            RuleChangeNotifyMqModel model = JsonUtil.parseObject(message, RuleChangeNotifyMqModel.class);
            // 投放渠道  4:团购
            if (model != null && model.getPicIdList() != null && model.getPicIdList().contains(4L)) {
                logger.info("进入团购,开始查询商场{}团购包含了规则{}的数据", model.getMallId(), model.getRuleNo());
                List<TuanOffer> tuanList = tuanRep.getListByCouponRuleId(model.getMallId(), model.getRuleId());
                executeChangeRuleList(tuanList);
            }
        } catch (Exception e) {
            logger.error("MQTuanCouponRuleJob", e);
        }
    }

    /**
     * 团购集合数据处理
     */
    private void executeChangeRuleList(List<TuanOffer> tuanList) {
        if (tuanList != null && !tuanList.isEmpty()) {
            for (TuanOffer item : tuanList) {
                if (item.getIsUseScope() != null && item.getIsUseScope() && item.getIsOpenScope() != null && item.getIsOpenScope()) {
                    executeTuan(item);
                }
            }
        }
    }

    private void executeTuan(TuanOffer tuanOffer) {
        try {
            // 获取团购配置的券数据集合
            List<GoodsInfo> goodsInfoList = goodInfoRep.getGoodsInfo(tuanOffer.getId());
            if (goodsInfoList != null && !goodsInfoList.isEmpty()) {
                List<Long> ruleIdList = goodsInfoList.stream().map(GoodsInfo::getCvrId).collect(Collectors.toList());
                List<List<Long>> couponIdGroup = getCouponRuleIdListGroup(ruleIdList, 20);
                Pair<List<TuanCoupon>, List<Long>> couponTuple = executeTuanCouponRule(tuanOffer.getMallId(), couponIdGroup);
                if (couponTuple.getFirst().isEmpty()) {
                    logger.info("未查询到团购{}存在规则数据", tuanOffer.getId());
                    return;
                }
                tuanOffer.setCouponRuleIdList(ruleIdList);
                tuanOffer.setScopeType(!couponTuple.getSecond().isEmpty() ? 2 : 1);
                tuanOffer.setTuanCoupons(couponTuple.getFirst());
                tuanOffer.setShopIdList(getDistinctShopIdList(couponTuple.getSecond()));
                // 修改
                tuanRep.modifyTuanCoupon(tuanOffer);
            }
        } catch (Exception e) {
            // 忽略异常
        }
    }

    /**
     * 由于券规则查询一次最多20条记录，所以需要分组计算
     */
    private List<List<Long>> getCouponRuleIdListGroup(List<Long> couponIdList, int maxLength) {
        List<List<Long>> list = new ArrayList<>();
        if (couponIdList.size() > maxLength) {
            List<Long> promotionCouponIdList = new ArrayList<>();
            for (Long couponId : couponIdList) {
                if (promotionCouponIdList.size() == maxLength) {
                    list.add(promotionCouponIdList);
                    promotionCouponIdList = new ArrayList<>();
                }
                promotionCouponIdList.add(couponId);
            }
            if (!promotionCouponIdList.isEmpty()) {
                list.add(promotionCouponIdList);
            }
        } else {
            list.add(couponIdList);
        }
        return list;
    }

    private Pair<List<TuanCoupon>, List<Long>> executeTuanCouponRule(Long mallId, List<List<Long>> couponRulesGroup) {
        List<TuanCoupon> tuanCouponList = new ArrayList<>();
        List<Long> shopList = new ArrayList<>();
        try {
            if (couponRulesGroup == null || couponRulesGroup.isEmpty()) {
                return Pair.of(tuanCouponList, shopList);
            }
            for (List<Long> couponIds : couponRulesGroup) {
                GetJoinShopByRulesRequest request = new GetJoinShopByRulesRequest();
                request.setMallID(mallId);
                request.setRuleIDList(couponIds);

                List<GetJoinShopByRulesModel> couponResult = coupon2Service.getJoinShopByRules(request);
                if (couponResult != null) {
                    for (GetJoinShopByRulesModel item : couponResult) {
                        TuanCoupon tuanCoupon = new TuanCoupon();
                        tuanCoupon.setIsMallCoupon(item.getVerification() != 3);
                        tuanCoupon.setCouponRuleId(item.getRuleID());
                        tuanCoupon.setShopIdList(item.getVerification() == 3 ? item.getJoinShopList().stream().map(JoinShop::getId).collect(Collectors.toList()) : new ArrayList<>());

                        tuanCouponList.add(tuanCoupon);

                        if (item.getVerification() == 3) {
                            shopList.addAll(item.getJoinShopList().stream().map(JoinShop::getId).toList());
                        }
                    }
                }
            }
        } catch (Exception e) {
            // 忽略异常
        }
        return Pair.of(tuanCouponList, shopList);
    }

    private static List<Long> getDistinctShopIdList(List<Long> shops) {
        Set<Long> uniqueNumbers = new HashSet<>(shops);
        // 将去重后的结果转回List

        return new ArrayList<>(uniqueNumbers);
    }
}
