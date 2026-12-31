package com.jd.mallcoo.cardvoucher.taskservice.export;

import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import org.springframework.stereotype.Service;

/**
 * 券库存投放渠道导出服务。
 * <p>
 * PutInCouponManage 表已废弃，券库存投放渠道导出能力整体停用，export 为空实现。
 * 历史实现见 git 记录。
 */
@Service
public class CardVoucherPutInChannelService implements IExportService {

    @Override
    public void export(UserExportTask item) {
        // PutInCouponManage 表已废弃，不再导出。
    }
}
