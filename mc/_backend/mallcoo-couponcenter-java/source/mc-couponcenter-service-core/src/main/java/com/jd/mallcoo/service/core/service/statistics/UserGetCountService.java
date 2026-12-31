package com.jd.mallcoo.service.core.service.statistics;

import com.jd.mallcoo.common.utils.TimeHelper;
import com.jd.mallcoo.pojo.info.EDGetCouponRecord;
import com.jd.mallcoo.pojo.info.UserEDGetCouponRecord;
import com.jd.mallcoo.pojo.info.UserGetCouponRecord;
import com.jd.mallcoo.pojo.rule.PutInCouponManage;
import com.jd.mallcoo.service.core.repository.record.EDGetCouponRecordRepository;
import com.jd.mallcoo.service.core.repository.record.UserEDGetCouponRecordRepository;
import com.jd.mallcoo.service.core.repository.record.UserGetCouponRecordRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 用户领券限制数量service
 */
@Service
public class UserGetCountService {



    // 每日领取记录 仓储
    @Autowired
    private EDGetCouponRecordRepository edGetRepo;

    // 用户领取记录 仓储
    @Autowired
    private UserGetCouponRecordRepository userGetRecordRepo;

    // 用户每日领取记录 仓储
    @Autowired
    private UserEDGetCouponRecordRepository userEDGetRepo;



    /**
     * 查询指定天的领取记录
     * @param mallID 商场ID
     * @param picmList 投放集合
     * @return 领取记录列表
     */
    public List<EDGetCouponRecord> getEDGetList(long mallID, List<PutInCouponManage> picmList) {
        if (picmList == null || picmList.isEmpty()) {
            return null;
        }

        List<Long> picmIDs = picmList.stream()
                .filter(x -> !x.getIsEDMaxGetInfinite())
                .map(PutInCouponManage::getId)
                .collect(Collectors.toList());

        if (picmIDs == null || picmIDs.isEmpty()) {
            return null;
        }

        return edGetRepo.getList(mallID, picmIDs, TimeHelper.getDaysNumber());
    }

    /**
     * 查找投放对应的指定天的领取数量
     * @param picmID 投放ID
     * @param edGetList 指定天的领取记录集合
     * @return 领取数量
     */
    public int findEDGet(long picmID, List<EDGetCouponRecord> edGetList) {
        if (edGetList == null || edGetList.isEmpty()) {
            return 0;
        }
        EDGetCouponRecord edGet = edGetList.stream()
                .filter(x -> x.getPICMID() == picmID)
                .findFirst()
                .orElse(null);
        if (edGet == null) {
            return 0;
        }

        return edGet.getCount();
    }

    /**
     * 查询指定用户在相关投放中的领取数量
     * @param mallID 商场ID
     * @param userID 用户ID
     * @param picmList 投放集合
     * @return 用户领取记录列表
     */
    public List<UserGetCouponRecord> getUserGetList(long mallID, long userID, List<PutInCouponManage> picmList) {
        if (picmList == null || picmList.isEmpty() || userID <= 0) {
            return null;
        }

        List<Long> picmIDs = picmList.stream()
                .filter(x -> !x.getIsEPMaxGetInfinite())
                .map(PutInCouponManage::getId)
                .collect(Collectors.toList());

        if (picmIDs == null || picmIDs.isEmpty()) {
            return null;
        }

        return userGetRecordRepo.getList(mallID, userID, picmIDs);
    }

    /**
     * 查找投放对应的指定用户的领取数量
     * @param picmID 投放ID
     * @param userGetList 用户领取记录集合
     * @return 领取数量
     */
    public int findUserGet(long picmID, List<UserGetCouponRecord> userGetList) {
        if (userGetList == null || userGetList.isEmpty()) {
            return 0;
        }
        UserGetCouponRecord userGet = userGetList.stream()
                .filter(x -> x.getPICMID() == picmID)
                .findFirst()
                .orElse(null);
        if (userGet == null) {
            return 0;
        }

        return userGet.getCount();
    }

    /**
     * 查询指定用户在指定天的投放中的领取数量
     * @param mallID 商场ID
     * @param picmList 投放集合
     * @param userID 用户ID
     * @return 用户每日领取记录列表
     */
    public List<UserEDGetCouponRecord> getUserEDGetList(long mallID, List<PutInCouponManage> picmList, long userID) {
        if (picmList == null || picmList.isEmpty() || userID <= 0) {
            return null;
        }

        List<Long> picmIDs = picmList.stream()
                .filter(x -> x.getIsEPEDMaxGetInfinite() == null || !x.getIsEPEDMaxGetInfinite())
                .map(PutInCouponManage::getId)
                .collect(Collectors.toList());

        if (picmIDs == null || picmIDs.isEmpty()) {
            return null;
        }

        return userEDGetRepo.getList(mallID, picmIDs, userID, TimeHelper.getDaysNumber());
    }

    /**
     * 查找投放对应的指定用户在指定天的领取数量
     * @param picmID 投放ID
     * @param userEDGetList 用户在指定天的领取记录集合
     * @return 领取数量
     */
    public int findUserEDGet(long picmID, List<UserEDGetCouponRecord> userEDGetList) {
        if (userEDGetList == null || userEDGetList.isEmpty()) {
            return 0;
        }
        UserEDGetCouponRecord userGet = userEDGetList.stream()
                .filter(x -> x.getPICMID() == picmID)
                .findFirst()
                .orElse(null);
        if (userGet == null) {
            return 0;
        }

        return userGet.getCount();
    }
}
