import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import { getFocusPhotos } from '../../../extra/apis/common'
Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {},
  data: {
    list: [],
  },
  ready() {
    this.getList()
  },

  /**
     * 组件的初始数据
    data: {

    },

    /**
     * 组件的方法列表
     */
  methods: {
    getList() {
      getFocusPhotos({
        Code: 'ZZWMorePicture',
      }).then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          list: res.d?.map(n => {
            const titleArr = n.Title?.split(';')
            return {
              ...n,
              title: titleArr[0],
              subTitle: titleArr[1],
              tags: n?.Remark?.split(';')?.filter(m => m),
            }
          }),
        })
      })
    },
  },
})
