import {laudContent, laudComment} from '../../apis/index'
Component({
  properties: {
    isLike: {
      type: Boolean,
    },
    likeCount: {
      type: Number,
    },

    likeId: {
      type: Number,
    },
    type: {
      type: String,
    },
  },
  externalClasses: ['container-class', 'font-class', 'text-class'],
  observers: {
    isLike (value) {
      this.setData({
        localIsLike: value,
      })
    },
    likeCount (value) {
      this.setData({
        localLikeCount: value,
      })
    },
  },
  data: {
    localLikeCount: 0,
    localIsLike: !0,
  },
  methods: {
    likeHandler () {
      const {likeId, localIsLike: isLike, type,localLikeCount: likeCount} = this.data
      if(!likeId) {
        return
      }
      const api = type === 'article' ? laudContent: laudComment
      api({
        IsLike: !isLike,
        [`${type === 'article' ? 'ContentId' : 'CommentID'}`]: likeId,
      }).then(res => {
        if(res.m !== 1){
          return
        }
        this.setData({
          localIsLike: !isLike,
          localLikeCount: likeCount + (!isLike ? 1 : -1),
        })
        this.triggerEvent('LikeCount', !isLike ? 1 : -1)
      })
    },
  },
})
