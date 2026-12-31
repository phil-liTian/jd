import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_Custom
const baseUrlv3 = process.env.VUE_APP_CustomV3
export function getCompanyPageListApi(data) {
    return request({
        url: baseUrl + "/yidigang/GetCompanyPageList",
        data,
    });
}
export function getEmployeePageListApi(data) {
    return request({
        url: baseUrl + "/yidigang/GetEmployeePageList",
        data,
    });
}
export function getAuditPageListApi(data) {
    return request({
        url: baseUrl + "/yidigang/GetAuditPageList",
        data,
    });
}

export function companyEditApi(data) {
    return request({
        url: baseUrl + "/yidigang/CompanyEdit",
        data,
    });
}
//

export function changeCompanyStatusApi(data) {
    return request({
        url: baseUrl + "/yidigang/changeCompanyStatus",
        data,
    });
}
//
export function getCompaniesApi(data) {
    return request({
        url: baseUrl + "/yidigang/GetCompanies",
        data,
    });
}
export function employeeEditApi(data) {
    return request({
        url: baseUrl + "/yidigang/EmployeeEdit",
        data,
    });
}
//

export function changeEmployeeStatusApi(data) {
    return request({
        url: baseUrl + "/yidigang/changeEmployeeStatus",
        data,
    });
}
//ReasonEdit
export function reasonEditApi(data) {
    return request({
        url: baseUrl + "/yidigang/ReasonEdit",
        data,
    });
}
//getReasonsApi
export function getReasonsApi(data) {
    return request({
        url: baseUrl + "/yidigang/getReasons",
        data,
    });
}
//changeAuditStatusApi
export function changeAuditStatusApi(data) {
    return request({
        url: baseUrl + "/yidigang/changeAuditStatus",
        data,
    });
}

export function companyExportApi(data) {
    return request({
        url: baseUrl + '/yidigang/companyExport',
        method: 'post',
        data,
        responseType: 'blob'
    })
}
export function employeeExportApi(data) {
    return request({
        url: baseUrl + '/yidigang/employeeExport',
        method: 'post',
        data,
        responseType: 'blob'
    })
}
export function auditExportApi(data) {
    return request({
        url: baseUrl + '/yidigang/auditExport',
        method: 'post',
        data,
        responseType: 'blob'
    })
}
//batchOpApi
export function batchOpApi(data) {
    return request({
        url: baseUrl + '/yidigang/batchOp',
        method: 'post',
        data,
    })
}
//


export function getReasonPageListApi(data) {
    return request({
        url: baseUrl + '/yidigang/getReasonPageList',
        method: 'post',
        data,
    })
}

export function saveGlobalConfig(data) {
    return request({
        url: baseUrlv3 + '/YiDiGangMp/saveGlobalConfig',
        method: 'post',
        data,
    })
}

export function qryGlobalConfig(data) {
    return request({
        url: baseUrlv3 + '/YiDiGangMp/qryGlobalConfig',
        method: 'post',
        data,
    })
}

export function qryMonthCarUserPage(data) {
    return request({
        url: baseUrlv3 + '/YiDiGangMp/qryMonthCarUserPage',
        method: 'post',
        data,
    })
}

export function updateMonthCarUser(data) {
    return request({
        url: baseUrlv3 + '/YiDiGangMp/updateMonthCarUser',
        method: 'post',
        data,
    })
}

export function qryMonthCarUserDetial(data) {
    return request({
        url: baseUrlv3 + '/YiDiGangMp/qryMonthCarUserDetial',
        method: 'post',
        data,
    })
}

export function qryMonthCarInfoPage(data) {
    return request({
        url: baseUrlv3 + '/YiDiGangMp/qryMonthCarInfoPage',
        method: 'post',
        data,
    })
}

export function qryPayOrderInfoPage(data) {
    return request({
        url: baseUrlv3 + '/YiDiGangMp/qryPayOrderInfoPage',
        method: 'post',
        data,
    })
}

export function qryInvoicingConfig(data) {
    return request({
        url: baseUrlv3 + '/YiDiGangMp/qryInvoicingConfig',
        method: 'post',
        data,
    })
}

export function saveInvoicingConfig(data) {
    return request({
        url: baseUrlv3 + '/YiDiGangMp/saveInvoicingConfig',
        method: 'post',
        data,
    })
}


export function getWhiteList(data) {
    return request({
        url: baseUrlv3 + '/YiDiGangMp/getWhiteList',
        method: 'post',
        data,
    })
}

export function saveWhiteUser(data) {
    return request({
        url: baseUrlv3 + '/YiDiGangMp/saveWhiteUser',
        method: 'post',
        data,
    })
}

export function delWhiteUser(data) {
    return request({
        url: baseUrlv3 + '/YiDiGangMp/delWhiteUser',
        method: 'post',
        data,
    })
}
export function changeWhiteUserStauts(data) {
    return request({
        url: baseUrlv3 + '/YiDiGangMp/changeWhiteUserStauts',
        method: 'post',
        data,
    })
}

export function queryUsergroup(data) {
    return request({
        url: baseUrlv3 + '/YiDiGangMp/queryUsergroup',
        method: 'post',
        data,
    })
}
export function getydgCompanys(data) {
    return request({
        url: baseUrlv3 + '/YiDiGangMp/getydgCompanys',
        method: 'post',
        data,
    })
}
export function getYDGUserTypes(data) {
    return request({
        url: baseUrlv3 + '/YiDiGangMp/getYDGUserTypes',
        method: 'post',
        data,
    })
}
export function saveYDGUserType(data) {
    return request({
        url: baseUrlv3 + '/YiDiGangMp/saveYDGUserType',
        method: 'post',
        data,
    })
}
export function changeYDGUserTypeStatus(data) {
    return request({
        url: baseUrlv3 + '/YiDiGangMp/changeYDGUserTypeStatus',
        method: 'post',
        data,
    })
}

export function changeOrderTime(data) {
    return request({
        url: baseUrlv3 + '/YiDiGangMp/changeOrderTime',
        method: 'post',
        data,
    })
}





//绿意值任务
export function SaveGlobalGreenValue(data) {
    return request({
        url: baseUrlv3 + "/YiDiGangMp/SaveGlobalGreenValue",
        data,
    });
}

export function getGlobalGreenValue(data) {
    return request({
        url: baseUrlv3 + "/YiDiGangMp/getGlobalGreenValue",
        data,
    });
}
export function greenTasks(data) {
    return request({
        url: baseUrlv3 + "/YiDiGangMp/greenTasks",
        data,
    });
}
export function getGreenTask(data) {
    return request({
        url: baseUrlv3 + "/YiDiGangMp/getGreenTask",
        data,
    });
}

export function saveGreenTask(data) {
    return request({
        url: baseUrlv3 + "/YiDiGangMp/saveGreenTask",
        data,
    });
}
export function changeStatus(data) {
    return request({
        url: baseUrlv3 + "/YiDiGangMp/changeStatus",
        data,
    });
}
export function getGreenValueRecord(data) {
    return request({
        url: baseUrlv3 + "/YiDiGangMp/getGreenValueRecord",
        data,
    });
}
export function getUserGreenValue(data) {
    return request({
        url: baseUrlv3 + "/YiDiGangMp/getUserGreenValue",
        data,
    });
}
export function getUserTaskRecord(data) {
    return request({
        url: baseUrlv3 + "/YiDiGangMp/getUserTaskRecord",
        data,
    });
}



