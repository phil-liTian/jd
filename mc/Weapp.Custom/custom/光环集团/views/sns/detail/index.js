import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {getCommentsByContentId, getCommunityContent, getCommunityContentList, followedUser} from '../apis/index'
import {getShopDetail} from '../../../extra/apis/shop'
import commonBehavior from '../config/commonBehavior'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
import {getMedia} from '../utils/index'

Page(master.build({
  behaviors: [commonBehavior, paginationBehaviors],
  data: {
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
    }, {
      pre: 'custom',
      name: 'contentList',
      next: 'sns/contentList',
    }]),
  },
  followHandler () {
    const isFollowed = !this.data.detail.IsFollowed
    followedUser({
      ContentId: this.options.id,
      IsFollowed: isFollowed,
    }).then(res => {
      if (res.m === 1) {
        this.setData({
          ['detail.IsFollowed']: isFollowed,
        })
      }
    })
  },
  swiperChange (e) {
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
    this.setBg()
  },

  getDetail () {
    getCommunityContent({
      ID: this.options.id,
    }).then(res => {
      if (res.m !== 1) {
        return
      }
      const {Topics, ShopID, Pictures, ...rest} = res.d
      const media = getMedia(rest.OriginalPhoto)
      const imageList = Pictures?.map(item => {
        let n = {}
        n.src = item
        const media = getMedia(item)
        if (media.height) {
          n.height = media.height
        }
        if (media.width) {
          n.width = media.width
        }
        if (n.width && n.height) {
          n.imageOptions = {
            width: 679,
            height: Math.ceil(679 / n.width * n.height),
          }
        }
        return n
      })
      this.setData({
        detail: {
          ...rest,
          topicList: Topics,
          videoInfo: media,
          imageList: imageList,
          Pictures: imageList?.map(item => item.src),
        },
      })
      this.getList()
      this.getShopDetail(ShopID)
    })
  },
  getShopDetail (id) {
    if (!id) {
      return
    }
    getShopDetail({ID: id}).then(res => {
      if (!res.d) {
        return
      }
      const {AddressExt, Logo, Name} = res.d
      this.setData({
        shopDetail: {
          doorNo: AddressExt,
          id,
          logo: Logo,
          name: Name,
        },
      })
    })
  },
  async getListApi ({pageIndex: PageIndex, pageSize: PageSize}) {
    const {detail: {topicList}} = this.data
    const res = await getCommunityContentList({
      PageIndex,
      PageSize,
      TopicIDs: topicList?.map(n => n.ID),
    })
    return res.d
  },
  getList (clearList) {
    const {pageSize, pageIndex, list} = this.data
    this.getListApi({pageSize, pageIndex}, clearList).then(nextList => {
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
    const image = detail.videoInfo?.poster || detail.OriginalPhoto
    return {
      imageUrl: image ? common.formatImgUrl(image) : null,
      title: detail.Title,
      path: common.getShareUrl(this.pageUrl),
    }
  },
  addCommentChild ({detail: {index, child}}) {
    this.setData({
      'detail.CommentCount': this.data.detail.CommentCount + 1,
      [`commentList[${index}].Comments`]: [child, ...this.data.commentList[index].Comments],
    })
  },
  getCommentsByContentId (mainId, index) {
    getCommentsByContentId({
      PageIndex: 1,
      PageSize: mainId ? 999 : 3,
      MainCommentID: mainId || 0,
      ContentID: this.options.id,
    }).then(res => {
      const list = res.d?.map(n => this.formatComment(n)) || []
      this.setData({
        [`${mainId ? `commentList[${index}].Comments` : 'commentList'}`]: list,
      })
    })
  },
  getCommentChildren ({detail: index}) {
    const {commentList} = this.data
    this.getCommentsByContentId(commentList[index].ID, index)
  },
}))
