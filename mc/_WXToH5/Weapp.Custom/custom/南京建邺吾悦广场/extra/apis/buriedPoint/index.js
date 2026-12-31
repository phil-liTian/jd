const uris = {
    addPvUv: 'api/customv2/jywy/AddPvUv',
};
export const addPvUv = function (domain, data, header) {
    wx.request({
        url: domain + uris.addPvUv,
        data,
        method: 'POST',
        header,
    });
};
