package com.jd.mallcoo.cardvoucher.contract.dto.mp.sysfunction;

import lombok.Data;

import java.util.List;


@Data
public class SysfunctionResModel {
    //
// 摘要:
//     商场ID
    private long MallID;

    //
// 摘要:
//     系统功能资源ID
    private long ID;

    //
// 摘要:
//     系统功能的内容类型：自定义链接或系统功能sysfunc
    private int CmsType;

    //
// 摘要:
//     自定义链接
    private String Url;

    //
// 摘要:
//     最终所选的系统功能类型
    private int OptionType;

    //
// 摘要:
//     一级选项
    private Integer OptionLevel1;

    //
// 摘要:
//     二级选项
    private Integer OptionLevel2;

    //
// 摘要:
//     自定义分类ID(一级)
    private Long CategoryID;

    //
// 摘要:
//     自定义分类ID(二级)
    private Long SubCategoryID;

    //
// 摘要:
//     详情ID
    private Long RefID;

    //
// 摘要:
//     详情名称
    private String RefName;

    //
// 摘要:
//     系统功能类型(Type)为js事件时的具体事件：wxscan|微信扫一扫,scanIntegral|扫码积分，photoIntegral|拍照积分
    private Integer JsEvent;

    //
// 摘要:
//     小程序，仅当CmsType==Miniprogram时有效
    private SysfunctionResMiniprogram Miniprogram;

    //
// 摘要:
//     自定义链接
    private List<CustomizeUrl> CustomizeUrls;
}
