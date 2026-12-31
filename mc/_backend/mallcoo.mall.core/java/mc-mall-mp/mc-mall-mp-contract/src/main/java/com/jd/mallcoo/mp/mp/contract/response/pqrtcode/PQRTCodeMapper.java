package com.jd.mallcoo.mp.mp.contract.response.pqrtcode;

import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;
import com.jd.mallcoo.mp.common.enums.StateEnum;
import com.jd.mallcoo.mp.common.enums.WeixinMessageType;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.DeliveryPoint;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.SmallTicketQrCode;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.SmallTicketQrCodeInfo;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.TemplateContent;
import com.jd.mallcoo.mp.pojo.entity.mall.JumpContent;
import com.jd.mallcoo.mp.pojo.entity.pqrttask.GeneratePDF;
import com.jd.mallcoo.mp.pojo.entity.pqrttask.GenerateQRCode;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Named;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * 小票二维码相关实体转DTO Mapper
 */
@Mapper
public interface PQRTCodeMapper {

    PQRTCodeMapper INSTANCE = Mappers.getMapper(PQRTCodeMapper.class);

    /**
     * SmallTicketQrCode Entity 转 SmallTicketQrCodeDTO
     */
    @Mapping(target = "dpTypeDesc", source = "dpType", qualifiedByName = "dpTypeToDesc")
    @Mapping(target = "jumpTypeDesc", source = "jumpType", qualifiedByName = "jumpTypeToDesc")
    @Mapping(target = "messageTypeDesc", source = "messageType", qualifiedByName = "messageTypeToDesc")
    @Mapping(target = "cardTypeDesc", source = "cardType", qualifiedByName = "cardTypeToDesc")
    @Mapping(target = "stateDesc", source = "state", qualifiedByName = "stateToDesc")
    @Mapping(target = "templateContent", source = "templateContent")
    @Mapping(target = "jumpContent", source = "jumpContent")
    SmallTicketQrCodeDTO toDTO(SmallTicketQrCode entity);

    SmallTicketQrCode toEntity(SmallTicketQrCodeDTO dto);

    List<SmallTicketQrCodeDTO> toDTOList(List<SmallTicketQrCode> entityList);

    /**
     * DeliveryPoint Entity 转 DeliveryPointDTO
     */
    @Mapping(target = "dpTypeDesc", source = "dpType", qualifiedByName = "dpTypeToDesc")
    @Mapping(target = "stateDesc", source = "state", qualifiedByName = "stateToDesc")
    DeliveryPointDTO toDeliveryPointDTO(DeliveryPoint entity);

    DeliveryPoint toEntity(DeliveryPointDTO dto);

    List<DeliveryPoint> toEntity(List<DeliveryPointDTO> dtoList);

    List<DeliveryPointDTO> toDeliveryPointDTOList(List<DeliveryPoint> entityList);

    /**
     * GeneratePDF Entity 转 GeneratePDFDTO
     */
    @Mapping(target = "statusDesc", source = "status", qualifiedByName = "exportStatusToDesc")
    GeneratePDFDTO toGeneratePDFDTO(GeneratePDF entity);

    List<GeneratePDFDTO> toGeneratePDFDTOList(List<GeneratePDF> entityList);

    /**
     * GenerateQRCode Entity 转 GenerateQRCodeDTO
     */
    @Mapping(target = "statusDesc", source = "status", qualifiedByName = "exportStatusToDesc")
    GenerateQRCodeDTO toGenerateQRCodeDTO(GenerateQRCode entity);

    List<GenerateQRCodeDTO> toGenerateQRCodeDTOList(List<GenerateQRCode> entityList);

    /**
     * SmallTicketQrCodeInfo Entity 转 SmallTicketQrCodeInfoDTO
     */
    @Mapping(target = "scanCodeStateDesc", source = "scanCodeState", qualifiedByName = "scanCodeStateToDesc")
    @Mapping(target = "receiveStateDesc", source = "receiveState", qualifiedByName = "receiveStateToDesc")
    SmallTicketQrCodeInfoDTO toSmallTicketQrCodeInfoDTO(SmallTicketQrCodeInfo entity);

    List<SmallTicketQrCodeInfoDTO> toSmallTicketQrCodeInfoDTOList(List<SmallTicketQrCodeInfo> entityList);

    /**
     * TemplateContent Entity 转 TemplateContentDTO
     */
    TemplateContentDTO toTemplateContentDTO(TemplateContent entity);

    TemplateContent toTemplateContent(TemplateContentDTO entity);

    /**
     * JumpContent Entity 转 JumpContentDTO
     */
    JumpContentDTO toJumpContentDTO(JumpContent entity);

    JumpContent toJumpContent(JumpContentDTO entity);

    List<TemplateContentDTO> toTemplateContentDTOList(List<TemplateContent> entityList);

    // ==================== 枚举转描述转换方法 ====================

    @Named("dpTypeToDesc")
    default String dpTypeToDesc(Integer dpType) {
        if (dpType == null) {
            return null;
        }
        for (com.jd.mallcoo.mp.common.enums.pqrtcode.PQRTPutInType type : com.jd.mallcoo.mp.common.enums.pqrtcode.PQRTPutInType.values()) {
            if (type.getCode() == dpType) {
                return type.getDesc();
            }
        }
        return null;
    }

    @Named("jumpTypeToDesc")
    default String jumpTypeToDesc(Integer jumpType) {
        if (jumpType == null) {
            return null;
        }
        for (com.jd.mallcoo.mp.common.enums.pqrtcode.JumpType type : com.jd.mallcoo.mp.common.enums.pqrtcode.JumpType.values()) {
            if (type.getCode() == jumpType) {
                return type.getDesc();
            }
        }
        return null;
    }

    @Named("messageTypeToDesc")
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

    @Named("cardTypeToDesc")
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

    @Named("stateToDesc")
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

    @Named("exportStatusToDesc")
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

    @Named("scanCodeStateToDesc")
    default String scanCodeStateToDesc(Integer scanCodeState) {
        if (scanCodeState == null) {
            return null;
        }
        for (com.jd.mallcoo.mp.common.enums.pqrtcode.ScanCodeState type : com.jd.mallcoo.mp.common.enums.pqrtcode.ScanCodeState.values()) {
            if (type.getCode() == scanCodeState) {
                return type.getDesc();
            }
        }
        return null;
    }

    @Named("receiveStateToDesc")
    default String receiveStateToDesc(Integer receiveState) {
        if (receiveState == null) {
            return null;
        }
        for (com.jd.mallcoo.mp.common.enums.pqrtcode.ReceiveState type : com.jd.mallcoo.mp.common.enums.pqrtcode.ReceiveState.values()) {
            if (type.getCode() == receiveState) {
                return type.getDesc();
            }
        }
        return null;
    }
}