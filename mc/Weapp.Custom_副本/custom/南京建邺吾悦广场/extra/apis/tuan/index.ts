import { ApiRes } from 'custom/南京建邺吾悦广场/@types/apiRes'
import instance from '../instance'

const uris = {
  getTuanList: 'api/tuan/Tuan/List',
  getCollageProducts: 'api/customv2/jywy/CollageProducts',
}

export const getTuanList = function(type=0, data):Promise<ApiRes<unknown>> {
  if (type === 1) {
    const wyData = {
      MallId: data.MallId,
      PageSize: data.Count,
      PageNum: data.PageIndex,
    }
    return instance(uris.getCollageProducts, wyData, true)
  }
  return instance(uris.getTuanList, data, true)
}

export const getCollageProducts = function(data):Promise<ApiRes<unknown>> {
  return instance(uris.getCollageProducts, data, true)
}
