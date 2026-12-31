package com.jd.mallcoo.crm.pojo.json;

import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableName;
import com.baomidou.mybatisplus.extension.handlers.JacksonTypeHandler;

import java.math.BigDecimal;
import java.util.List;

/**
 * 商场业态集合
 * @author gelian
 * @date 2020/9/10 19:27
 */
public class BarShopMallCategory {
    /**
     * 商场倍率
     */
    private BigDecimal multiple;

    /**
     * 业态或者商场ID
     */
    private List<Long> iDList;

    public BigDecimal getMultiple() {
        return multiple;
    }

    public void setMultiple(BigDecimal multiple) {
        this.multiple = multiple;
    }

    public List<Long> getiDList() {
        return iDList;
    }

    public void setiDList(List<Long> iDList) {
        this.iDList = iDList;
    }
}
