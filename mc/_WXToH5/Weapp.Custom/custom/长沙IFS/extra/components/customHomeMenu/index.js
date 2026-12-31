import commonBehavior from '../commonBehavior'
import { getIconList } from '../../apis/home'
Component({
  behaviors: [commonBehavior],
  properties: {},
  data: {
    menuList: [],
  },
  ready () {
    this.getList()
  },
  methods: {
    getList () {
      getIconList(
        {
          Code: 'IFSHomeBigMenuList',
        },
        { isShowLoading: false }
      ).then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          menuList: [].concat(res.d?.map(n => {
            const { Name: name } = n
            const nameArr = name?.split(';') || []

            return {
              ...n,
              title: nameArr[0],
              subTitle: nameArr[1],
            }
          })),
        })

        this.triggerEvent('setMenuList', this.data.menuList)
      })
    },
  },
})
