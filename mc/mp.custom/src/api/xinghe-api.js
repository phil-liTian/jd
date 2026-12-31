import { requestV2 } from "@/utils/request";
const baseUrlv3 = process.env.VUE_APP_CustomV3

export function getUsualProblemList(data) {
    return requestV2({
        url: baseUrlv3 + "/XingHe/GetUsualProblemList",
        data,
    });
}

export function updateUsualProblem(data) {
    return requestV2({
        url: baseUrlv3 + "/XingHe/UpdateUsualProblem",
        data,
    });
}

export function updateUsualProblemStatus(data){
    return requestV2({
        url: baseUrlv3 + "/XingHe/UpdateUsualProblemStatus",
        data,
    });
}


export function updateHomePageConfig(data){
    return requestV2({
        url: baseUrlv3 + "/XingHe/UpdateHomePageConfig",
        data,
    });
}


export function getHomePageConfig(data){
    return requestV2({
        url: baseUrlv3 + "/XingHe/GetHomePageConfig",
        data,
    });
}

export function getUsualProblemScoreRecordList(data){
    return requestV2({
        url: baseUrlv3 + "/XingHe/GetUsualProblemScoreRecordList",
        data,
    });
}

export function getBillboardList(data){
    return requestV2({
        url: baseUrlv3 + "/XingHe/GetBillboardList",
        data,
    });
}

export function updateBillboard(data){
    return requestV2({
        url: baseUrlv3 + "/XingHe/UpdateBillboard",
        data,
    });
}

export function updateBillboardStatus(data){
    return requestV2({
        url: baseUrlv3 + "/XingHe/UpdateBillboardStatus",
        data,
    });
}

export function getBillboardDetailsPageList(data){
    return requestV2({
        url: baseUrlv3 + "/XingHe/GetBillboardDetailsPageList",
        data,
    });
}

export function updateBillboardDetails(data){
    return requestV2({
        url: baseUrlv3 + "/XingHe/updateBillboardDetails",
        data,
    });
}

export function updateBillboardDetailsStatus(data){
    return requestV2({
        url: baseUrlv3 + "/XingHe/UpdateBillboardDetailsStatus",
        data,
    });
}

//客户经理通知列表
export function getAMNotifySettingList(data){
    return requestV2({
        url:baseUrlv3 +"/Message/getAMNotifySettingList",
        data,
    })
}

//修改客户经理状态
export function changeAMNotifySettingStatus(data){
    return requestV2({
        url:baseUrlv3 +"/Message/changeAMNotifySettingStatus",
        data,
    })
}

//查询客服经理
export function getAccountManagers(data){
    return requestV2({
        url:baseUrlv3+'/Message/getAccountManagers',
        data,
    })
}

//查询企微账号
export function getWeComAccounts(data){
    return requestV2({
        url:baseUrlv3+'/Message/getWeComAccounts',
        data
    })
}

//客户经理通知 页面初始化数据
export function getInitSettingData(data){
    return requestV2({
        url:baseUrlv3+'/Message/getInitSettingData',
        data
    })
}

//查询客户经理通知
export function getAMNotifySetting(data){
    return requestV2({
        url:baseUrlv3+'/Message/getAMNotifySetting',
        data
    })
}

//新增、修改客户经理通知
export function postAMNotifySetting(data){
    return requestV2({
        url:baseUrlv3+'/Message/postAMNotifySetting',
        data
    })
}

//客户经理通知记录
export function getNotifyRecordList(data){
    return requestV2({
        url:baseUrlv3+'/Message/getNotifyRecordList',
        data
    })
}


export function getBindCarList(data){
    return requestV2({
        url:baseUrlv3+'/XingHe/GetBindCarList',
        data
    })
}


export function unBindCar(data){
    return requestV2({
        url:baseUrlv3+'/XingHe/UnBindCar',
        data
    })
}


export function getBindCarSetting(data){
    return requestV2({
        url:baseUrlv3+'/XingHe/GetBindCarSetting',
        data
    })
}

export function updateBindCarSetting(data){
    return requestV2({
        url:baseUrlv3+'/XingHe/UpdateBindCarSetting',
        data
    })
}

export function bindCar(data){
    return requestV2({
        url:baseUrlv3+'/XingHe/BindCar',
        data
    })
}

export function getPreUpgradeBlackCardRecordList(data){
    return requestV2({
        url:baseUrlv3+'/XingHe/GetPreUpgradeBlackCardRecordList',
        data
    })
}

export function updatePreUpgradeBlackCardRecordStatus(data){
    return requestV2({
        url:baseUrlv3+'/XingHe/UpdatePreUpgradeBlackCardRecordStatus',
        data
    })
}