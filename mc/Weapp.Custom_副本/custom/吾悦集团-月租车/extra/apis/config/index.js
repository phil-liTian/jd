/*
 * @Author: Do not edit
 * @Date: 2022-02-14 18:31:24
 * @LastEditors: Please set LastEditors
 * @LastEditTime: 2022-03-01 15:32:40
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\extra\apis\config\index.ts
 * @Description:
 */
import instance from '../instance';
const uris = {
    getWyParkConfigByMallid: 'api/customv3/WuYue/getWyParkConfigByMallid',
    getWyParkConfig: 'api/customv3/WuYue/getWyParkConfig',
};
export const getWyParkConfigByMallid = function () {
    return instance(uris.getWyParkConfigByMallid, {}, true);
};
export const getWyParkConfig = function () {
    return instance(uris.getWyParkConfig, {}, true);
};
