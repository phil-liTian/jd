import { request } from "@/utils/request";

export function saveSysPermission(data) {
    return request({
        url: "/syspermission/save",
        method: "post",
        data: data,
    });
}

export function getSysPermissionById(id) {
    return request({
        url: "/syspermission/getById?id=" + id,
        method: "post",
    });
}

export function getSysPermissionByMenuId(menuId) {
    return request({
        url: "/syspermission/getById?menuId=" + menuId,
        method: "post",
    });
}

export function deleteSysPermissionById(id) {
    return request({
        url: "/syspermission/deleteById?id=" + id,
        method: "post",
    });
}

export function deleteSysPermissionByMenuId(menuId) {
    return request({
        url: "/syspermission/deleteByMenuId?menuId=" + menuId,
        method: "post",
    });
}

export function saveSysPermissionConfig(data) {
    return request({
        url: "/syspermission/config/save",
        method: "post",
        data: data,
    });

}

export function getSysPermissionConfigById(id) {
    return request({
        url: "/syspermission/config/getById?id=" + id,
        method: "post",
    });

}

export function getSysPermissionConfigList(data) {
    return request({
        url: "/syspermission/config/getpage",
        method: "post",
        data: data,
    });

}

