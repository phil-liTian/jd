import common from '../../../utils/common'
import '../../../extra/extraUtils/polyfill'
export function getQueryParam (scene, key) {
  if(!scene){
    return null
  }
  return  common.queryStringToObj(scene.split('?').at(-1))?.[key]
}
export function getMedia (src = '') {
  let videoSrc = src?.replace(/\//g, '')?.replace(/sp_mall/, 'sp_mall/') || ''
  const isVideo = videoSrc && /\.(avi|mp4|mov|wmv|flv|mkv|webm|m2ts|mts|h265|hevc)/.test(videoSrc)
  const {domain} = getApp().globalData
  return {
    type: isVideo ? 'video' : 'image',
    poster:  isVideo ? getQueryParam(decodeURIComponent(src)?.replace(/;;;;;/g, '.'), 'poster'): '',
    src: isVideo? `https://${domain.includes('https://m-t.mallcoo.cn') ? 'v1-t' : 'v1'}.mallcoo.net/${videoSrc}`?.split('?')[0] : '',
    height: isVideo? +getQueryParam(decodeURIComponent(src)?.replace(/;;;;;/g, '.'), 'height'): +getQueryParam(src, 'height') || 0,
    width: isVideo? +getQueryParam(decodeURIComponent(src)?.replace(/;;;;;/g, '.'), 'width'): +getQueryParam(src, 'width') || 0,
  }
}
