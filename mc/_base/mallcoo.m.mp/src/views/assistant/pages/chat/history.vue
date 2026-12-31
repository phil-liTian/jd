<template>
  <div class="chat-history">
    <scroll-view style="height: 100vh;" ref="scrollView" :isTop="true" :isLoadingMore="isLoadingMore" :hasMore="hasMore" @loadTopMore="loadTopMore">
      <template v-for="(item, index) in chatList">
        <div class="type1" v-if="item.ui.isNotification">{{ item.ui.content }}</div>
        <div class="type2" v-if="!item.ui.isNotification">
          <div class="left"><img :src="formatImgUrl(item.headImg)" alt="" /></div>
          <div class="time">{{ item.ui.time }}</div>
          <div class="center">
            <div class="title">
              {{ item.displayName }} <span class="card_title" v-if="item.mallCardName">@{{ item.mallCardName }}</span>
            </div>
            <div class="content">
              <div v-if="!item.ui.isMc">
                <div v-if="item.ui.mcType != 1300">{{ item.ui.content }}</div>
                <div v-if="item.ui.mcType == 1300 || item.ui.mcType == 3">
                  <video controls class="message_img" :src="item.ui.content" v-if="item.ui.mcType == 1300 && item.content && item.content.mentionedType == 2" />
                  <img v-else @click="showImg(item.ui.content)" class="message_img" :src="item.ui.content" alt="" />
                </div>
              </div>
              <mcChat v-if="item.ui.isMc" :chatItem="item" :chatIndex="-1" />
            </div>
          </div>
        </div>
      </template>
    </scroll-view>
  </div>
</template>

<script>
import { getChatHistoryList } from "@/api/assistant"
import common_ad from "../../../../utils/common_ad"
import mcChat from "../../component/modules/chat-page/mc.vue"
import { formatImgUrl } from "../../../../utils/img"
import { timeFormat } from "../../wfc/util/time"
import { ImagePreview } from "vant"
import scrollView from "./scrollView.vue"
export default {
  data() {
    return {
      beginTime: "",
      endTime: "",
      cursor: "",
      kfId: "",
      limit: "",
      mallId: 12046,
      target: "",
      chatList: [],
      typeArray: [1000, 1001, 1002, 1003, 1004, 1005, 1006, 1007, 1008],
      isNotification: [1101, 1102, 1103, 1104, 1105, 1201, 1202, 1203, 1204],
      fileTypeArray: ["doc", "docx", "xls", "xlsx", "ppt", "pptx", "pdf"],
      fileTypeObj: {
        zip: "https://i1.mallcoo.cn/sp_mall/70q88c4d-317b-45ee-8e40-fb3aefb72313.png",
        xlsx: "https://i1.mallcoo.cn/sp_mall/7fq389a8-5774-45c4-a773-a59a892d0840.png",
        xls: "https://i1.mallcoo.cn/sp_mall/7fq389a8-5774-45c4-a773-a59a892d0840.png",
        mp: "https://i1.mallcoo.cn/sp_mall/76q484ff-2467-490e-974f-5136c07219e2.png",
        pdf: "https://i1.mallcoo.cn/sp_mall/75q18af3-3b26-4526-ba73-e5dff3e43e04.png",
        ppt: "https://i1.mallcoo.cn/sp_mall/75q38e3f-c554-4ae4-b815-9d4a88f9c6c8.png",
        pptx: "https://i1.mallcoo.cn/sp_mall/75q38e3f-c554-4ae4-b815-9d4a88f9c6c8.png",
        txt: "https://i1.mallcoo.cn/sp_mall/75q286f1-a7b1-4892-bd07-99b5401287c9.png",
        docx: "https://i1.mallcoo.cn/sp_mall/7fq48e24-f6d2-4f59-b5ca-0a42ff7c36ad.png",
        doc: "https://i1.mallcoo.cn/sp_mall/7fq48e24-f6d2-4f59-b5ca-0a42ff7c36ad.png",
      },
      isLoadingMore: false,
      hasMore: true,
    }
  },
  components: { mcChat, scrollView },
  created() {
    let routeData = this.$route.query
    this.beginTime = routeData.beginTime
    this.endTime = routeData.endTime
    this.target = routeData.target
    this.kfId = routeData.kfId
    this.status = routeData.status
    this.mallId = routeData.mallId
  },
  mounted() {
    this.getChatHistoryList()
  },
  methods: {
    formatImgUrl(path) {
      if (path) {
        return formatImgUrl(path)
      } else {
        return "https://i1.mallcoo.cn/sp_mall/73naod4d-2715-4f0d-87e2-9c3818677968.png"
      }
    },
    loadTopMore() {
      this.isLoadTop = true
      this.getChatHistoryList()
    },
    async getChatHistoryList() {
      if (this.isLoadingMore) return
      let postData = {
        beginTime: decodeURIComponent(this.beginTime),
        endTime: decodeURIComponent(this.endTime),
        kfId: this.kfId,
        cursor: this.cursor,
        limit: 20,
        mallId: this.mallId,
        target: this.target,
        status: this.status,
        targetId: this.targetId,
      }
      this.isLoadingMore = true
      let { d, e, m } = await getChatHistoryList(postData)
      this.isLoadingMore = false
      if (m == 1 && d && d.data && d.data.data && d.data.data.length > 0 && d.bizCode == 1) {
        this.chatList = [...this.handleData(d.data.data), ...this.chatList]
        this.cursor = d.data.nextCursor
        this.total = d.data.totalCount
        this.hasMore = d.data.data.length == postData.limit
        this.scrollHeight = this.$refs["scrollView"].$refs.scrollView.scrollHeight
        this.$nextTick(() => {
          if (!this.isLoadTop) {
            this.$refs["scrollView"].setScrollTop()
          } else {
            this.$refs["scrollView"].setScrollTop(this.scrollHeight)
          }
        })
      } else if (m == 1 && d && d.data && d.data.data && d.data.data.length == 0) {
        this.hasMore = false
      } else {
        common_ad.showToast({
          title: e,
        })
      }
    },
    showImg(item) {
      ImagePreview([item])
    },
    splitMessage(item) {
      const pattern = /\{\d+\}/g
      item.ui.content = item.ui.content.split(pattern)
      return item
    },
    // 合并ai的分段消息
    concatUiMsgs(uiMsgs) {
      const idMap = {}
      const result = []
      uiMsgs.forEach(obj => {
        if (obj.ui && obj.ui.mcObj && obj.ui.mcObj.messageGroupId) {
          const messageGroupId = obj.ui.mcObj.messageGroupId
          if (idMap[messageGroupId]) {
            idMap[messageGroupId].ui.content = (idMap[messageGroupId].ui.content || "") + (obj.ui.content || "")
          } else {
            idMap[messageGroupId] = obj
            result.push(obj)
          }
        } else {
          result.push(obj)
        }
      })
      return result
    },
    // 过滤不需要的消息
    filterData(messages) {
      return messages.filter(item => {
        if (
          item.messageType == 104 ||
          item.messageType == 105 ||
          item.messageType == 106 ||
          item.messageType == 107 ||
          item.messageType == 108 ||
          item.messageType == 109
        ) {
          return false
        } else {
          return true
        }
      })
    },
    identifyFileFormat(fileName) {
      // 使用正则表达式提取文件名中的后缀名
      const extension = fileName
        .split(".")
        .pop()
        .toLowerCase()
      // 这里可以定义一个映射表来精确匹配常见的文件类型，为了简化示例，直接返回提取的后缀名
      return extension
    },
    handleData(data) {
      console.log(Array.isArray(data))
      if (Array.isArray(data)) {
        data = this.filterData(data.reverse())
      }
      let dataArray = data.map(item => {
        let isMc = this.typeArray.includes(item.messageType)
        item.binaryContent = isMc ? JSON.parse(item.binaryContent) : item.binaryContent
        if (isMc) {
          item.ui = {
            mcObj: item.binaryContent,
            ...item.binaryContent,
            mcType: item.messageType,
            content: item.binaryContent.text,
            isMc: true,
            time: timeFormat(new Date(item.sendTime).getTime()),
          }
          if (item.ui.mcType == 1002 && (item.ui.mcObj.status == 3 || item.ui.mcObj.status == 2)) {
            item = this.splitMessage(item)
          }
        } else if (this.isNotification.includes(item.messageType)) {
          item.ui = {
            mcObj: item.binaryContent,
            mcType: item.messageType,
            content: item.searchableContent,
            isNotification: true,
            time: timeFormat(new Date(item.sendTime).getTime()),
          }
        } else {
          item.ui = {
            mcObj: item.binaryContent,
            mcType: item.messageType,
            content: item.searchableContent,
            time: timeFormat(new Date(item.sendTime).getTime()),
          }
          if (item.messageType == 1300 && this.fileTypeArray.includes(this.identifyFileFormat(item.ui.content))) {
            item.ui.content = this.fileTypeObj[this.identifyFileFormat(item.ui.content)]
            item.content = {
              mentionedType: 3,
            }
          }
          if (item.messageType == 1300 && this.identifyFileFormat(item.ui.content) == "mp4") {
            item.content = {
              mentionedType: 2,
            }
          }
        }
        return item
      })
      dataArray = this.concatUiMsgs(dataArray)
      console.log(dataArray)
      return dataArray
    },
  },
}
</script>

<style lang="scss" scoped>
.chat-history {
  padding: 0 16px;
  overflow: auto;
  background: #f4f4f4;
  .type1 {
    font-family: PingFangSC-Regular;
    font-size: 12px;
    color: #999999;
    text-align: center;
    font-weight: 400;
    line-height: 16px;
    margin-top: 10px;
  }
  .type2 {
    display: flex;
    margin-top: 15px;
    justify-content: space-between;
    position: relative;
    .left {
      width: 40px;
      height: 40px;
      margin-right: 12px;
      flex: 0 0 40px;
      img {
        width: 100%;
        height: 100%;
        border-radius: 50%;
      }
    }
    .time {
      font-size: 14px;
      color: #999999;
      text-align: right;
      font-weight: 400;
      position: absolute;
      right: 0;
      top: 0;
    }
    .center {
      width: 259px;
      padding-bottom: 12px;
      flex: 1;
      border-bottom: 1px solid #ddd;
      .title {
        font-size: 14px;
        color: #999999;
        font-weight: 500;
        line-height: 20px;
        .card_title {
          color: #67c23a;
        }
      }
      .content {
        font-size: 14px;
        color: #333333;
        font-weight: 500;
        line-height: 20px;
        margin-top: 6px;
      }
    }
    &:last-child {
      .center {
        border-bottom: none;
      }
    }
  }
}
.message_img {
  width: 90px;
  height: 90px;
  object-fit: contain;
}
</style>
