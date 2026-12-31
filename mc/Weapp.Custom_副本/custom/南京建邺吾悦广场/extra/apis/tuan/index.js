import instance from '../instance';
const uris = {
    getTuanList: 'api/tuan/Tuan/List',
    getCollageProducts: 'api/customv2/jywy/CollageProducts',
};
export const getTuanList = function (type = 0, data) {
    if (type === 1) {
        const wyData = {
            MallId: data.MallId,
            PageSize: data.Count,
            PageNum: data.PageIndex,
        };
        return instance(uris.getCollageProducts, wyData, true);
    }
    return instance(uris.getTuanList, data, true);
};
export const getCollageProducts = function (data) {
    return instance(uris.getCollageProducts, data, true);
};
