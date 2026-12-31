import commonBehavior from '../commonBehavior.js'
import common from '../../../utils/common'
import {getYiJiaContentLivat} from '../../../extra/apis/customv3.js'
// import {getCustomConfig} from '../../../extra/apis/common.js'
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
Component({
  behaviors: [commonBehavior],
  
  properties: {
    // 定义组件的属性
    type: {
      type: String,
      value: 'home',
    },
  },

  data: {
    bg: 'https://i1.mallcoo.cn/sp_mall/8202rc3f-d1da-4970-932d-73db7c99bb68.png',
    // 组件的初始数据
  },
  ready () {
    this.getYiJiaContentLivat()
    this.getConfig()
    // try{
    //   getCustomConfig({
    //     key: 'yjGoodsCompoents',
    //   }).then(res => {
    //     const {type} = this.data
    //     if(res.bizCode === 1) {
    //       const data = JSON.parse(res.data.configValuesJson || '{}')
    //       const key = type === 'index' ? 'custom' : type === 'center' ? 'user' : type
    //       this.setData({
    //         bg: common.formatImgUrl(data?.[`${key}Bg`] || data?.default?.[`${key}Bg`] || '', null, null, 1, 100, '_raw'),
    //       })
    //     }
    //   })
    // }catch(e) {
    //   console.log('%c ===>', 'font-size:20px;color:#5c5c;', e)
    // }
  },
 
  methods: {
    /**
 * 获取配置并更新数据
 */
    getConfig (){
      const {type} = this.data
      const key = type === 'index' ? 'custom' : type === 'center' ? 'user' : type
      getDataByTemplate('yjGoodsCompoents', key, ['titleBg', 'bg', 'titleUrl']).then(res => {
        const item = res.list[0] || {}
        this.setData({
          config: {
            ...item,
            bg: common.formatImgUrl(item.bg || '', null, null, 1, 100, '_raw'),
            titleBg: item.titleBg ? common.formatImgUrl(item.titleBg || '', null, null, 1, 100, '_raw') : '',
          },
        })
      })
    },
    gotoYj ({currentTarget:{dataset: {item}}}) {
      if(!item.link) {
        return
      } 
      wx.navigateToMiniProgram({
        appId: 'wxd47892129d2fa9e9',
        path: item.link,
        success () {
          // 打开成功
        },
      })
    },
    getYiJiaContentLivat () {
      getYiJiaContentLivat().then(res => {
        try{
          const dStr = res.data
          const [firstComponent, ...list] = JSON.parse(dStr)?.components
          this.setData({
            hasGoods: !!firstComponent,
            firstComponent,
            list: list.slice(0,2),
          })

        }catch(e) {
          console.log('%c ===>', 'font-size:20px;color:#5c5c;', e)
        }
      })
    },
  },
})
