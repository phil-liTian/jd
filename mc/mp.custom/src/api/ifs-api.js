import {
    request
} from "@/utils/request";
const baseUrl = process.env.VUE_APP_Custom
const baseUrlV3 = process.env.VUE_APP_CustomV3
export function MedalTypeList(data) {
    return request({
        url: baseUrl + "/IFSMedal/MedalTypeList",
        data,
    });
}
export function MedalTypeEdit(data) {
    return request({
        url: baseUrl + "/IFSMedal/MedalTypeEdit",
        data,
    });
}
export function ChangeStatus(data) {
    return request({
        url: baseUrl + "/IFSMedal/ChangeStatus",
        data,
    });
}
export function DropDown(data) {
    return request({
        url: baseUrl + "/IFSMedal/DropDown",
        data,
    });
}



export function StandardMedalIdList(data) {
    return request({
        url: baseUrl + "/IFSMedal/StandardMedalIdList",
        data,
    });
}
export function MedalChangeStatus(data) {
    return request({
        url: baseUrl + "/IFSMedal/MedalChangeStatus",
        data,
    });
}
export function MedalList(data) {
    return request({
        url: baseUrl + "/IFSMedal/MedalList",
        data,
    });
}
export function MedalDetail(data) {
    return request({
        url: baseUrl + "/IFSMedal/MedalDetail",
        data,
    });
}
export function DelMedal(data) {
    return request({
        url: baseUrl + "/IFSMedal/DelMedal",
        data,
    });
}
export function MedalEdit(data) {
    return request({
        url: baseUrl + "/IFSMedal/MedalEdit",
        data,
    });
}


export function IFSCompanyList(data) {
    return request({
        url: baseUrl + "/IFSOfficeClub/IFSCompanyList",
        data,
    });
}
export function IFSCompanyDetail(data) {
    return request({
        url: baseUrl + "/IFSOfficeClub/IFSCompanyDetail",
        data,
    });
}
export function SaveIFSCompany(data) {
    return request({
        url: baseUrl + "/IFSOfficeClub/SaveIFSCompany",
        data,
    });
}
export function DelIFSCompany(data) {
    return request({
        url: baseUrl + "/IFSOfficeClub/DelIFSCompany",
        data,
    });
}


export function IFSOfficeClubUserList(data) {
    return request({
        url: baseUrl + "/IFSOfficeClub/IFSOfficeClubUserList",
        data,
    });
}
export function IFSOfficeClubUserDetail(data) {
    return request({
        url: baseUrl + "/IFSOfficeClub/IFSOfficeClubUserDetail",
        data,
    });
}
export function Approval(data) {
    return request({
        url: baseUrl + "/IFSOfficeClub/Approval",
        data,
    });
}
export function ToVoid(data) {
    return request({
        url: baseUrl + "/IFSOfficeClub/ToVoid",
        data,
    });
}
export function BatchToVoid(data) {
    return request({
        url: baseUrl + "/IFSOfficeClub/BatchToVoid",
        data,
    });
}
export function SaveCouponOfficeClub(data) {
    return request({
        url: baseUrl + "/IFSOfficeClub/SaveCouponOfficeClub",
        data,
    });
}
export function CouponConfig(data) {
    return request({
        url: baseUrl + "/IFSOfficeClub/CouponConfig",
        data,
    });
}
export function IFSOfficeClubUserListExport(data) {
    return request({
        url: baseUrl + "/IFSOfficeClub/IFSOfficeClubUserListExport",
        data,
    });
}

/**小程序首页 开始*/

export function HomePage(data) {
    return request({
        url: baseUrl + "/IFSHomePage/HomePage",
        data,
    });
}


export function EditFocusPhoto(data) {
    return request({
        url: baseUrl + "/IFSHomePage/EditFocusPhoto",
        data,
    });
}

export function Rotation(data) {
    return request({
        url: baseUrl + "/IFSHomePage/Rotation",
        data,
    });
}

export function SortFoucsPhoto(data) {
    return request({
        url: baseUrl + "/IFSHomePage/SortFoucsPhoto",
        data,
    });
}
export function DeleteFoucsPhoto(data) {
    return request({
        url: baseUrl + "/IFSHomePage/DeleteFoucsPhoto",
        data,
    });
}

export function EditTopicActivity(data) {
    return request({
        url: baseUrl + "/IFSHomePage/EditTopicActivity",
        data,
    });
}

export function EditIGO(data) {
    return request({
        url: baseUrl + "/IFSHomePage/EditIGO",
        data,
    });
}


export function EditGift(data) {
    return request({
        url: baseUrl + "/IFSHomePage/EditGift",
        data,
    });
}

export function SortItem(data) {
    return request({
        url: baseUrl + "/IFSHomePage/SortItem",
        data,
    });
}
export function DeleteItem(data) {
    return request({
        url: baseUrl + "/IFSHomePage/DeleteItem",
        data,
    });
}

export function EditShop(data) {
    return request({
        url: baseUrl + "/IFSHomePage/EditShop",
        data,
    });
}

export function EditHui(data) {
    return request({
        url: baseUrl + "/IFSHomePage/EditHui",
        data,
    });
}

/**小程序首页 结束*/

export let dorequest = x => {
    return request({
        url: baseUrlV3 + "/IFS/" + x.method,
        data: x.data,
    })
}

export function getManzengRuleList(data) {
    return request({
        url: baseUrlV3 + "/IFS/getManzengRuleList",
        data,
    });
}

export function saveManzengRule(data) {
    return request({
        url: baseUrlV3 + "/IFS/saveManzengRule",
        data,
    });
}

export function delManzengRule(data) {
    return request({
        url: baseUrlV3 + "/IFS/delManzengRule",
        data,
    });
}


export function babyList(data) {
    return request({
        url: baseUrlV3 + "/IFS/babyList",
        data,
    });
}

export function getMedalDiscountRuleList(data) {
    return request({
        url: baseUrlV3 + "/IFS/GetMedalDiscountRuleList",
        data,
    });
}

export function updateMedalDiscountRule(data) {
    return request({
        url: baseUrlV3 + "/IFS/UpdateMedalDiscountRule",
        data,
    });
}

export function getActivityList(data) {
    return request({
        url: baseUrlV3 + "/IFS/GetActivityList",
        data,
    });
}

export function getGiftList(data) {
    return request({
        url: baseUrlV3 + "/IFS/GetGiftList",
        data,
    });
}

export function updateMedalDiscountRuleStatus(data){
    return request({
        url: baseUrlV3 + "/IFS/UpdateMedalDiscountRuleStatus",
        data,
    });
}

export function getMedalDiscountRule(data){
    return request({
        url: baseUrlV3 + "/IFS/GetMedalDiscountRule",
        data,
    });
}

export function getMedalDiscountOrderList(data)
{
    return request({
        url: baseUrlV3 + "/IFS/GetMedalDiscountOrderList",
        data,
    });
}

export function getUser(data)
{
    return request({
        url: baseUrlV3 + "/IFS/User/GetUser",
        data,
    });
}
export function updateUser(data){
    return request({
        url: baseUrlV3 + "/IFS/User/UpdateUser",
        data,
    });
}

export function getConsumeBonus(data){
    return request({
        url: baseUrlV3 + "/IFS/GetConsumeBonus",
        data,
    });
}

export function getRefundConsumeBonus(data){
    return request({
        url: baseUrlV3 + "/IFS/GetRefundConsumeBonus",
        data,
    });
}






