package com.jd.mallcoo.cardvoucher.mp.service.dict;

import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.CheckState;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
import com.jd.mallcoo.cardvoucher.enums.Basic.OPType;
import com.jd.mallcoo.cardvoucher.enums.Basic.ReceiveState;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.Basic.VerificationType;
import com.jd.mallcoo.cardvoucher.enums.Info.CancelType;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.enums.Task.DownLoadType;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskStatus;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import org.springframework.stereotype.Component;

import javax.annotation.PostConstruct;
import java.util.HashMap;
import java.util.Map;

/**
 * 卡券各类型数据字典
 * 对应 C#: Mc.CardVoucher.MP.Service.DICT.DataDict_CardVoucher
 */
@Component
public class DataDictCardVoucher {

    // ========== 卡券类型 ==========
    public static final Map<CardVoucherType, String> CARD_VOUCHER_TYPE_DICT = new HashMap<>();

    // ========== 券变更状态 ==========
    public static final Map<CouponChangeType, String> COUPON_CHANGE_TYPE_DICT = new HashMap<>();

    // ========== 使用状态 ==========
    public static final Map<UseCouponState, String> USE_COUPON_STATE_DICT = new HashMap<>();

    // ========== 领取状态 ==========
    public static final Map<ReceiveState, String> RECEIVE_STATE_DICT = new HashMap<>();

    // ========== 领取平台 ==========
    public static final Map<OPType, String> OP_TYPE_DICT = new HashMap<>();

    // ========== 核销类型 ==========
    public static final Map<VerificationType, String> VERIFICATION_TYPE_DICT = new HashMap<>();

    // ========== 导出类型 ==========
    public static final Map<ExportTaskType, String> EXPORT_TYPE_DICT = new HashMap<>();

    // ========== 导出状态 ==========
    public static final Map<ExportTaskStatus, String> EXPORT_STATUS_DICT = new HashMap<>();

    // ========== 审核状态 ==========
    public static final Map<CheckState, String> CHECK_STATE_DICT = new HashMap<>();

    // ========== 状态 ==========
    public static final Map<State, String> STATE_DICT = new HashMap<>();

    // ========== 撤销核销原因 ==========
    public static final Map<CancelType, String> CANCEL_TYPE_DICT = new HashMap<>();

    // ========== 下载类型 ==========
    public static final Map<DownLoadType, String> DOWNLOAD_TYPE_DICT = new HashMap<>();

    // ========== 模板key ==========
    public static final Map<String, String> TEMPLATE_KEY_DICT = new HashMap<>();

    // ========== 券变更渠道 ==========
    public static final Map<CouponChangeChannelV2, String> COUPON_CHANGE_CHANNEL_V2_DICT = new HashMap<>();

    // ========== 券可限制的核销渠道 ==========
    public static final Map<CouponChangeChannelV2, String> APPLY_USE_CHANNEL_DICT = new HashMap<>();

    // ========== 券的核销渠道 ==========
    public static final Map<CouponChangeChannelV2, String> USE_CHANNEL_DICT = new HashMap<>();

    @PostConstruct
    public void init() {
        initCardVoucherTypeDict();
        initCouponChangeTypeDict();
        initUseCouponStateDict();
        initReceiveStateDict();
        initOPTypeDict();
        initVerificationTypeDict();
        initExportTypeDict();
        initExportStatusDict();
        initCheckStateDict();
        initStateDict();
        initCancelTypeDict();
        initDownloadTypeDict();
        initTemplateKeyDict();
        initCouponChangeChannelV2Dict();
        initApplyUseChannelDict();
        initUseChannelDict();
    }

    private void initCardVoucherTypeDict() {
        for (CardVoucherType type : CardVoucherType.values()) {
            CARD_VOUCHER_TYPE_DICT.put(type, type.getDesc());
        }
    }

    private void initCouponChangeTypeDict() {
        COUPON_CHANGE_TYPE_DICT.put(CouponChangeType.Receive, CouponChangeType.Receive.getDesc());
        COUPON_CHANGE_TYPE_DICT.put(CouponChangeType.Use, CouponChangeType.Use.getDesc());
        COUPON_CHANGE_TYPE_DICT.put(CouponChangeType.Expire, CouponChangeType.Expire.getDesc());
        COUPON_CHANGE_TYPE_DICT.put(CouponChangeType.CancelVerification, CouponChangeType.CancelVerification.getDesc());
        COUPON_CHANGE_TYPE_DICT.put(CouponChangeType.ReturnCoupon, CouponChangeType.ReturnCoupon.getDesc());
        COUPON_CHANGE_TYPE_DICT.put(CouponChangeType.Freezed, CouponChangeType.Freezed.getDesc());
        COUPON_CHANGE_TYPE_DICT.put(CouponChangeType.Deleted, CouponChangeType.Deleted.getDesc());
        COUPON_CHANGE_TYPE_DICT.put(CouponChangeType.Donation, CouponChangeType.Donation.getDesc());
        COUPON_CHANGE_TYPE_DICT.put(CouponChangeType.Restore, CouponChangeType.Restore.getDesc());
    }

    private void initUseCouponStateDict() {
        USE_COUPON_STATE_DICT.put(UseCouponState.None, UseCouponState.Normal.getDesc());
        USE_COUPON_STATE_DICT.put(UseCouponState.Used, UseCouponState.Used.getDesc());
        USE_COUPON_STATE_DICT.put(UseCouponState.Expire, UseCouponState.Expire.getDesc());
        USE_COUPON_STATE_DICT.put(UseCouponState.Normal, UseCouponState.Normal.getDesc());
        USE_COUPON_STATE_DICT.put(UseCouponState.GroupbuyCancel, UseCouponState.GroupbuyCancel.getDesc());
    }

    private void initReceiveStateDict() {
        RECEIVE_STATE_DICT.put(ReceiveState.None, ReceiveState.NotReceive.getDesc());
        RECEIVE_STATE_DICT.put(ReceiveState.Receive, ReceiveState.Receive.getDesc());
        RECEIVE_STATE_DICT.put(ReceiveState.NotReceive, ReceiveState.NotReceive.getDesc());
    }

    private void initOPTypeDict() {
        OP_TYPE_DICT.put(OPType.Android, OPType.Android.getDesc());
        OP_TYPE_DICT.put(OPType.IOS, OPType.IOS.getDesc());
        OP_TYPE_DICT.put(OPType.Web, OPType.Web.getDesc());
        OP_TYPE_DICT.put(OPType.WeiXin, OPType.WeiXin.getDesc());
    }

    private void initVerificationTypeDict() {
        VERIFICATION_TYPE_DICT.put(VerificationType.MallVerification, VerificationType.MallVerification.getDesc());
        VERIFICATION_TYPE_DICT.put(VerificationType.ShopVerification, VerificationType.ShopVerification.getDesc());
    }

    private void initExportTypeDict() {
        EXPORT_TYPE_DICT.put(ExportTaskType.CardVoucherInfoList, ExportTaskType.CardVoucherInfoList.getDesc());
        EXPORT_TYPE_DICT.put(ExportTaskType.ThirdPartyVCode, ExportTaskType.ThirdPartyVCode.getDesc());
        EXPORT_TYPE_DICT.put(ExportTaskType.VoucherChannelList, ExportTaskType.VoucherChannelList.getDesc());
        EXPORT_TYPE_DICT.put(ExportTaskType.OfflineCouponList, ExportTaskType.OfflineCouponList.getDesc());
        EXPORT_TYPE_DICT.put(ExportTaskType.OfflineDeliveryList, ExportTaskType.OfflineDeliveryList.getDesc());
        EXPORT_TYPE_DICT.put(ExportTaskType.DeliveryPointList, ExportTaskType.DeliveryPointList.getDesc());
        EXPORT_TYPE_DICT.put(ExportTaskType.CancelList, ExportTaskType.CancelList.getDesc());
        EXPORT_TYPE_DICT.put(ExportTaskType.PutInChannelList, ExportTaskType.PutInChannelList.getDesc());
        EXPORT_TYPE_DICT.put(ExportTaskType.CouponCodeExport_Code, ExportTaskType.CouponCodeExport_Code.getDesc());
        EXPORT_TYPE_DICT.put(ExportTaskType.CouponCodeExport_ScanCode, ExportTaskType.CouponCodeExport_ScanCode.getDesc());
        EXPORT_TYPE_DICT.put(ExportTaskType.CouponDonationList, ExportTaskType.CouponDonationList.getDesc());
    }

    private void initExportStatusDict() {
        EXPORT_STATUS_DICT.put(ExportTaskStatus.Queue, ExportTaskStatus.Queue.getDesc());
        EXPORT_STATUS_DICT.put(ExportTaskStatus.ExportIn, ExportTaskStatus.ExportIn.getDesc());
        EXPORT_STATUS_DICT.put(ExportTaskStatus.ExportSuccess, ExportTaskStatus.ExportSuccess.getDesc());
        EXPORT_STATUS_DICT.put(ExportTaskStatus.Failure, ExportTaskStatus.Failure.getDesc());
        EXPORT_STATUS_DICT.put(ExportTaskStatus.Expired, ExportTaskStatus.Expired.getDesc());
    }

    private void initCheckStateDict() {
        CHECK_STATE_DICT.put(CheckState.Pending, CheckState.Pending.getDesc());
        CHECK_STATE_DICT.put(CheckState.Failure, CheckState.Failure.getDesc());
        CHECK_STATE_DICT.put(CheckState.Success, CheckState.Success.getDesc());
        CHECK_STATE_DICT.put(CheckState.WeiGuiXiaJia, CheckState.WeiGuiXiaJia.getDesc());
    }

    private void initStateDict() {
        STATE_DICT.put(State.None, State.None.getDesc());
        STATE_DICT.put(State.Normal, State.Normal.getDesc());
        STATE_DICT.put(State.Deleted, State.Deleted.getDesc());
    }

    private void initCancelTypeDict() {
        CANCEL_TYPE_DICT.put(CancelType.MoreThanOne, CancelType.MoreThanOne.getDesc());
        CANCEL_TYPE_DICT.put(CancelType.Fault, CancelType.Fault.getDesc());
    }

    private void initDownloadTypeDict() {
        DOWNLOAD_TYPE_DICT.put(DownLoadType.All, DownLoadType.All.getDesc());
        DOWNLOAD_TYPE_DICT.put(DownLoadType.NotDownLoad, DownLoadType.NotDownLoad.getDesc());
        DOWNLOAD_TYPE_DICT.put(DownLoadType.SelSection, DownLoadType.SelSection.getDesc());
    }

    private void initTemplateKeyDict() {
        TEMPLATE_KEY_DICT.put("50X70-1", "50X70-1");
        TEMPLATE_KEY_DICT.put("50X90-1", "50X90-1");
        TEMPLATE_KEY_DICT.put("50X90-2", "50X90-2");
        TEMPLATE_KEY_DICT.put("68X140-1", "68X140-1");
    }

    private void initCouponChangeChannelV2Dict() {
        for (CouponChangeChannelV2 channel : CouponChangeChannelV2.values()) {
            COUPON_CHANGE_CHANNEL_V2_DICT.put(channel, channel.getDesc());
        }
    }

    private void initApplyUseChannelDict() {
        APPLY_USE_CHANNEL_DICT.put(CouponChangeChannelV2.MP, CouponChangeChannelV2.MP.getDesc());
        APPLY_USE_CHANNEL_DICT.put(CouponChangeChannelV2.MallManager, CouponChangeChannelV2.MallManager.getDesc());
        APPLY_USE_CHANNEL_DICT.put(CouponChangeChannelV2.OpenPlatform, CouponChangeChannelV2.OpenPlatform.getDesc() + "（第三方）");
        APPLY_USE_CHANNEL_DICT.put(CouponChangeChannelV2.PassWord, CouponChangeChannelV2.PassWord.getDesc());
        APPLY_USE_CHANNEL_DICT.put(CouponChangeChannelV2.ElectronicSeal, CouponChangeChannelV2.ElectronicSeal.getDesc());
        APPLY_USE_CHANNEL_DICT.put(CouponChangeChannelV2.Cinema, CouponChangeChannelV2.Cinema.getDesc());
        APPLY_USE_CHANNEL_DICT.put(CouponChangeChannelV2.ShoppingMall, CouponChangeChannelV2.ShoppingMall.getDesc() + "（支持补差）");
        APPLY_USE_CHANNEL_DICT.put(CouponChangeChannelV2.MallcooPay, CouponChangeChannelV2.MallcooPay.getDesc() + "（支持补差）");
        APPLY_USE_CHANNEL_DICT.put(CouponChangeChannelV2.PointsForGift, CouponChangeChannelV2.PointsForGift.getDesc());
    }

    private void initUseChannelDict() {
        USE_CHANNEL_DICT.put(CouponChangeChannelV2.MP, CouponChangeChannelV2.MP.getDesc());
        USE_CHANNEL_DICT.put(CouponChangeChannelV2.MallManager, CouponChangeChannelV2.MallManager.getDesc());
        USE_CHANNEL_DICT.put(CouponChangeChannelV2.OpenPlatform, CouponChangeChannelV2.OpenPlatform.getDesc());
        USE_CHANNEL_DICT.put(CouponChangeChannelV2.PassWord, CouponChangeChannelV2.PassWord.getDesc());
        USE_CHANNEL_DICT.put(CouponChangeChannelV2.ElectronicSeal, CouponChangeChannelV2.ElectronicSeal.getDesc());
        USE_CHANNEL_DICT.put(CouponChangeChannelV2.Parking, CouponChangeChannelV2.Parking.getDesc());
        USE_CHANNEL_DICT.put(CouponChangeChannelV2.Cinema, CouponChangeChannelV2.Cinema.getDesc());
        USE_CHANNEL_DICT.put(CouponChangeChannelV2.ShoppingMall, CouponChangeChannelV2.ShoppingMall.getDesc());
        USE_CHANNEL_DICT.put(CouponChangeChannelV2.MallcooPay, CouponChangeChannelV2.MallcooPay.getDesc());
    }
}
