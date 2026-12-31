package com.jd.mallcoo.cardvoucher.contract.dto.mp;

import com.jd.mallcoo.cardvoucher.contract.entity.MallCommercialType;
import lombok.Data;

import java.util.List;

@Data
public class ContractShop {

    private long ID;
    private String name;
    private String logo;
    private long typeID;
    private MallCommercialType mct;
    private Boolean hasPasswordForVerify;
    private List<?> funModuleList;
}
