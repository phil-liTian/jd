package com.jd.mallcoo.custom.mpcore.client.cmx.dto;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 11:18
 * @desc : 文件描述
 */
public class AccountManagerRelatedCustomersDto extends ManagerItemDto{
    private List<CustomerDto> Items;

    public List<CustomerDto> getItems() {
        return Items;
    }

    public void setItems(List<CustomerDto> items) {
        Items = items;
    }
}
