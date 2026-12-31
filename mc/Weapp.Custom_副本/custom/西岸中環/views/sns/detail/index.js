import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {getCommentsByContentId, getCommunityContent, getCommunityContentList} from '../apis/index'
import {getShopDetail} from '../../../extra/apis/shop'
import commonBehavior from '../config/commonBehavior'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
Page(master.build({
  behaviors: [commonBehavior, paginationBehaviors],
  data:{
    id: '',
    list: [],
    commentList: [],
    currentIndex: 0,
    sort: 1,
    detail: {
      topicList: [],
      shopDetail: {},
    },
    ...getPageUrl([{
      pre: 'custom',
      name: 'commentList',
      next: 'sns/commentList',
    },{
      pre: 'custom',
      name: 'contentList',
      next: 'sns/contentList',
    }]),
  },

  swiperChange (e ) {
    this.setData({
      currentIndex: e.detail.current,
    })
  },
  onLoad () {
    this.setData({
      id: this.options.id,
    })
    this.getDetail()
    this.getCommentsByContentId()
  },

  getDetail () {
    getCommunityContent({
      ID: this.options.id,
    }).then(res => {
      if(res.m !== 1){
        return
      }
      const {Topics,ShopID, ...rest} = res.d
      this.setData({
        detail: {
          ...rest,
          topicList: Topics,
        },
      })
      this.getList()
      this.getShopDetail(ShopID)
    })
  },
  getShopDetail (id) {
    if(!id) {
      return
    }
    getShopDetail({ ID: id}).then(res => {
      if(!res.d){
        return
      }
      const {AddressExt,Logo, Name} = res.d
      this.setData({
        shopDetail: {
          doorNo:AddressExt,
          id,
          logo: Logo,
          name: Name,
        },
      })
    })
  },
  async getListApi ({pageIndex:PageIndex, pageSize:PageSize}) {
    const {detail: {topicList}} = this.data
    const res = await getCommunityContentList({
      PageIndex,
      PageSize,
      TopicIDs: topicList?.map(n => n.ID),
    })
    return res.d
  },
  getList (clearList) {
    const { pageSize, pageIndex, list } = this.data
    this.getListApi({ pageSize, pageIndex }, clearList).then(nextList => {
      const currentList = clearList ? [] : list
      const {id} = this.options
      this.setData({
        list: currentList.concat(nextList?.filter(n => +n.ID !== +id)),
        isAll: nextList?.length < pageSize,
      })
    })
  },

  commentSuccess () {
    this.setData({
      ['detail.CommentCount']: this.data.detail.CommentCount + 1,
    })
    this.getCommentsByContentId()
  },
  changeLikeCount ({detail}) {
    this.setData({
      ['detail.LikeCount']: this.data.detail.LikeCount + detail,
      ['detail.IsLike']: detail === 1,
    })
  },
  onShareAppMessage () {
    const {detail} = this.data
    return {
      imageUrl: common.formatImgUrl(detail.OriginalPhoto),
      title: detail.Title,
      path: common.getShareUrl(this.pageUrl),
    }
  },
  addCommentChild ({detail: {index,child}}) {
    this.setData({
      'detail.CommentCount': this.data.detail.CommentCount + 1,
      [`commentList[${index}].Comments`]: [child,...this.data.commentList[index].Comments],
    })
  },
  getCommentsByContentId (mainId, index){
    getCommentsByContentId({
      PageIndex: 1,
      PageSize: mainId? 999: 3,
      MainCommentID: mainId || 0,
      ContentID: this.options.id,
    }).then(res=>{
      const list = res.d?.map(n => this.formatComment(n)) || []
      this.setData({
        [`${mainId? `commentList[${index}].Comments`:  'commentList'}`]:list,
      })
    })
  },
  getCommentChildren ({detail: index}) {
    const {commentList} = this.data
    this.getCommentsByContentId(commentList[index].ID, index)
  },
}))
