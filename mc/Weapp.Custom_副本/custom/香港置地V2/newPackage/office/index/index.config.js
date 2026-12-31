import { assets as apartmentAssets } from '../../apartment/Index/index.config'
import { assets as brandAssets } from '../../apartment/BrandDetail/index.config'
import { ROUTES } from '../../../extra/config/homeConstants'

// Figma 4671:83953，只有固定 UI 素材；业务照片与标识由接口返回
export const assets = {
  'nav-return': brandAssets['nav-return'],
  'more-label': apartmentAssets['more-label'],
  'arrow-circle': apartmentAssets['arrow-circle'],
  arrow: apartmentAssets.arrow,
  location: apartmentAssets.location,
  phone: apartmentAssets.phone,
  play: apartmentAssets.play,
  'copy-icon': 'https://i1.mallcoo.cn/sp_mall/8de4ra08-e509-46c3-bc7b-27ed9b852b1e.png',
}

export const certifications = [
  {
    name: '中国绿色建筑',
    image: 'https://i1.mallcoo.cn/sp_mall/87e5r0d7-f8ca-4af5-b98d-dbda5b48ff02.png',
  },
  {
    name: 'LEED\n绿色建筑认证',
    image: 'https://i1.mallcoo.cn/sp_mall/82ecrd0c-97be-4fdf-926e-928380b63703.png',
  },
  {
    name: 'WELL\n健康建筑认证',
    image: 'https://i1.mallcoo.cn/sp_mall/82e4r0c3-d4de-45cd-8083-a15b54e1dbad.png',
  },
]

export const nearbyMoreUrl = ROUTES.westBundList
