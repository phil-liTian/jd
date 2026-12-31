import instance from '../instance'

/* 返回剩余可转赠额度 */
export const getTicket = function (data) {
  return instance('api/zssk/ticket/get', data, true )
}

export const getMallCard = (data, config) => instance('api/user/MallCard/Get', data, false, {}, config)