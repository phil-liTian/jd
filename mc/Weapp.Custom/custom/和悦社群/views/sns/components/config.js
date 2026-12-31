export function setUrl() {
  const { domain, mallId } = getApp().globalData
  return {
    createCircle: `${domain}a/custom/${mallId}/sns/createCircle`,
    selectLink: `${domain}a/custom/${mallId}/sns/selectLink`,
    publishArticle: `${domain}a/custom/${mallId}/sns/publishArticle?id=`,
    articleDetail: `${domain}a/custom/${mallId}/sns/articleDetail?id=`,
    resultUrl: `${domain}a/custom/${mallId}/sns/result?type=`,
    homeUrl: `${domain}a/home/${mallId}`,
    userUrl: `${domain}a/custom/${mallId}/sns/user?userId=`,
    mySubscribed: `${domain}a/custom/${mallId}/sns/my?type=subscribed`,
    myLiked: `${domain}a/custom/${mallId}/sns/my?type=liked`,
    myCollected: `${domain}a/custom/${mallId}/sns/my?type=collected`,
    circleDetailUrl: `${domain}a/custom/${mallId}/sns/circleDetail?id=`,
  }
}

export function setVideo(item) {
  let videoSrc = item?.Pictures?.[0]?.replace(/\//g, '')?.replace(/sp_mall/, 'sp_mall/') || ''
  const isVideo = videoSrc && !/(\.png|\.jpg|\.jpeg)/.test(videoSrc)
  const { domain } = getApp().globalData
  return {
    type: isVideo ? 'video' : 'image',
    videoSrc: `https://${domain.includes('https://m-t.mallcoo.cn') ? 'v1-t' : 'v1'}.mallcoo.net/${videoSrc}`?.split('?')[0],
  }
}
