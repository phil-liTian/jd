import { assets as apartmentAssets, nearbyMoreUrl } from '../Index/index.config'

// 标题、按钮及图标为固定 UI 素材，业务内容由接口返回
export const assets = {
  'title-rooms': apartmentAssets['title-rooms'],
  'title-nearby': apartmentAssets['title-nearby'],
  'title-facilities': 'https://i1.mallcoo.cn/sp_mall/8ae4k6c9-0fbb-4d0f-95f9-eef4f3dddd31.png',
  'nav-return': 'https://i1.mallcoo.cn/sp_mall/8de2k776-9f22-4509-979e-e2508ebf84ba.png',
  'more-label': apartmentAssets['more-label'],
  'arrow-circle': apartmentAssets['arrow-circle'],
  arrow: apartmentAssets.arrow,
  location: apartmentAssets.location,
  phone: apartmentAssets.phone,
  play: apartmentAssets.play,
}

export { nearbyMoreUrl }
