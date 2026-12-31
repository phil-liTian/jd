export function getNftRouteList() {
  const { domain, mallId } = getApp().globalData
  return {
    index: `${domain}a/custom/${mallId}/nft/index`,
    detail: `${domain}a/custom/${mallId}/nft/detail`,
    myOrder: `${domain}a/custom/${mallId}/nft/myOrder`,
    collectionList: `${domain}a/custom/${mallId}/nft/collectionList`,
    my: `${domain}a/custom/${mallId}/nft/my`,
    payStatus: `${domain}a/custom/${mallId}/nft/payStatus`,
    exchange: `${domain}a/custom/${mallId}/nft/exchange`,
    share: `${domain}a/custom/${mallId}/nft/share`,
    userInfo: `${domain}a/user/${mallId}/Info`,
    userAgreement: `${domain}a/custom/${mallId}/nft/userAgreement`,
    collectionDetail: `${domain}a/custom/${mallId}/nft/collectionDetail`,
  }
}
