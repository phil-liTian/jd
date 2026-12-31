/*
按照一定规则匹配分解商户电话
*/

//打电话时候的电话号码
function GetShopPhone_Call(phone) {
    var p = GetShopPhone_Show(phone);
    p = p.replace(new RegExp("-", 'gm'), "").replace(new RegExp("转", 'gm'), ",");
    return p;
}

//展示时候的电话号码
function GetShopPhone_Show(phone) {
    if (phone && phone.length > 0) {
        var phone1 = phone.replace(new RegExp("-", 'gm'), "");
        switch (phone.length - phone1.length) {
            case 0:
                return phone;
                break;
            case 1:
                /*
                分两种情况处理
                1. 主叫-分机号格式
                2. 区号-主叫格式
                注：区分规则为：按照“-”区分成两段，段1长度 > 段2长度，则为格式1，否则为格式2
                */
                var phoneArray = phone.split('-');
                if (phoneArray[0].length > phoneArray[1].length) {
                    phone = phoneArray[0] + "转" + phoneArray[1];
                }
                else { } //区号-主叫格式无需特殊处理
                return phone;
                break;
            case 2:
                var phoneArray = phone.split('-');
                phone = phoneArray[0] + "-" + phoneArray[1] + "转" + phoneArray[2];
                return phone;
                break;
        }
    }
    else {
        return phone;
    }
}