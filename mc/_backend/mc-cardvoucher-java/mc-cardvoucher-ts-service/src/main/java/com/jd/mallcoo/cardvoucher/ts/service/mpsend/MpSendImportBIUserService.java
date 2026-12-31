package com.jd.mallcoo.cardvoucher.ts.service.mpsend;

import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.enums.SendCoupon.MPPutInState;
import com.jd.mallcoo.cardvoucher.ts.repository.mpsendcoupon.MPPutInCouponRuleRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 后台发券 导入BI用户数据service
 */
@Service
public class MpSendImportBIUserService {




    @Autowired
    private MPPutInCouponRuleRepository mpPutInCouponRuleRepositoryAsync;


    /**
     * 执行数据接收并导入
     * 2023-11-03 BI反馈该功能已下线
     *
     * @return 任务响应
     */
    @Deprecated(since = "2023-11-03", forRemoval = false)
    public JobResponse<String> importBIMPPutInCouponUserInfo() {
        // 该功能已下线，直接返回成功
        return JobResponse.ok(null, "任务执行完成");
    }

    /**
     * 进行异常信息处理，此处将会改成统一的投放状态管理方法
     *
     * @param mpicrID   后台发券模板ID
     * @param updateId  更新人ID
     * @param updateName 更新人名称
     * @param mallID    商场ID
     */
    private void failure(Long mpicrID, Long updateId, String updateName, Long mallID) {
        // 单次执行失败之后，进行状态变更，状态变成传输失败
        mpPutInCouponRuleRepositoryAsync.updatePutInState(mpicrID, MPPutInState.ThirdMPFail, updateId, updateName, mallID);
    }
}
