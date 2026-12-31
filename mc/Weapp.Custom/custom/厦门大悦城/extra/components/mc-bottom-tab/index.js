// @ts-ignore
import common from '../../../utils/common.js'
import { getMallExtentionConfig } from '../../apis/common'
import { getUserAndMallCard } from '../../apis/user/index'

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    title: {
      type: String,
    },
  },
  /**
   * 组件的初始数据
   */
  data: {
    list: [],
    //   [
    //   {
    //     title: '首页',
    //     isIcon: false,
    //     photo: 'https://i1.mallcoo.cn/sp_mall/7cjb3b4c-28c7-4aae-bb4e-e94fd290ae68.png',
    //     iconActive: 'ywj-homes',
    //     icon: 'ywj-home',
    //     page: 'https://m.mallcoo.cn/a/home/10008',
    //   },
    //   {
    //     title: '光环会员',
    //     isIcon: false,
    //     iconActive: 'ywj-dingzhi_s',
    //     icon: 'ywj-dingzhi',
    //     photo: 'https://i1.mallcoo.cn/sp_mall/73o0vc38-8aec-41a9-a948-d3a3230fc803.png',
    //     page: 'https://m.mallcoo.cn/a/user/12692/center',
    //     isbig: true,
    //   },
    //   {
    //     title: '光环说',
    //     icon: 'ywj-wode',
    //     isIcon: false,
    //     photo: 'https://i1.mallcoo.cn/sp_mall/7bj73922-6228-4937-a629-c9e13424d17b.png',
    //     iconActive: 'ywj-mine_s',
    //     page: 'https://m.mallcoo.cn/a/user/12692/center',
    //   },
    // ],
  },
  pageLifetimes: {
    show() {
      const { globalBottomMenuList } = getApp().globalData
      if (!globalBottomMenuList) {
        this.getList()
      }
    },
  },
  /**
   * 组件的方法列表
   */
  methods: {
    // 跳转页面
    gotoPage(e) {
      const { url, title, jump, index } = e.currentTarget.dataset
      if (title === this.properties.title) {
        return
      }
      if (index == 1 && !common.isLogin()) {
        common.goAuthPage()
        return
      }
      common.goRoutePage(url, jump || 'redirectTo')
    },
    getUserInfo(list) {
      getUserAndMallCard().then(res => {
        if (res.d) {
          const { d } = res
          d.Avatar = common.isNullOrEmpty(d.Avatar) ? 'https://i1.mallcoo.cn/sp_mall/64gdy208-0058-4630-a986-8cc32ebb1a12.png' : d.Avatar
          list[1].photo = common.formatImgUrl(d.Avatar, 90, 90)
          this.setData({
            list,
          })
        }
      })
    },
    getList() {
      getMallExtentionConfig({
        ConfigKey: 'CDGHHomeBottomTab',
      }).then(res => {
        if (!res.d) {
          return
        }
        // 没有登录显示配置图标 有登录则显示用户头像
        const list = JSON.parse(res.d.ConfigValue || '[]')
        if (common.isLogin()) {
          this.getUserInfo(list)
        } else {
          list[1].title = '登录会员'
          this.setData({
            list,
          })
        }
      })
    },
  },
})
