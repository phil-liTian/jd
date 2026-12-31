import config from './config'

/**
 * 根据车牌查询到车位
 * @param {string} carNo 车牌号
 */
export const getLocationByCarNo = (carNo) => {
  return new Promise((r, e) => {
    wx.request({
      url: `${config.request_domain}/proxy`,
      method: "POST",
      data: {
        source: config.group,
        car_plate: carNo
      },
      header: {
        proxy: `${config.api_middleware_domain}/v2/parking/get-car-locate?secret=NEUM6slo4wCJOMxeAimpYF61n7IUQiQv`
      },
      success: ({ data }) => {
        if (data.data) {
          const { spaceNo, floorName } = data.data;
          if (!spaceNo || !floorName) {
            e(data.data)
            return
          }
          r(data.data)
        } else {
          e(data.data)
        }
      }
    })
  })
}