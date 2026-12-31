import instance from './instance'

const uri = {
  getPolyImageURL: 'api/custom/TaiKooli/GetPolyImageURL',
}
/**
 * @describe: 获取保利虚拟形象图片
 * @user: holmes
 * @date: 2022/7/21
 * @params:
 * @return:
 */
export const getPolyImageURL = data => {
  return instance(uri.getPolyImageURL, data, true)
}
