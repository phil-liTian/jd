package com.jd.mallcoo.cardvoucher.contract.dto.mp.sysfunction;

import lombok.Data;

@Data
public class CustomizeUrl {
    private int CustomUrlType;

    private String AppID ;

    private String Path ;

    private String ExtraData ;
  
}
