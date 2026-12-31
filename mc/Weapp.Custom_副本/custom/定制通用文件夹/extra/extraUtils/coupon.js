import common from '../../utils/common'
export const getCouponLogo = function (item) {
  let defaultLogoName = item.Type === 5 ? 'logo2' : 'logo'
  item.JoinShopList = item.JoinShopList || []
  let w = 72,
    h = w,
    LogoList = [],
    defImg = `${getApp().globalData.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`
  if (item.Type !== 5) {
    if (
      item.Verification === 2 ||
      (item.Verification === 3 && (item.JoinShopList === undefined || item.JoinShopList === null || item.JoinShopList.length > 1))
    ) {
      let imgUrl = item.MallLogo || defImg
      LogoList[0] = { url: common.formatImgUrl(imgUrl, w, h, 1, 100, '_raw'), isDefaultPics: true }
    } else {
      let imgUrl = (item.JoinShopList.length > 0 && item.JoinShopList[0].Logo) || defImg
      LogoList[0] = {
        url: common.formatImgUrl(imgUrl, w, h, 1, 100, '_raw'),
        isDefaultPics: true,
      }
    }
  } else {
    LogoList[0] = {
      url: defImg,
      isDefaultPics: true,
    }
  }
  return LogoList[0]
}