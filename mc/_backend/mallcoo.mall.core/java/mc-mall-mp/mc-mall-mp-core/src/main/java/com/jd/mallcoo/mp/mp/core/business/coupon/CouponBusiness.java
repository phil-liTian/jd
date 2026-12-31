package com.jd.mallcoo.mp.mp.core.business.coupon;

import com.jd.mallcoo.mp.mp.contract.dto.CouponMsgRes;
import com.jd.mallcoo.mp.mp.contract.dto.VoucherBonusViewModel;
import com.jd.mallcoo.mp.pojo.entity.promotion.Promotion;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionSign;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 浼樻儬鍒镐笟鍔＄被
 * 瀵瑰簲C#涓殑CouponBusiness绫?
 * 鎻愪緵浼樻儬鍒哥浉鍏充笟鍔＄殑鍏ュ彛
 */
@Service
public class CouponBusiness {

    @Autowired
    private CouponService couponService;

    /**
     * 鑾峰彇浼樻儬鍒歌鎯呭垪琛?
     *
     * @param service 浼樻儬鍒告湇鍔″疄渚?
     * @return 浼樻儬鍒歌鍥炬ā鍨嬪垪琛?
     */
    public List<VoucherBonusViewModel> getCouponDetails(CouponService service) {
        return service.getDetails();
    }

    /**
     * 鎶曟斁濂栧姳璁″垝鍒楄〃
     *
     * @param service  浼樻儬鍒告湇鍔″疄渚?
     * @param oldModel 鏃ф椿鍔ㄦā鍨?
     * @param newModel 鏂版椿鍔ㄦā鍨?
     * @return 浼樻儬鍒告秷鎭搷搴?
     */
    public CouponMsgRes putInRewardPlanList(CouponService service, Promotion oldModel, Promotion newModel) {
        return service.couponPutIn(oldModel, newModel);
    }

    /**
     * 鍙戦?佷紭鎯犲埜
     *
     * @param service   浼樻儬鍒告湇鍔″疄渚?
     * @param promotion 娲诲姩淇℃伅
     * @param obj       娲诲姩鎶ュ悕瀵硅薄
     * @param userInfo  鐢ㄦ埛淇℃伅
     * @return 浼樻儬鍒告秷鎭搷搴?
     */
    public CouponMsgRes sendCoupon(CouponService service, Promotion promotion, PromotionSign obj, UserCModel userInfo) {
        return service.sendCoupon(promotion, obj, userInfo);
    }
}
