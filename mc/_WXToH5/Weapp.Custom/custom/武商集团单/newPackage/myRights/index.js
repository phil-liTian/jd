const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
Page(
  master.build({
    data: {
      bound: '',
      memRebateList: [],
      showPage: false,
    },
    onLoad(options) {
      this.setData({
        bound: options.bound,
      })
      this._getRights()
    },
    _getRights() {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/customv3/WuShang/getMemRebateList`, params, {
        successCallback: res => {
          console.log('res', res)
          const memRebateList = res.d.data?.memRebateList || []
          const list2 = this.sameValueConcat(memRebateList)

          this.setData({
            memRebateList: list2,
            showPage: true,
          })
        },
      })
    },
    showDetail(e) {
      const { isshow, index } = e.currentTarget.dataset
      const { memRebateList } = this.data
      memRebateList[index].isShow = !isshow
      this.setData({
        memRebateList,
      })
    },
    sameValueConcat(data) {
      let dataInfo = {}
      data.forEach((item, index) => {
        let { branchname } = item
        if (!dataInfo[branchname]) {
          dataInfo[branchname] = {
            branchname,
            isShow: true,
            children: [],
          }
        }
        dataInfo[branchname].children.push(item)
      })
      let list = Object.values(dataInfo)
      return list
    },
  }),
)
