import { request } from "@/utils/request";
import config from "@/utils/config";

const baseUrl = config.customToolsApi

//接口重试
export function InterfaceRetry(data) {
    return request({
        url: baseUrl + "/MallCardInterFace/InterfaceRetry",
        data,
    });
}

//查询日志
export function GetMallCardInterFaceList(data) {
    return request({
        url: baseUrl + "/MallCardInterFace/GetMallCardInterFaceList",
        data,
    });
}

//还原接口地址修改
export function ReductionHttpConfig(data) {
    return request({
        url: baseUrl + "/HttpMessage/ReductionHttpConfig",
        data,
    });
}

//获取修改记录
export function GetHttpConfigModifyLogList(data) {
    return request({
        url: baseUrl + "/HttpMessage/GetHttpConfigModifyLogList",
        data,
    });
}

//修改接口地址
export function UpdateHttpConfig(data) {
    return request({
        url: baseUrl + "/HttpMessage/UpdateHttpConfig",
        data,
    });
}

//获取接口地址列表
export function GetHttpConfigList(data) {
    return request({
        url: baseUrl + "/HttpMessage/GetHttpConfigList",
        data,
    });
}

//获取接口配置列表
export function GetHttpMessageList(data) {
    return request({
        url: baseUrl + "/HttpMessage/GetHttpMessageList",
        data,
    });
}

//接口名称
export function GetMethodName(data) {
    return request({
        url: baseUrl + "/InterfaceTemplate/GetMethodName",
        data,
    });
}

//请求类型
export function GetHttpMethodType(data) {
    return request({
        url: baseUrl + "/InterfaceTemplate/GetHttpMethodType",
        data,
    });
}
//克隆接口配置
export function CloneInterfaceTemplate(data) {
    return request({
        url: baseUrl + "/InterfaceTemplate/CloneInterfaceTemplate",
        data,
    });
}
//修改接口状态
export function ChangeInterface(data) {
    return request({
        url: baseUrl + "/InterfaceTemplate/ChangeInterface",
        data,
    });
}
//接口列表
export function InterfaceList(data) {
    return request({
        url: baseUrl + "/InterfaceTemplate/GetInterfaceTemplates",
        data,
    });
}

// 批量设置接口模板
export function SetInterfaceTemplate(data) {
    return request({
        url: baseUrl + "/InterfaceTemplate/SetInterfaceTemplate",
        data,
    });
}

//添加
export function SaveOrUpdateInterface(data) {
    return request({
        url: baseUrl + "/InterfaceTemplate/SaveOrUpdate",
        data
    });
}
//查询详情
export function GetInterface(data) {
    return request({
        url: baseUrl + "/InterfaceTemplate/GetInterfaceTemplate",
        data
    });
}

export function GetInterfaceTemplateByParam(data) {
    return request({
        url: baseUrl + "/InterfaceTemplate/GetInterfaceTemplateByParam",
        data
    });
}


export function GetProviderDetail(data) {
    return request({
        url: baseUrl + "/ServiceProvider/GetProvider",
        data,
    });
}

// 服务商列表
export function ProviderList(data) {
    return request({
        url: baseUrl + "/ServiceProvider/GetProviderList",
        data,
    });
}

// 业务模块列表
export function GetBusinessList(data) {
    return request({
        url: baseUrl + "/ServiceProvider/GetBusinessList",
        data,
    });
}

// 服务商列表
export function GetLittleProviderList(data) {
    return request({
        url: baseUrl + "/ServiceProvider/GetLittleProviderList",
        data,
    });
}

// 获取服务版本
export function GetServiceVersionList(data) {
    return request({
        url: baseUrl + "/ServiceProvider/GetServiceVersionList",
        data,
    });
}



// 保存服务商
export function SaveOrUpdate(data) {
    return request({
        url: baseUrl + "/ServiceProvider/SaveOrUpdate",
        data,
    });
}

// 获取服务商详情
export function GetServiceProvider(data) {
    return request({
        url: baseUrl + "/ServiceProvider/GetServiceProvider",
        data,
    });
}

// 修改服务商状态
export function ChangeProviderStatus(data) {
    return request({
        url: baseUrl + "/ServiceProvider/ChangeProviderStatus",
        data,
    });
}

// 模拟调用
export function InvokeMethod(data) {
    return request({
        url: baseUrl + "/ServiceProvider/InvokeMethod",
        data,
    });
}

// 已开通项目列表
export function MallOpenServiceList(data) {
    return request({
        url: baseUrl + "/MallOpenService/GetMallOpenServiceList",
        data,
    });
}

// 项目开通服务
export function MallOpenServiceSaveOrUpdate(data) {
    return request({
        url: baseUrl + "/MallOpenService/SaveOrUpdate",
        data,
    });
}

// 修改项目服务状态
export function ChangeMallServiceStatus(data) {
    return request({
        url: baseUrl + "/MallOpenService/ChangeMallServiceStatus",
        data,
    });
}

// 获取服务商参数
export function GetServiceProviderFixedParamList(data) {
    return request({
        url: baseUrl + "/ServiceProvider/GetServiceProviderFixedParamList",
        data,
    });
}

export function GetMallOpenServiceByID(data) {
    return request({
        url: baseUrl + "/MallOpenService/GetMallOpenServiceByID",
        data,
    });
}

export function RefreshServiceProvider() {
    return request({
        url: baseUrl + "/ServiceProvider/RefreshServiceProvider",
        data:{}
    });
}





