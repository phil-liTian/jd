import common from '../../../utils/common'
export default function getShareData ({ shareTitle, shareImage, path } = {}) {
  const { domain, mallId } = getApp().globalData
  console.log({
    title: shareTitle,
    path: path || common.getShareUrl(`${domain}a/custom/${mallId}/greenEnergyAssist?inviteUID=${common.getUid()}`),
    imageUrl: shareImage ? common.formatImgUrl(shareImage, 500, 400, 1, 100, '_raw') : '',
})
  return {
    title: shareTitle,
    path: path || common.getShareUrl(`${domain}a/custom/${mallId}/greenEnergyAssist?inviteUID=${common.getUid()}`),
    imageUrl: shareImage ? common.formatImgUrl(shareImage, 500, 400, 1, 100, '_raw') : '',
  }
}