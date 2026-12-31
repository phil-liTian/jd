<!--
 * @Author: phil
 * @Date: 2025-07-16 15:19:05
-->
<template>
  <div class="reply-quickly">
    <div class="reply-tabs">
      <span @click="handleChangeTab(item)" :class="[item.key === activeKey ? 'active' : '']" v-for="item in replyTabs" :key="item.key">{{ item.label }}</span>
    </div>

    <div class="reply-wrapper">
      <div class="reply-item" v-for="item in replyList" :key="item.id">
        <span>{{ item.content }}</span>
        <el-button size="mini" @click="$emit('send', { ...item, contentCategory: 6 })">发送</el-button>
      </div>
    </div>
  </div>
</template>

<script>
import { getAssistantConfigListAPI, getCompanyAssistantConfigListAPI } from "@/api/assistant"
const replyTabs = [
  { label: "企业", key: "1" },
  { label: "个人", key: "0" },
]
export default {
  name: "ComponentName",
  props: {
    kfId: [String, Number],
  },
  data() {
    return {
      replyTabs,
      activeKey: "1",
      replyList: [],
    }
  },
  methods: {
    handleChangeTab(item) {
      this.activeKey = item.key
      this.getDataList()
    },

    async getDataList() {
      const data = {
        lastId: 1,
        mallId: this.$route.query.mallId,
        pageIndex: 1,
        pageSize: 100,
        prePageIndex: 0,
      }
      let res = null
      if (this.activeKey === "0") {
        data.kfId = this.kfId
        res = await getAssistantConfigListAPI(data)
      } else {
        res = await getCompanyAssistantConfigListAPI(data)
      }

      if (res?.d?.data) {
        this.replyList = res?.d.data?.data || []
      } else {
        this.replyList = []
      }

      console.log("res--->", res)
    },
  },

  created() {
    this.getDataList()
  },
}
</script>

<style lang="scss" scoped>
.reply-quickly {
  padding: 10px;
  height: 100%;
  background: #f5f6f9;
  .reply-tabs {
    color: #909399;
    span {
      margin-right: 16px;
      cursor: pointer;

      &.active {
        color: #409eff;
        font-weight: 500;
      }
    }
  }

  .reply-wrapper {
    margin-top: 8px;
    width: 100%;
    height: calc(100vh - 144px);
    overflow: auto;
    .reply-item {
      display: flex;
      align-items: center;
      padding: 8px 12px;
      background-color: #fff;
      border-radius: 4px;
      margin-bottom: 8px;
      &:last-child {
        margin-bottom: 0;
      }
      > span {
        margin-right: 12px;
        flex: 1;
        word-break: break-all;
      }
    }
  }
}
</style>
