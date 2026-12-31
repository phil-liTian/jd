import master  from '../../../utils/app/master'
import common  from '../../../utils/common'
import commonBehavior from '../../../extra/components/commonBehavior'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import {getList} from '../../../extra/apis/shop'
import {getPageObj} from '../../../extra/extraUtils/extraUtils'
import commonBehavior2 from '../config/commonBehavior'
Page(
  master.build({
    behaviors: [commonBehavior, paginationBehaviors, commonBehavior2],
    data: {
      list: [],
      key: '',
      activeIndex: '',
    },
    onLoad () {
      this.setData({
        selectedList: JSON.parse(this.options.list || '[]'),
      })
      this.getList()
      this.setBg()
    },
    keyChange (e) {
      this.setData({
        key: e.detail.value,
      })
    },
    searchHandler () {
      this.data.pageIndex = 1
      this.getList(true)
    },
    async getListApi (params) {
      const res = await getList({
        ...params,
        Key: this.data.key,
      })
      return res.d?.ShopList
    },
    selectedItem ({currentTarget: {dataset: {index}}}) {
      this.setData({
        activeIndex: index,
      })
    },
    confirmSelected () {
      const {activeIndex, list} = this.data
      if(!activeIndex && activeIndex !== 0){
        common.showToast('请选择店铺')
        return
      }
      const lastPage = getPageObj(-2)
      const {AddressExt:doorNo, ID:id,Logo: logo, Name: name} = list[activeIndex]
      lastPage.setData({
        ['form.selectedShop']: {
          doorNo,
          id,
          logo,
          name,
        },
      })
      wx.navigateBack()
    },
  })
)
