package com.jd.mallcoo.mp.pojo.entity.shop;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 商家银行信息
 */
@Data
@Document(collection = "ShopBankInfo")
public class ShopBankInfo implements IAutoIncr<Long> {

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
     * 账户类型
     */
    @Field("BankAccountType")
    private Integer bankAccountType;

    /**
     * 开户银行
     */
    @Field("AccountBank")
    private Integer accountBank;

    /**
     * 开户名称
     */
    @Field("AccountName")
    private String accountName;

    /**
     * 开户银行省市编码
     */
    @Field("BankAddressCode")
    private String bankAddressCode;

    /**
     * 开户银行联行号
     */
    @Field("BankBranchId")
    private String bankBranchId;

    /**
     * 开户银行全称
     */
    @Field("BankName")
    private String bankName;

    /**
     * 开户银行类型
     */
    @Field("BankInfoType")
    private Integer bankInfoType;

    /**
     * 银行帐号
     */
    @Field("AccountNumber")
    private String accountNumber;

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