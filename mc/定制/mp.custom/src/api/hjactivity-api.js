import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_CustomV3

//查询荟聚活动配置列表
export function GetQueueActivityList(data) {
    return request({
        url: baseUrl + "/HJActivity/GetQueueActivityList",
        data,
    });
}
//查询荟聚活动配置
export function GetQueueActivityDetail(data) {
    return request({
        url: baseUrl + "/HJActivity/GetQueueActivityDetail",
        data,
    });
}
//更新荟聚活动配置
export function UpdateQueueActivity(data){
    return request({
        url: baseUrl + "/HJActivity/UpdateQueueActivity",
        data,
    });
}

//删除荟聚活动场次信息
export function DeleteSessionInfo(data){
    return request({
        url: baseUrl + "/HJActivity/DeleteSessionInfo",
        data,
    });
}


//更新荟聚活动场次库存
export function UpdateSessionQuota(data){
    return request({
        url: baseUrl + "/HJActivity/UpdateSessionQuota",
        data,
    });
}



//查询排队配置
export function GetQueueConfig(data){
    return request({
        url: baseUrl + "/HJActivity/GetQueueConfig",
        data,
    });
}
//更新排队配置
export function UpdateQueueConfig(data){
    return request({
        url: baseUrl + "/HJActivity/UpdateQueueConfig",
        data,
    });
}

//更新排队配置状态
export function ChangeQueueConfigStatus(data){
    return request({
        url: baseUrl + "/HJActivity/ChangeQueueConfigStatus",
        data,
    });
}


//查询排队列表
export function GetQueueList(data){
    return request({
        url:baseUrl+"/HJActivity/GetQueueList",
        data,
    })
}
//查询排队列表
export function GetQueueListV2(data){
    return request({
        url:baseUrl+"/HJActivity/GetQueueListV2",
        data,
    })
}

//查询排队Log
export function GetQueueLogs(data){
    return request({
        url:baseUrl+"/HJActivity/GetQueueLogs",
        data,
    })
}

//修改排队状态
export function ChangeQueueStatus(data){
    return request({
        url:baseUrl+"/HJActivity/ChangeQueueStatus",
        data,
    })
}
//线下取号
export function OfflineQueue(data){
    return request({
        url:baseUrl+"/HJActivity/OfflineQueue",
        data,
    })
}

//查询黑名单规则
export function GetBlacklistConfig(data){
    return request({
        url:baseUrl+"/HJActivity/GetBlacklistConfig",
        data,
    })
}

//更新黑名单规则
export function UpdateBlacklistConfig(data){
    return request({
        url:baseUrl+"/HJActivity/UpdateBlacklistConfig",
        data,
    })
}

//添加黑名单
export function AddBlacklist(data){
    return request({
        url:baseUrl+"/HJActivity/AddBlacklist",
        data,
    })
}

//移除黑名单
export function RemoveBlacklist(data){
    return request({
        url:baseUrl+"/HJActivity/RemoveBlacklist",
        data,
    })
}

//分页查询黑名单列表
export function GetBlacklistPage(data){
    return request({
        url:baseUrl+"/HJActivity/GetBlacklistPage",
        data,
    })
}

export function GetLogs(data){
    return request({
        url:baseUrl+"/HJActivity/GetLogs",
        data,
    })
}