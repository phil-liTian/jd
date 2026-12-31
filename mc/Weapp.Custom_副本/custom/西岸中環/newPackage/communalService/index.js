import master from '../../utils/app/master'
import common from '../../utils/common'
import { getMemberTagByUserID } from '../../extra/apis/user'
import { getModulesByName } from '../../extra/apis/common'
import parseTemplate from '../../extra/extraUtils/parseTemplate'
import '../../extra/extraUtils/polyfill'
import tagFilter from '../../extra/extraUtils/tagFilter'
Page(master.build({
  data: {
    ...(function () {
      return {
        searchKey: '',
        area: '',
        areaIndex: '',
        originServices: [],
        services: [],
      }
    }()),
  },
  autologinCallback () {
    this.config()
  },
  config () {
    Promise.all([getModulesByName({
      configNo: 'xajr-communalService',
    }), getMemberTagByUserID()]).then(([dataRes, tagRes]) => {
      if (dataRes.d.bizCode !== 1 || tagRes.d.bizCode !== 1) {
        return
      }
      const services = dataRes.d.data.map(n => (
        {
          show: n.show,
          name: n.name,
          list: tagFilter(tagRes, n.elementList?.map(n => parseTemplate(n, ['photo', 'tag', 'area']))),
        }
      ))
      const originServices = services.filter(n => n.show && n.list?.length > 0 && n.name!=='园区服务banner')
      const areaList = originServices.reduce((res, item) => {
        return [...new Set([...res, ...item.list.filter(n => n.area).reduce((arr, n) => {
          return arr.concat(n.area.split(','))
        }, [])])]
      }, [])?.map(n => ({
        label: n,
        value: n,
      }))

      // banner
      const bannerlist = dataRes.d.data.filter((item) => {
        return item.moduleId === 'module4'
      })
      let bannerdata = {}
      bannerdata.pic = common.formatImgUrl(bannerlist[0].elementList[0].property.module4ele0.value, 750, 414, 0, 100, '_raw')
      bannerdata.tit = bannerlist[0].elementList[0].property.module4ele1.value
      bannerdata.stit = bannerlist[0].elementList[0].property.module4ele2.value
      this.setData({
        bannerdata,
        originServices,
        services: originServices,
        areaList: [{ label: '全部', value: '全部' }, ...areaList],
      })
    })
  },
  searchInput ({ detail }) {
    this.data.searchKey = detail
    this.searchHandler()
  },
  searchHandler () {
    let { originServices, searchKey, area } = this.data
    area = area === '全部' ? '' : area
    this.setData({
      services: originServices.flatMap(n => {
        const { list, ...rest } = n
        const listNew = list.filter(n => n.name.includes(searchKey) && (!area || !n.area || n.area.includes(area)))
        return listNew.length > 0 ? [{
          ...rest,
          list: listNew,
        }] : []
      }),
    })
  },
  changeArea ({ detail: value }) {
    this.setData({
      area: value,
    })
    this.searchHandler()
  },
  areaFocus () {
    this.setData({
      areaFocus: true,
    })
  },
  areaBlur () {
    this.setData({
      areaFocus: false,
    })
  },
}))
