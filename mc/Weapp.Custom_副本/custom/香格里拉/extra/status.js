export let userStatus = +wx.getStorageSync('sclUserStatus') || 0

export const getSlcUserStatus = () => {
  return  wx.getStorageSync('sclUserStatus')
}
export const setSlcUserStatus = (status) => {
  wx.setStorageSync('sclUserStatus', status)
  userStatus = +status
}
