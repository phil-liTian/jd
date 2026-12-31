import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { canUseNumber, getAreaDevices } from '../apis/index'
import { getPageUrl } from '../../../extra/extraUtils/extraUtils'
import {getModulesByName} from '../../../extra/apis/common'
import parseTemplate from '../../../extra/extraUtils/parseTemplate'

Page(master.build({
  data: {
    typeImages: {
      /* 车  */
      1: {
        photo: 'https://i1.mallcoo.cn/sp_mall/7br765d4-6338-4155-94d1-f7411bf63cba.png',
        unit: '辆',
        font: 'tc',
      },
      /* 雨伞 */
      2: {
        photo: 'https://i1.mallcoo.cn/sp_mall/73r3618b-889c-4275-9423-3ae887d9fd8f.png',
        unit: '把',
        font: 'ys',
      },
      /* 轮椅 */
      3: {
        photo: 'https://i1.mallcoo.cn/sp_mall/75r96b7d-7615-469d-b85c-d4003f5851e0.png',
        unit: '辆',
        font: 'ly',
      },
      /* 柜子 */
      4: {
        photo: 'https://i1.mallcoo.cn/sp_mall/7crd61b2-d20d-4523-b79c-2f28cf7ed1af.png',
        unit: '',
        font: 'gz',
        noShowCount: true,
        showText: '可寄存',
        noShowText: '已存满',
      },
      /* 纸巾机 */
      5: {
        photo: 'https://i1.mallcoo.cn/sp_mall/74r461a9-a02a-41a4-8f56-f4f91ab2dcc4.png',
        unit: '',
        font: 'zjj',
        noShowCount: true,
        showText: '可购买',
        noShowText: '已售罄',
      },

    },
    title: '自助服务区',
    ...getPageUrl([{
      pre: 'custom',
      next: 'hardwareLease/orderDetail?id=',
      name: 'detail',
    }]),
    banner: [],
    bottomBanner: [],
  },
  onLoad () {
    this.getList()
    this.getConfig()
  },
  getConfig () {
    getModulesByName({
      configNo: 'hardwareLease',
    }).then(res => {
      if(res.bizCode !== 1){
        return
      }
      this.formatList(res.data,'Banner', 'banner' )
      this.formatList(res.data,'BottomBanner', 'bottomBanner' )
    })
  },
  formatList (data, name, alias) {
    const item = data?.find(n => n.name === name)
    if (item?.show){
      this.setData({
        [alias]: item?.elementList?.map(n => parseTemplate(n, ['photo']))?.[0],
      })
    }
  },
  getAreas (index) {
    
    const { deviceType } = this.data.list[index]
    getAreaDevices({ deviceType }).then(res => {
      if (res.bizCode !== 1) {
        return
      }
      const { data } = res
      this.setData({
        [`list[${index}].areas`]: data?.map(n => ({
          ...n,
          mapUrl: `https://m.mallcoo.cn/a/liteapp/10553/navigateToMiniProgram?appid=wxfc4875f4c0c87747&path=pages%2Fh5map%2Findex%3Fe%3D${n.areaNo}`,
        })),
      })
    })
  },
  showMoe ({ currentTarget: { dataset: { index } } }) {
    const { more, areas } = this.data.list[index]
    if (!more && !areas?.length ) {
      this.getAreas(index)
    }

    this.setData({
      [`list[${index}].more`]: !more,
    })
  },
  scanHandler () {
    common.scanQRCode(function (res) {
      console.log(res.result)
      common.goRoutePage(res.result)
    })
  },
  getList () {
    canUseNumber().then(res => {
      if (res.bizCode !== 1) {
        return
      }
      const { typeImages } = this.data
      const {type } = this.options
      this.setData({
        list: res.data?.map(n => ({
          ...n,
          ...typeImages[n.deviceType],
        })),
      })
      if(type) {
        const index = this.data.list.findIndex(n => n.deviceType === +type)
        this.showMoe({
          currentTarget: {
            dataset: {
              index,
            },
          },
        })
      }
    })
  },
}))

