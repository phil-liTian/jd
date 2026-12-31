package com.jd.mallcoo.cardvoucher.taskservice.export;

import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.mp.repository.task.UserExportTaskRepository;
import com.jd.mallcoo.cardvoucher.taskservice.redis.TaskLockRedis;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

@Service
public class ExportUnificationService {

    @Autowired
    private UserExportTaskRepository exportTaskRep;

    @Autowired
    private List<IExportService> callList;

    @Autowired
    private TaskLockRedis taskLockRedis;

    private static final int LIMIT = 1;

    private static final String KEY_EXPORT_CARDVOUCHERINFOLISTSERVICE_NAME = "Export_CardVoucherInfoListService";
    private static final String KEY_EXPORT_MCCARDVOUCHERINFOLISTSERVICE_NAME = "Export_MCCardVoucherInfoListService";
    private static final String KEY_EXPORT_CARDVOUCHERPUTINCHANNELSERVICE_NAME = "Export_CardVoucherPutInChannelService";
    private static final String KEY_EXPORT_DELIVERYPOINTLISTSERVICE_NAME = "Export_DeliveryPointListService";
    private static final String KEY_EXPORT_MPPUTINCOUPONLISTSERVICE_NAME = "Export_MPPutInCouponListService";
    private static final String KEY_EXPORT_THIRDPARTYVCODESERVICE_NAME = "Export_ThirdPartyVCodeService";
    private static final String KEY_EXPORT_COUPONDONATIONEXPORTSERVICE_NAME = "Export_CouponDonationExportService";
    private static final String KEY_EXPORT_COUPONCODEEXPORTSERVICE_NAME = "Export_CouponCodeExportService";

    public void cardVoucherInfoListServiceTaskLock() {
        taskLockRedis.jobLock(KEY_EXPORT_CARDVOUCHERINFOLISTSERVICE_NAME, 7200, this::cardVoucherInfoListServiceTask);
    }

    private void cardVoucherInfoListServiceTask() {
        handleTask(ExportTaskType.CardVoucherInfoList);
    }

    public void mcCardVoucherInfoListServiceTaskLock() {
        taskLockRedis.jobLock(KEY_EXPORT_MCCARDVOUCHERINFOLISTSERVICE_NAME, 7200, this::mcCardVoucherInfoListServiceTask);
    }

    private void mcCardVoucherInfoListServiceTask() {
        handleTask(ExportTaskType.McCardVoucherInfoList);
    }

    public void cardVoucherPutInChannelServiceTaskLock() {
        taskLockRedis.jobLock(KEY_EXPORT_CARDVOUCHERPUTINCHANNELSERVICE_NAME, 7200, this::cardVoucherPutInChannelServiceTask);
    }

    private void cardVoucherPutInChannelServiceTask() {
        handleTask(ExportTaskType.PutInChannelList);
    }

    public void deliveryPointListServiceTaskLock() {
        taskLockRedis.jobLock(KEY_EXPORT_DELIVERYPOINTLISTSERVICE_NAME, 7200, this::deliveryPointListServiceTask);
    }

    private void deliveryPointListServiceTask() {
        handleTask(ExportTaskType.DeliveryPointList);
    }

    public void mpPutInCouponListServiceTaskLock() {
        taskLockRedis.jobLock(KEY_EXPORT_MPPUTINCOUPONLISTSERVICE_NAME, 7200, this::mpPutInCouponListServiceTask);
    }

    private void mpPutInCouponListServiceTask() {
        handleTask(ExportTaskType.MPPutInCouponList);
    }

    public void thirdPartyVCodeServiceTaskLock() {
        taskLockRedis.jobLock(KEY_EXPORT_THIRDPARTYVCODESERVICE_NAME, 7200, this::thirdPartyVCodeServiceTask);
    }

    private void thirdPartyVCodeServiceTask() {
        handleTask(ExportTaskType.ThirdPartyVCode);
    }

    public void couponDonationExportServiceTaskLock() {
        taskLockRedis.jobLock(KEY_EXPORT_COUPONDONATIONEXPORTSERVICE_NAME, 7200, this::couponDonationExportServiceTask);
    }

    private void couponDonationExportServiceTask() {
        handleTask(ExportTaskType.CouponDonationList);
    }

    public void couponCodeExportServiceTaskLock() {
        taskLockRedis.jobLock(KEY_EXPORT_COUPONCODEEXPORTSERVICE_NAME, 7200, this::couponCodeExportServiceTask);
    }

    private void couponCodeExportServiceTask() {
        handleTask(ExportTaskType.CouponCodeExport);
    }

    private void handleTask(ExportTaskType exportTaskType) {
        List<UserExportTask> uetTaskList = exportTaskRep.getWaitList(LIMIT, exportTaskType);
        if (uetTaskList == null || uetTaskList.isEmpty()) {
            return;
        }


        for (UserExportTask task : uetTaskList) {
            for (IExportService call : callList) {
                call.export(task);
            }
        }
    }
}