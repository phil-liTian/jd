import { request } from "@/utils/request";
import config from "@/utils/config";

const baseUrl = config.customToolsApi

export function GetList(data) {
    return request({
        url: baseUrl + "/Service/GetMallList",
        data,
    });
}


// 项目日历列表
export function GetProjectList(data) {
    return request({
        url: baseUrl + "/Migrate/GetProjectList",
        data,
    });
}


// 项目列表
export function GetProjectRecordList(data) {
    return request({
        url: baseUrl + "/Migrate/GetProjectRecordList",
        data,
    });
}

// 修改项目状态
export function ChangeProjectStatus(data) {
    return request({
        url: baseUrl + "/Migrate/ChangeProjectStatus",
        data,
    });
}

// GET项目配置
export function GetProjectConfig(data) {
    return request({
        url: baseUrl + "/Migrate/GetProjectConfig",
        data,
    });
}

// 保存项目配置
export function UpdateProjectConfig(data) {
    return request({
        url: baseUrl + "/Migrate/UpdateProjectConfig",
        data,
    });
}

// 删除已上传数据源
export function DeleteTableByType(data) {
    return request({
        url: baseUrl + "/Migrate/DeleteTableByType",
        data,
    });
}

export function GetRawMemberNumber(data) {
    return request({
        url: baseUrl + "/Migrate/GetRawMemberNumber",
        data,
    });
}

export function GetRawPointNumber(data) {
    return request({
        url: baseUrl + "/Migrate/GetRawPointNumber",
        data,
    });
}

export function GetRawUpgradeNumber(data) {
    return request({
        url: baseUrl + "/Migrate/GetRawUpgradeNumber",
        data,
    });
}

// 获取会员映射字段信息
export function GetMemberMappingField(data) {
    return request({
        url: baseUrl + "/Migrate/GetMemberMappingField",
        data,
    });
}

// 获取会员表头信息
export function GetMemberExcelHeader(data) {
    return request({
        url: baseUrl + "/Migrate/GetMemberExcelHeader",
        data,
    });
}

// 更新会员表头信息
export function UpdateMemberMappingField(data) {
    return request({
        url: baseUrl + "/Migrate/UpdateMemberMappingField",
        data,
    });
}


// 获取积分映射字段信息
export function GetPointMappingField(data) {
    return request({
        url: baseUrl + "/Migrate/GetPointMappingField",
        data,
    });
}
// 获取积分表头信息
export function GetPointExcelHeader(data) {
    return request({
        url: baseUrl + "/Migrate/GetPointExcelHeader",
        data,
    });
}

// 更新积分映射字段信息
export function UpdatePointMappingField(data) {
    return request({
        url: baseUrl + "/Migrate/UpdatePointMappingField",
        data,
    });
}

// 获取映射表信息
export function GetProjectMappingModelList(data) {
    return request({
        url: baseUrl + "/Migrate/GetProjectMappingModelList",
        data,
    });
}

// 获取映射表 临时表 信息
export function GetProjectMappingTempModelList(data) {
    return request({
        url: baseUrl + "/Migrate/GetProjectMappingTempModelList",
        data,
    });
}

// 更新映射表 信息
export function SaveMappingField(data) {
    return request({
        url: baseUrl + "/Migrate/SaveMappingField",
        data,
    });
}

// 校验表数据
export function MallDataConversion(data) {
    return request({
        url: baseUrl + "/Migrate/MallDataConversion",
        data,
    });
}


// 导出数据
export function ExportData(data) {
    return request({
        url: baseUrl + "/Migrate/ExportData",
        data,
    });
}

// 导出异常数据
export function ExportErrorData(data) {
    return request({
        url: baseUrl + "/Migrate/ExportErrorData",
        data,
    });
}


// 查询已校验数据数量
export function GetMigrateNumber(data) {
    return request({
        url: baseUrl + "/Migrate/GetMigrateNumber",
        data,
    });
}

//NPOI 2.0
// 校验表数据
export function MemberDataConversionAgain(data) {
    return request({
        url: baseUrl + "/Migrate/MemberDataConversionAgain",
        data,
    });
}
export function PointDataConversionAgain(data) {
    return request({
        url: baseUrl + "/Migrate/PointDataConversionAgain",
        data,
    });
}

// 积分表和会员表 合法校验
export function PointDataValidityVerification(data) {
    return request({
        url: baseUrl + "/Migrate/PointDataValidityVerification",
        data,
    });
}
export function ImportTask(data) {
    return request({
        url: baseUrl + "/Migrate/ImportTask",
        data,
    });
}
export function GetImportTask(data) {
    return request({
        url: baseUrl + "/Migrate/GetImportTask",
        data,
    });
}
export function GetAgainRawMemberNumber(data) {
    return request({
        url: baseUrl + "/Migrate/GetAgainRawMemberNumber",
        data,
    });
}
export function GetAgainRawPointNumber(data) {
    return request({
        url: baseUrl + "/Migrate/GetAgainRawPointNumber",
        data,
    });
}
