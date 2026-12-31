package com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2;

import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;
import com.jd.mallcoo.mp.common.enums.StateEnum;
import com.jd.mallcoo.mp.common.enums.WeixinMessageType;
import com.jd.mallcoo.mp.common.enums.pqrtcode.PQRTPutInType;
import com.jd.mallcoo.mp.common.enums.pqrtcode.JumpType;
import com.jd.mallcoo.mp.common.enums.pqrtcode.ScanCodeState;
import com.jd.mallcoo.mp.common.enums.pqrtcode.ReceiveState;
import com.jd.mallcoo.mp.pojo.entity.mall.TemplateWH;
import com.jd.mallcoo.mp.pojo.entity.mall.JumpContent;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.DeliveryPoint;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.SmallTicketQrCode;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.SmallTicketQrCodeInfo;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.TemplateContent;
import com.jd.mallcoo.mp.pojo.entity.pqrttask.GeneratePDF;
import com.jd.mallcoo.mp.pojo.entity.pqrttask.GenerateQRCode;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Named;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * 小票二维码 V2 实体转DTO Mapper
 * V2 目标字段为小驼峰命名，需显式映射实体中的 PascalCase 字段名
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Mapper
public interface PQRTCodeV2Mapper {

    PQRTCodeV2Mapper INSTANCE = Mappers.getMapper(PQRTCodeV2Mapper.class);

    // ==================== SmallTicketQrCode ====================

    @Mapping(target = "mallId", source = "mallID")
    @Mapping(target = "smallTicketTemplateId", source = "smallTicketTemplateID")
    @Mapping(target = "paperTemplateId", source = "paperTemplateID")
    @Mapping(target = "putInCouponManageId", source = "putInCouponManageID")
    @Mapping(target = "thirdAppId", source = "thirdAppID")
    @Mapping(target = "thirdPartyId", source = "thirdPartyID")
    @Mapping(target = "thirdPartyTypeId", source = "thirdPartyTypeID")
    @Mapping(target = "dpTypeDesc", source = "dpType", qualifiedByName = "v2DpTypeToDesc")
    @Mapping(target = "jumpTypeDesc", source = "jumpType", qualifiedByName = "v2JumpTypeToDesc")
    @Mapping(target = "messageTypeDesc", source = "messageType", qualifiedByName = "v2MessageTypeToDesc")
    @Mapping(target = "cardTypeDesc", source = "cardType", qualifiedByName = "v2CardTypeToDesc")
    @Mapping(target = "stateDesc", source = "state", qualifiedByName = "v2StateToDesc")
    @Mapping(target = "templateContent", source = "templateContent")
    @Mapping(target = "jumpContent", source = "jumpContent")
    SmallTicketQrCodeDTOV2 toDTOV2(SmallTicketQrCode entity);

    List<SmallTicketQrCodeDTOV2> toDTOV2List(List<SmallTicketQrCode> entityList);

    // ==================== DeliveryPoint ====================

    @Mapping(target = "mallId", source = "mallID")
    @Mapping(target = "smallTicketQrCodeId", source = "smallTicketQrCodeID")
    @Mapping(target = "thirdPartyId", source = "thirdPartyID")
    @Mapping(target = "dpTypeDesc", source = "dpType", qualifiedByName = "v2DpTypeToDesc")
    @Mapping(target = "stateDesc", source = "state", qualifiedByName = "v2StateToDesc")
    DeliveryPointDTOV2 toDeliveryPointDTOV2(DeliveryPoint entity);

    List<DeliveryPointDTOV2> toDeliveryPointDTOV2List(List<DeliveryPoint> entityList);

    // ==================== GeneratePDF ====================

    @Mapping(target = "mallId", source = "mallID")
    @Mapping(target = "smallTicketQrCodeId", source = "smallTicketQrCodeID")
    @Mapping(target = "deliveryPointId", source = "deliveryPointID")
    @Mapping(target = "statusDesc", source = "status", qualifiedByName = "v2ExportStatusToDesc")
    GeneratePDFDTOV2 toGeneratePDFDTOV2(GeneratePDF entity);

    List<GeneratePDFDTOV2> toGeneratePDFDTOV2List(List<GeneratePDF> entityList);

    // ==================== GenerateQRCode ====================

    @Mapping(target = "smallTicketQrCodeId", source = "smallTicketQrCodeID")
    @Mapping(target = "putInCouponManageId", source = "putInCouponManageID")
    @Mapping(target = "deliveryPointId", source = "deliveryPointID")
    @Mapping(target = "createTime", source = "creatTime")
    @Mapping(target = "statusDesc", source = "status", qualifiedByName = "v2ExportStatusToDesc")
    GenerateQRCodeDTOV2 toGenerateQRCodeDTOV2(GenerateQRCode entity);

    List<GenerateQRCodeDTOV2> toGenerateQRCodeDTOV2List(List<GenerateQRCode> entityList);

    // ==================== SmallTicketQrCodeInfo ====================

    @Mapping(target = "smallTicketQrCodeId", source = "smallTicketQrCodeID")
    @Mapping(target = "putInChannelId", source = "putInChannelID")
    @Mapping(target = "deliveryPointId", source = "deliveryPointID")
    @Mapping(target = "mallId", source = "mallID")
    @Mapping(target = "qrId", source = "qrID")
    @Mapping(target = "thirdPartyId", source = "thirdPartyID")
    @Mapping(target = "receiveUserId", source = "receiveUserID")
    @Mapping(target = "createId", source = "createID")
    @Mapping(target = "scanCodeStateDesc", source = "scanCodeState", qualifiedByName = "v2ScanCodeStateToDesc")
    @Mapping(target = "receiveStateDesc", source = "receiveState", qualifiedByName = "v2ReceiveStateToDesc")
    SmallTicketQrCodeInfoDTOV2 toSmallTicketQrCodeInfoDTOV2(SmallTicketQrCodeInfo entity);

    List<SmallTicketQrCodeInfoDTOV2> toSmallTicketQrCodeInfoDTOV2List(List<SmallTicketQrCodeInfo> entityList);

    // ==================== TemplateContent ====================

    @Mapping(target = "qrScanWH", source = "qrsCanWH")
    TemplateContentDTOV2 toTemplateContentDTOV2(TemplateContent entity);

    TemplateContent toTemplateContent(TemplateContentDTOV2 entity);

    // ==================== JumpContent ====================

    @Mapping(target = "oneId", source = "oneID")
    @Mapping(target = "towId", source = "towID")
    JumpContentDTOV2 toJumpContentDTOV2(JumpContent entity);

    @Mapping(target = "oneID", source = "oneId")
    @Mapping(target = "towID", source = "towId")
    JumpContent toJumpContent(JumpContentDTOV2 entity);

    // ==================== TemplateWH ====================

    TemplateWHDTOV2 toTemplateWHDTOV2(TemplateWH entity);

    TemplateWH toTemplateWH(TemplateWHDTOV2 entity);

    // ==================== 枚举转描述 ====================

    @Named("v2DpTypeToDesc")
    default String dpTypeToDesc(Integer dpType) {
        if (dpType == null) {
            return null;
        }
        for (PQRTPutInType type : PQRTPutInType.values()) {
            if (type.getCode() == dpType) {
                return type.getDesc();
            }
        }
        return null;
    }

    @Named("v2JumpTypeToDesc")
    default String jumpTypeToDesc(Integer jumpType) {
        if (jumpType == null) {
            return null;
        }
        for (JumpType type : JumpType.values()) {
            if (type.getCode() == jumpType) {
                return type.getDesc();
            }
        }
        return null;
    }

    @Named("v2MessageTypeToDesc")
    default String messageTypeToDesc(Integer messageType) {
        if (messageType == null) {
            return null;
        }
        for (WeixinMessageType type : WeixinMessageType.values()) {
            if (type.getCode() == messageType) {
                return type.getDesc();
            }
        }
        return null;
    }

    @Named("v2CardTypeToDesc")
    default String cardTypeToDesc(Integer cardType) {
        if (cardType == null) {
            return null;
        }
        switch (cardType) {
            case 0:
                return "无意义的，防止某些序列化工具在序列化时报错";
            case 1:
                return "券";
            case 2:
                return "抽奖";
            default:
                return null;
        }
    }

    @Named("v2StateToDesc")
    default String stateToDesc(Integer state) {
        if (state == null) {
            return null;
        }
        for (StateEnum type : StateEnum.values()) {
            if (type.getCode() == state) {
                return type.getDesc();
            }
        }
        return null;
    }

    @Named("v2ExportStatusToDesc")
    default String exportStatusToDesc(Integer status) {
        if (status == null) {
            return null;
        }
        for (ExportExcelStatus type : ExportExcelStatus.values()) {
            if (type.getCode() == status) {
                return type.getDesc();
            }
        }
        return null;
    }

    @Named("v2ScanCodeStateToDesc")
    default String scanCodeStateToDesc(Integer scanCodeState) {
        if (scanCodeState == null) {
            return null;
        }
        for (ScanCodeState type : ScanCodeState.values()) {
            if (type.getCode() == scanCodeState) {
                return type.getDesc();
            }
        }
        return null;
    }

    @Named("v2ReceiveStateToDesc")
    default String receiveStateToDesc(Integer receiveState) {
        if (receiveState == null) {
            return null;
        }
        for (ReceiveState type : ReceiveState.values()) {
            if (type.getCode() == receiveState) {
                return type.getDesc();
            }
        }
        return null;
    }
}
