import { request } from '@/utils/request'
// 机会渠道列表
export function getChanceChannelList(data) {
  return request({
    url: '/Lottery/V1/ChanceChannel/GetChanceChannelList',
    data,
  })
}

//新增\修改
export function addChanceChannel(data) {
    return request({
      url: '/Lottery/V1/ChanceChannel/AddChanceChannel',
      data,
    })
  }

  //删除id
export function deleteChannel(id,data) {
    return request({
      url: '/Lottery/V1/ChanceChannel/Delete/'+id,
      data,
    })
  }