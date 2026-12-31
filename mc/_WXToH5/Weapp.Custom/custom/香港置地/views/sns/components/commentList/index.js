import {msgSecCheck} from '../../../../extra/apis/liteApp'
import {addComment} from '../../apis/index'
import commonBehavior from '../../config/commonBehavior'
import common from '../../../../utils/common'
Component({
  behaviors: [commonBehavior],
  properties: {
    list: {
      type: Array,
    },
    contentId: {
      type: String,
    },
    showShare: {
      type: Boolean,
      value: true,
    },
    showLike: {
      type: Boolean,
      value: true,
    },
    detail: {
      type: Object,
    },

  },
  data: {
    showMoreList: [],
  },
  methods: {
    commentBlur () {
      this.setData({
        isFocus: false,
        comment: '',
        commentIndex: -1,
        currentItem: null,
        main: null,
      })
    },
    inputHandler (e) {
      const { value } = e.detail
      const { commentIndex } = this.data
      if (commentIndex !== -1) {
        this.setData({
          comment: value,
        })
        return
      }
      this.setData({
        commentRemake: value,
        comment: value,
      })
    },
    /* 评论 */
    async commentArticle () {
      const {
        contentId,
        comment,
        main,
        list,
        currentItem: commentItem,
      } = this.data
      if(!comment){
        common.showToast('评论不可为空')
        return
      }
      const checkRes = await msgSecCheck({
        MsgContent: comment,
      })
      if(checkRes.m !== 1) {
        return
      }
      addComment({
        ContentID: contentId,
        Comment: comment,
        CommentID: commentItem?.ID,
        MainCommentId: main?.ID || 0,
      }).then(res => {
        if (res.m !== 1) {
          return
        }
        common.showToast(`${main?.ID ?'回复':'评论'}成功`)

        this.setData({
          isFocus: false,
          comment: '',
          commentRemake: '',
          main: null,
        })
        if(main){
          const mainIndex = list.findIndex(n => n.ID === main.ID)
          if(mainIndex !== -1 && this.data.showMoreList[mainIndex]){
            this.triggerEvent('addChild', {
              index: mainIndex,
              child: this.formatComment(res.d),
            })
          } else {
            // this.triggerEvent('comment')
          }
        }else {
          // this.triggerEvent('comment')
        }
      })
    },
    commentItem (e) {
      const { index, item, main } = e.currentTarget.dataset
      this.setData({
        isFocus: true,
        comment: item?.comment || this.data.commentRemake || '',
        commentIndex: index,
        currentItem: item || null,
        main: main || null,
      })
    },
    changeLikeCount (e) {
      this.triggerEvent('LikeCount', e.detail)
    },
    shareHandler (){
      this.setData('share')
    },
    showMoreComment ({currentTarget:{dataset: {index}}}) {
      this.setData({
        [`showMoreList[${index}]`]: !this.data.showMoreList[index],
      })
      this.triggerEvent('getChild', index)
    },
  },
})
