import instance from './instance'
const apiHomeDomain = `${getApp().globalData.domain}api/home/`

export const getMall = data => instance(`${apiHomeDomain}Mall/Get`, data, false, {
  noShowLoading: true,
  mallIdKey: 'ID',
})
