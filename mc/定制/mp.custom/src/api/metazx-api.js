import { requestV2 } from "@/utils/request";
const baseUrlv3 = process.env.VUE_APP_CustomV3


export function getPageList(data) {
    return requestV2({
        url: baseUrlv3 + "/MetaZX/GetPageList",
        data,
    });
}
export function updateMember(data) {
    return requestV2({
        url: baseUrlv3 + "/MetaZX/UpdateMember",
        data,
    });
}