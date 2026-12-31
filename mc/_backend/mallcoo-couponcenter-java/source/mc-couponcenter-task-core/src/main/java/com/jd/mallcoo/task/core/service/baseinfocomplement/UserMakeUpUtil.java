package com.jd.mallcoo.task.core.service.baseinfocomplement;


import com.jd.mallcoo.common.apidto.ResponseModel;
import com.jd.mallcoo.common.apidto.user.request.GetUserBatchModel;
import com.jd.mallcoo.common.apidto.user.request.GetUserBatchRequest;
import com.jd.mallcoo.common.apidto.user.response.UserBatchCModel;
import com.jd.mallcoo.common.apidto.user.response.UserBatchDicCModel;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.task.core.client.UserClient;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 用户信息补全工具类
 */
@Component
public class UserMakeUpUtil {
    /**
     * 最大获取用户数量
     */
    private static final int GET_USER_MAX_COUNT = 500;

    @Autowired
    private UserClient userClient;

    /**
     * 拼接修改用户信息的Update
     *
     * @param userBatchDic 用户信息字典
     * @param coupon       券信息实体
     * @return Update定义列表
     */
    public Map<String, Object> getUserUpdate(Map<String, UserBatchCModel> userBatchDic, CardVoucherInfo coupon) {
        Map<String, Object> updateMap = new HashMap<>();

        if (userBatchDic == null || userBatchDic.isEmpty()) {
            return updateMap;
        }

        // 如果当前的userid不在查询出来的batachuser里面，当前直接跳出
        boolean hasUsers = userBatchDic.containsKey(String.valueOf(coupon.getUserID()));
        if (!hasUsers) {
            return updateMap;
        }

        UserBatchCModel currentUser = userBatchDic.get(String.valueOf(coupon.getUserID()));
        if (currentUser == null) {
            return updateMap;
        }

        // 判断昵称是否为空
        if (currentUser.getNickName() != null && !currentUser.getNickName().isEmpty()) {
            updateMap.put("NickName", currentUser.getNickName());
        }
        // 判断手机号码是否为空
        if (currentUser.getMobile() != null && !currentUser.getMobile().isEmpty()) {
            updateMap.put("Mobile", currentUser.getMobile());
        }
        // 判断卡号是否为空
        if (currentUser.getCardNo() != null && !currentUser.getCardNo().isEmpty()) {
            updateMap.put("CardNo", currentUser.getCardNo());
        }

        return updateMap;
    }

    /**
     * 获取券对应的用户信息
     *
     * @param couponList 卡券实体集合
     * @return 用户信息字典
     */
    public Map<String, UserBatchCModel> getUserInfo(List<CardVoucherInfo> couponList) {
        // 获取实际需要处理用户信息的券
        List<CardVoucherInfo> allUserCouponList = getUserCouponList(couponList);
        if (allUserCouponList == null || allUserCouponList.isEmpty()) {
            return null;
        }

        // 集合按照指定长度分割
        List<List<CardVoucherInfo>> userCouponListMerge = splitListByLength(allUserCouponList);

        Map<String, UserBatchCModel> allUserDic = new HashMap<>(couponList.size());
        for (List<CardVoucherInfo> userCouponList : userCouponListMerge) {
            Map<String, UserBatchCModel> userDic = getUserInfoPage(userCouponList);
            concatUserDic(allUserDic, userDic);
        }

        return allUserDic;
    }

    /**
     * 拼接用户
     *
     * @param allUserDic 所有用户字典
     * @param userDic    用户字典
     */
    private void concatUserDic(Map<String, UserBatchCModel> allUserDic, Map<String, UserBatchCModel> userDic) {
        if (userDic == null || userDic.isEmpty()) {
            return;
        }

        for (Map.Entry<String, UserBatchCModel> userDicKV : userDic.entrySet()) {
            if (allUserDic.containsKey(userDicKV.getKey())) {
                continue;
            }
            allUserDic.put(userDicKV.getKey(), userDicKV.getValue());
        }
    }

    /**
     * 按照指定长度分割List集合
     *
     * @param couponList 券列表
     * @return 分割后的列表
     */
    private List<List<CardVoucherInfo>> splitListByLength(List<CardVoucherInfo> couponList) {
        List<List<CardVoucherInfo>> listMerge = new ArrayList<>();
        for (int i = 0; i < couponList.size(); i += GET_USER_MAX_COUNT) {
            listMerge.add(couponList.subList(i, Math.min(i + GET_USER_MAX_COUNT, couponList.size())));
        }
        return listMerge;
    }

    /**
     * 获取券对应的用户信息
     *
     * @param userCouponList 用户券列表
     * @return 用户信息字典
     */
    private Map<String, UserBatchCModel> getUserInfoPage(List<CardVoucherInfo> userCouponList) {
        Map<Long, Long> couponListGroupBy = userCouponList.stream()
                .collect(Collectors.toMap(
                        CardVoucherInfo::getUserID,
                        CardVoucherInfo::getMallID,
                        (existing, replacement) -> existing
                ));

        // 通过批量得到接口拿到所有得到用户信息
        GetUserBatchRequest userBatchRequest = new GetUserBatchRequest();
        userBatchRequest.setGetList(new ArrayList<>());

        for (Map.Entry<Long, Long> item : couponListGroupBy.entrySet()) {
            GetUserBatchModel model = new GetUserBatchModel();
            model.setMallID(item.getValue());
            model.setParaType(1); // 1：userid
            model.setParaValue(item.getKey().toString());
            model.setRefID(item.getKey().toString());
            userBatchRequest.getGetList().add(model);
        }

        ResponseModel<UserBatchDicCModel> useBatch = userClient.getUserBatch(userBatchRequest);
        if (useBatch.getCode() != 1 || useBatch.getData().getUserBatchDic().isEmpty()) {
            return null; // 查询失败，跳出本次执行
        }

        return useBatch.getData().getUserBatchDic();
    }

    /**
     * 获取需要补全用户信息的券数据
     *
     * @param couponList 券数据集合
     * @return 需要补全的券列表
     */
    private List<CardVoucherInfo> getUserCouponList(List<CardVoucherInfo> couponList) {
        List<CardVoucherInfo> userCouponList = new ArrayList<>(couponList.size());
        for (CardVoucherInfo coupon : couponList) {
            // 没有找到对应卡券 或者 已经有会员卡号、手机号、昵称的卡券，不需要再做补全
            if (coupon.getCardNo() != null && !coupon.getCardNo().isEmpty() &&
                    coupon.getMobile() != null && !coupon.getMobile().isEmpty() &&
                    coupon.getNickName() != null && !coupon.getNickName().isEmpty()) {
                continue;
            }
            userCouponList.add(coupon);
        }
        return userCouponList;
    }
}