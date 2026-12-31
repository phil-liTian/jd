package com.jd.mallcoo.mp.host.mp.vo;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

/**
 * 商户Excel导出VO
 * 对应C#: Shop实体的Excel导出字段映射
 */
@Data
public class ShopExcelVO {
    
    @ExcelProperty("ID")
    private Long id;
    
    @ExcelProperty("商户类型")
    private String shopType;
    
    @ExcelProperty("商户名称")
    private String name;
    
    @ExcelProperty("商户别名")
    private String secondaryName;
    
    // 导出表格暂不生成所在街区列
    // @ExcelProperty("所在街区")
    // private String blockName;
    
    // 地图楼层功能暂停：导出表格不再生成楼层铺位号列
    // @ExcelProperty("楼层铺位号")
    // private String floorDoorNo;
    
    @ExcelProperty("商户一级业态")
    private String commercialTypeName;
    
    @ExcelProperty("商户二级业态")
    private String subCommercialTypeName;
    
    @ExcelProperty("人均消费")
    private Double perCost;
    
    @ExcelProperty("联系电话")
    private String telphoneList;
    
    @ExcelProperty("卡优惠")
    private String promotionInfo;
    
    @ExcelProperty("卡优惠结束时间")
    private String promotionEndTime;
    
    @ExcelProperty("营业状态")
    private String opStatus;
    
    @ExcelProperty("营业时间")
    private String businessHours;
    
    @ExcelProperty("简介")
    private String desc;
    
    @ExcelProperty("自定义编号")
    private String shopCode;
    
    @ExcelProperty("地址")
    private String address;
    
    @ExcelProperty("快速查询号")
    private String searchNum;
    
    @ExcelProperty("核销口令")
    private String passwordForVerify;
    
    @ExcelProperty("营业面积")
    private Double area;
    
    @ExcelProperty("标签")
    private String tagList;
    
    @ExcelProperty("角标")
    private String corner;
    
    @ExcelProperty("角标颜色")
    private String conerColor;
    
    @ExcelProperty("点赞数")
    private Integer praiseSum;
    
    @ExcelProperty("排序权重")
    private Integer rank;
    
    @ExcelProperty("名称拼音")
    private String pinYin;
    
    @ExcelProperty("评论数")
    private Integer commentCount;
    
    @ExcelProperty("关键信息状况")
    private String tip;
    
    @ExcelProperty("主数据系统ID")
    private String mainID;
    
    @ExcelProperty("展示状态")
    private String shelfOff;
}
