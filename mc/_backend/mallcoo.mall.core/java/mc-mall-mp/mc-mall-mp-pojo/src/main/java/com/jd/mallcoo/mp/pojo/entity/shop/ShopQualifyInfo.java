package com.jd.mallcoo.mp.pojo.entity.shop;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 商户资质信息实体
 */
@Data
@Document(collection = "ShopQualifyInfo")
public class ShopQualifyInfo implements IAutoIncr<Long> {

    /**
     * 编号
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 商家ID
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 主体类型
     */
    @Field("OrganizationType")
    private Integer organizationType;

    /**
     * 证件注册号
     */
    @Field("BusinessLicenseNumber")
    private String businessLicenseNumber;

    /**
     * 商户名称
     */
    @Field("MerchantName")
    private String merchantName;

    /**
     * 经营者/法定代表人姓名
     */
    @Field("LegalPerson")
    private String legalPerson;

    /**
     * 注册地址
     */
    @Field("CompanyAddress")
    private String companyAddress;

    /**
     * 营业期限类型
     */
    @Field("BusinessTimeType")
    private Integer businessTimeType;

    /**
     * 证件期有效开始时间
     */
    @Field("BusinessBeginTime")
    private LocalDateTime businessBeginTime;

    /**
     * 证件期有效结束时间
     */
    @Field("BusinessEndTime")
    private LocalDateTime businessEndTime;

    /**
     * 证件扫描件
     */
    @Field("BusinessLicenseCopy")
    private String businessLicenseCopy;

    /**
     * 营业执照登记图片
     */
    @Field("BusinessLicensePicture")
    private String businessLicensePicture;

    /**
     * 组织机构代码
     */
    @Field("OrganizatioNumber")
    private String organizatioNumber;

    /**
     * 组织机构代码有效期限类型
     */
    @Field("OrganizationTimeType")
    private Integer organizationTimeType;

    /**
     * 组织机构代码有效开始时间
     */
    @Field("OrganizationBeginTime")
    private LocalDateTime organizationBeginTime;

    /**
     * 组织机构代码有效结束时间
     */
    @Field("OrganizationEndTime")
    private LocalDateTime organizationEndTime;

    /**
     * 组织机构代码证照片
     */
    @Field("OrganizationCopy")
    private String organizationCopy;

    /**
     * 组织机构代码证照片地址
     */
    @Field("OrganizationPicture")
    private String organizationPicture;

    /**
     * 经营者/法人证件类型
     */
    @Field("IDDocType")
    private Integer idDocType;

    /**
     * 身份证姓名
     */
    @Field("IDCardName")
    private String idCardName;

    /**
     * 身份证号码
     */
    @Field("IDCardNumber")
    private String idCardNumber;

    /**
     * 身份证有效期限类型
     */
    @Field("IDCardTimeType")
    private Integer idCardTimeType;

    /**
     * 身份证有效开始时间
     */
    @Field("IDCardBeginTime")
    private LocalDateTime idCardBeginTime;

    /**
     * 身份证有效结束时间
     */
    @Field("IDCardEndTime")
    private LocalDateTime idCardEndTime;

    /**
     * 身份证人像面照片
     */
    @Field("IDCardCopy")
    private String idCardCopy;

    /**
     * 身份证人像面照片地址
     */
    @Field("IDCardPicture")
    private String idCardPicture;

    /**
     * 身份证国徽面照片
     */
    @Field("IDCardNational")
    private String idCardNational;

    /**
     * 身份证国徽面照片地址
     */
    @Field("IDCardNationalPicture")
    private String idCardNationalPicture;

    /**
     * 证件姓名
     */
    @Field("IDDocName")
    private String idDocName;

    /**
     * 证件号码
     */
    @Field("IDDocNumber")
    private String idDocNumber;

    /**
     * 证件结束日期类型
     */
    @Field("DocPeriodType")
    private Integer docPeriodType;

    /**
     * 证件结束日期
     */
    @Field("DocPeriodEnd")
    private LocalDateTime docPeriodEnd;

    /**
     * 证件照片
     */
    @Field("IDDocCopy")
    private String idDocCopy;

    /**
     * 证件照片本地地址
     */
    @Field("IDDocCopyPicture")
    private String idDocCopyPicture;

    /**
     * 记录状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 创建人ID
     */
    @Field("CreateID")
    private Long createID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdateID")
    private Long updateID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;
}