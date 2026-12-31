package com.jd.mallcoo.cardvoucher.mp.service.basic;

import com.jd.mallcoo.cardvoucher.contract.common.Tuple;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.entity.info.ThirdPartyVCode;
import com.jd.mallcoo.cardvoucher.mp.repository.info.ThirdPartyVCodeRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.util.Pair;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 第三方VCode管理服务
 * 对应 C#: ThirdPartyVCodeService (Mc.CardVoucher.MP.Service.Basic)
 * 注意：mc-coupon-api-service 中已存在同名 Service，此为 MP 模块的独立实现
 */
@Service
public class ThirdPartyVCodeService {

    @Autowired
    private ThirdPartyVCodeRepository thirdPartyVCodeRepository;

    /**
     * 分页查询
     *
     * @param tpvc            第三方VCode实体
     * @param createTimeBegin 创建时间[开始]
     * @param createTimeEnd   创建时间[结束]
     * @param pageSize        数量
     * @param pageIndex       页数
     * @return 结果
     */
    public Result<List<ThirdPartyVCode>> getThirdpVCList(ThirdPartyVCode tpvc, LocalDateTime createTimeBegin,
                                                         LocalDateTime createTimeEnd, int pageSize, int pageIndex) {
        Tuple tuple = thirdPartyVCodeRepository.getPageList(
                tpvc, createTimeBegin, createTimeEnd, pageSize, pageIndex);
        Result<List<ThirdPartyVCode>> result = new Result<>();
        result.setData(tuple.getList());
        result.setCount(tuple.getCount());
        return result;
    }

    /**
     * 分页查询
     *
     * @param tpvc            第三方VCode实体
     * @param createTimeBegin 创建时间[开始]
     * @param createTimeEnd   创建时间[结束]
     * @param pageSize        数量
     * @param pageIndex       页数
     * @return 分页结果
     */
    public Pair<List<ThirdPartyVCode>, Long> getPageList(ThirdPartyVCode tpvc, LocalDateTime createTimeBegin,
                                                        LocalDateTime createTimeEnd, int pageSize, int pageIndex) {
        Tuple tuple = thirdPartyVCodeRepository.getPageList(
                tpvc, createTimeBegin, createTimeEnd, pageSize, pageIndex);
        return Pair.of(tuple.getList(), tuple.getCount());
    }

    /**
     * 逻辑删除
     *
     * @param tpvcList   第三方VCode集合
     * @param updateID   修改人ID
     * @param updateName 修改人姓名
     * @return 返回删除失败的VCode集合
     */
    public List<ThirdPartyVCode> logicalDelete(List<ThirdPartyVCode> tpvcList, long updateID, String updateName) {
        List<ThirdPartyVCode> failureList = new ArrayList<>();

        for (ThirdPartyVCode item : tpvcList) {
            ThirdPartyVCode tpvc = null;
            try {
                tpvc = thirdPartyVCodeRepository.logicalDelete(
                        item.getCardVoucherRuleID(), item.getVCode(), updateID, updateName, item.getMallID());
            } catch (Exception e) {
                failureList.add(item);
                continue;
            }
            if (tpvc == null) {
                failureList.add(item);
            }
        }

        return failureList;
    }

    /**
     * 按 CVRID 分页查询未使用第三方券码（V2，忽略 MallID）
     */
    public Pair<List<ThirdPartyVCode>, Long> getUnusedPageList(long cvrID, int pageSize, int pageIndex) {
        Tuple tuple = thirdPartyVCodeRepository.getUnusedPageList(cvrID, pageSize, pageIndex);
        return Pair.of(tuple.getList(), tuple.getCount());
    }

    /**
     * 逻辑删除（V2，按 CVRID+VCode，忽略 MallID）
     *
     * @return 删除失败的集合
     */
    public List<ThirdPartyVCode> logicalDeleteByCvrId(List<ThirdPartyVCode> tpvcList,
                                                     long updateID, String updateName) {
        List<ThirdPartyVCode> failureList = new ArrayList<>();
        for (ThirdPartyVCode item : tpvcList) {
            ThirdPartyVCode tpvc = null;
            try {
                tpvc = thirdPartyVCodeRepository.logicalDeleteByCvrIdAndVCode(
                        item.getCardVoucherRuleID(), item.getVCode(), updateID, updateName);
            } catch (Exception e) {
                failureList.add(item);
                continue;
            }
            if (tpvc == null) {
                failureList.add(item);
            }
        }
        return failureList;
    }
}
