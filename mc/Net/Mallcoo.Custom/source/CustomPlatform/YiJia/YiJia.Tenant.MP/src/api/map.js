import request from '@/utils/request'

//
export function getsvg(mallId, floorId, blockId) {
    return request({
        url: '/mall/GetFloorPlanSVG',
        data: { mallId: mallId, floorID: floorId, blockID: blockId }
    })
}

export function getmallinfo(mallId, floorId, blockId) {
    return request({
        url: '/mall/GetFloorPlanMapInfo',
        data: { mallId: mallId, floorID: floorId, blockID: blockId }
    })
}