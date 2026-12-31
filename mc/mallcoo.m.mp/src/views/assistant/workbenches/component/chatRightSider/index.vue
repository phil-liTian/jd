<!--
 * @Author: phil
 * @Date: 2025-07-16 14:34:41
-->
<template>
  <div class="chat-right-sider">
    <div class="chat-right-tabs">
      <span @click="handleChangeTab(tab.key)" :class="tab.key === activeComponent ? 'active' : ''" v-for="tab in TabList" :key="tab.key">{{ tab.label }}</span>
    </div>

    <div class="chat-right-wrapper">
      <components v-if="activeComponent === 'ReplyQuickly'" :is="activeComponent" v-on="$listeners" />
      <iframe ref="iframeRef" v-else :src="showIframeUrl" frameborder="0"></iframe>
    </div>
  </div>
</template>

<script>
import { TabList } from "./data.config"
import ReplyQuickly from "./components/ReplyQuickly.vue"
import SessionRecordList from "./components/sessionRecordList/index.vue"
import User from "./components/User.vue"
import WorkOrder from "./components/WorkOrder.vue"
export default {
  name: "ChatRightSider",
  components: {
    ReplyQuickly,
    SessionRecordList,
    User,
    WorkOrder,
  },
  data() {
    return {
      TabList,
      activeComponent: "WorkOrder",
      postType: "",
    }
  },
  computed: {
    mallId() {
      return this.$router.query?.mallId
    },
    showIframeUrl() {
      const mallId = this.$route.query?.mallId
      
      // https://mp-t.mallcoo.cn
      return {
        SessionRecordList: `${process.env.VUE_APP_LOCAL}a/assistant/sessionrecording?mallID=${mallId}`,
        WorkOrder: `${process.env.VUE_APP_LOCAL}a/assistant/worklist?mallID=${mallId}`,
        User: `${process.env.VUE_APP_LOCAL}a/assistant/userQuery?mallID=${mallId}`
      }[this.activeComponent]
    },
  },
  methods: {
    handleChangeTab(key) {
      this.activeComponent = key
      this.postMessage()
    },
    postMessage(data = {}, init = true) {
      const _iframeRef = this.$refs.iframeRef
      if (_iframeRef) {
        if (!init) {
          _iframeRef.contentWindow.postMessage(data, "*")
          return
        }
        
        _iframeRef.onload = () => {
          // 准备要传递的参数
          const params = {
            ...data,
            // 可以添加更多需要传递的参数
          }

          // 向iframe发送消息，传递参数
          // https://mp-t.mallcoo.cn
          _iframeRef.contentWindow.postMessage(params, "*")
        }
      }
    },

    receiverMessage() {
      window.addEventListener("message", async e => {
        const { origin, data } = e
        const configRouteList = [
          'https://mp-t.mallcoo.cn',
          'https://mp.mallcoo.cn',
          'https://f.mp-t.mallcoo.cn:8080',
        ]

        if ( configRouteList.includes(origin) ) {
          if (data?.type === "sessionRecord") {
            // TODO 查看会话详情
            this.$message.error("TODO: 查看会话详情")
          }
        }

        if ( configRouteList.includes(origin) ) {
          if ( data?.type === 'createAiOrder' ) {
            // 需要将aiChat 聊天内容传给工单那边
            await this.$emit("update:aiContent")

            // this.postMessage({
            //   type: 'aiChatContent',
            //   data: {
            //     content: [],
            //     attachment: []
            //   }
            // }, false)
          }
        }
      })
    },

    handleChangeUser() {
      this.postMessage(
        {
          type: "changeUser",
          userId: "4858091",
        },
        false,
      )
    },

    // handleChangeTab() {
    //   this.postMessage({
    //     type: 'changeTab',
    //     tabType: 'selfService'
    //   }, false)
    // },

    // 修改线上咨询/客服助手；切换用户;需要调用此方法
    change(type, data = {}) {
      this.postMessage(
        {
          type,
          ...(data || {}),
          data,
        },
        false,
      )
    },
  },
  mounted() {
    this.postMessage()
    this.receiverMessage()
  },
}
</script>

<style lang="scss" scoped>
.chat-right-sider {
  background-color: #f5f6f9;
  margin-left: 10px;
  border-radius: 4px;
  padding: 12px;
  font-size: 16px;
  height: 100%;
  .chat-right-tabs {
    display: flex;
    margin-bottom: 12px;
    > span {
      cursor: pointer;
      margin-right: 24px;

      &.active {
        color: #409eff;
        font-weight: 500;
      }
    }
  }

  .chat-right-wrapper {
    min-width: 376px;
    height: 100%;
    margin-top: 12px;

    iframe {
      min-width: 1000px;
      height: calc(100% - 30px);
    }
  }
}
</style>
