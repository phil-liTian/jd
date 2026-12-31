import commonBehavior from '../commonBehavior'
import getDataByTemplate2 from '../../extraUtils/getDataByTemplate2'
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
      getDataByTemplate2('IFSHomeConfig', 'IFSHomeBigMenuList', ['Icon'],    { noShowLoading: true }).then(res => { 
        if (!res.show) { 
          return
        }
    
        this.setData({
          menuList: res.list?.map(n => {
            const {name } = n
            const nameArr = name?.split(';') || []
            return {
              ...n,
              title: nameArr[0],
              subTitle: nameArr[1],
            }
          }),
        })
      })
    },
  },
})
