import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_CustomV3

export function getReserveParkingSpaceConfig(data) {
    return request({
        url: baseUrl + "/ZHongHuan/ReserveParkingSpace/GetConfig",
        data,
    });
}


export function updateReserveParkingSpaceConfig(data) {
    return request({
        url: baseUrl + "/ZHongHuan/ReserveParkingSpace/UpdateConfig",
        data,
    });
}

export function getOrderPageList(data){
 return request({
        url: baseUrl + "/ZHongHuan/ReserveParkingSpace/GetOrderPageList",
        data,
    });
}

export function getReserveOrderLogs(data){
 return request({
        url: baseUrl + "/ZHongHuan/ReserveParkingSpace/GetReserveOrderLogs",
        data,
    });
}