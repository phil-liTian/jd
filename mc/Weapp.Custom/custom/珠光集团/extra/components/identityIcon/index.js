import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import { getIdentityDisplayList } from '../../apis/identityDisplay'

Component({
  behaviors: [commonBehavior],
  data: {
    list: [],
  },
  lifetimes: {
    attached () {
      this.loadData()
    },
  },
  methods: {
    loadData () {
      if (!common.isLogin()) return
      getIdentityDisplayList()
        .then(res => {
          const rawList = (res && res.d && res.d.data) || []
          const list = rawList.map(item => ({
            ...item,
            iconUrl: item.iconUrl
              ? common.formatImgUrl(item.iconUrl, null, null, 1, 100, 'jpg')
              : '',
          }))
          this.setData({ list:list})
        })
        .catch(err => {
          console.warn('[identityIcon] 获取身份展示列表失败', err)
        })
    },
  },
})
