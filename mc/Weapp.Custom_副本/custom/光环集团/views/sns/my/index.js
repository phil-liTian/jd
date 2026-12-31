import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {auditStatusList, headTabList, iconTabList} from './options'
import commonBehavior from '../config/commonBehavior'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import { headerTabList} from '../config/index'
import {
  getCurrentUser,
  getPublishContentList,
  getLikeContentList,
  getCommentContentList
} from '../apis/index'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'

const urls = getPageUrl([{
  pre: 'custom',
  name: 'add',
  next: 'sns/add',
}])

Page(master.build({
  behaviors: [paginationBehaviors,commonBehavior],
  data: {
    ...(function () {
      const {statusBarHeight} = getApp().globalData
      const iconTabIndex = 0
      return {
        headerTabList,
        rightIcons: [{
          iconfont: 'icon-a-12dingbu',
          method: 'toTop',
        },{
          iconfont: 'icon-a-13xinzeng',
          method: 'gotoPage',
          url: urls.addUrl,
        }],
        navigationBarHeight: statusBarHeight + 44,
        iconTabList,
        iconTabIndex,
        iconTabKey: iconTabList[iconTabIndex].key,
        headTabList,
        ...getPageUrl([{
          pre: 'custom',
          next: 'sns/detail?id=',
          name: 'detail',
        },{
          pre: 'custom',
          next: 'sns/add?id=',
          name: 'add',
        }]),
      }
    }()),
  },
  onLoad () {
    this.getUser()
    this.getList()
    this.setBg()
  },
  getListApi (params) {
    const {iconTabKey} = this.data
    if(iconTabKey === 'my' || iconTabKey === 'draft'){
      return this.getPublishContentList(params,iconTabKey === 'draft')
    }
    if(iconTabKey === 'like'){
      return this.getLikeContentList(params)
    }
    if(iconTabKey === 'comment'){
      return this.getCommentContentList(params)
    }

  },
  async getCommentContentList ({pageIndex,pageSize}){
    const res = await getCommentContentList({PageIndex:pageIndex,PageSize: pageSize})
    return res.d.map(n => ({
      ...n,
      timeStr: common.dateFormat(n.CommentCreateTime, 'yyyy年MM月dd日 HH:mm'),
    }))
  },
  async getPublishContentList ({pageIndex,pageSize}, IsDraft){
    const res = await getPublishContentList({
      IsDraft,
      PageIndex: pageIndex,PageSize: pageSize,
    })
    const {detailUrl, addUrl} = this.data
    return res.d?.map(({AuditStatus,ID, ...rest}) => ({
      ...rest,
      ID,
      AuditStatus,
      auditStatusName: auditStatusList[AuditStatus+1],
      url: AuditStatus === 1 && !IsDraft? detailUrl + ID : `${addUrl + ID}&IsDraft=1`,
    }))
  },
  async getLikeContentList ({pageIndex,pageSize}){
    const res = await getLikeContentList({PageIndex:pageIndex,PageSize: pageSize})
    return res.d?.map(n => ({
      ...n,
    })) || []
  },
  getUser (){
    getCurrentUser().then(res => {
      if(res.m === 1){
        this.setData({
          userInfo: res.d,
        })
      }
    })
  },
  iconTabChange ({currentTarget: {dataset: {index}}}){
    const {iconTabList} = this.data
    this.setData({
      iconTabIndex: index,
      iconTabKey: iconTabList[index].key,
      list: [],
    })
    this.data.pageIndex = 1
    this.getList()
  },
  toTop () {
    wx.pageScrollTo({
      scrollTop: 0,
    })
  },
  execMethod (e) {
    const {method} = e.currentTarget.dataset
    this[method]?.(e)
  },
  showMoreError (e) {
    const {index} =e.currentTarget.dataset
    this.setData({
      [`list[${index}].showMoreError`]: !this.data.list[index].showMoreError,
    })
  },
}))
