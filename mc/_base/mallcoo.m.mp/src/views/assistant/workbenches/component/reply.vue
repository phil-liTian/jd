<template>
  <div class="reply-component">
    <div class="reply-wrapper">
      <div class="reply-item" v-for="item in filteredReplyList" :key="item.id" @click="handleItemClick(item)">
        <span class="reply-type" :class="item.type">{{ item.typeLabel }}</span>
        <span class="reply-content">{{ item.content }}</span>
      </div>
      <div v-if="filteredReplyList.length === 0" class="no-results">
        暂无匹配的快捷用语
      </div>
    </div>
  </div>
</template>

<script>
import { getAssistantConfigListAPI, getCompanyAssistantConfigListAPI } from "@/api/assistant"

export default {
  name: "ReplyComponent",
  props: {
    kfId: {
      type: [String, Number],
      required: true,
    },
    searchKeyword: {
      type: String,
      default: "",
    },
  },
  data() {
    return {
      personalReplyList: [],
      companyReplyList: [],
      loading: false,
    }
  },
  computed: {
    combinedReplyList() {
      const personalItems = this.personalReplyList.map(item => ({
        ...item,
        type: "personal",
        typeLabel: "个人",
      }))
      const companyItems = this.companyReplyList.map(item => ({
        ...item,
        type: "company",
        typeLabel: "企业",
      }))
      return [...companyItems, ...personalItems]
    },
    filteredReplyList() {
      if (!this.searchKeyword) {
        return this.combinedReplyList
      }
      // 模糊匹配：搜索关键词在内容中包含即可（忽略大小写）
      const keyword = this.searchKeyword.toLowerCase()
      return this.combinedReplyList.filter(item => item.content.toLowerCase().includes(keyword))
    },
  },
  methods: {
    async getDataList() {
      if (this.loading) return
      this.loading = true

      const data = {
        lastId: 1,
        mallId: this.$route.query.mallId,
        pageIndex: 1,
        pageSize: 100,
        prePageIndex: 0,
      }

      try {
        // 同时获取个人和企业短语
        const [personalRes, companyRes] = await Promise.all([getAssistantConfigListAPI({ ...data, kfId: this.kfId }), getCompanyAssistantConfigListAPI(data)])

        if (personalRes?.d?.data) {
          this.personalReplyList = personalRes.d.data.data || []
        } else {
          this.personalReplyList = []
        }

        if (companyRes?.d?.data) {
          this.companyReplyList = companyRes.d.data.data || []
        } else {
          this.companyReplyList = []
        }
      } catch (error) {
        console.error("获取回复短语失败:", error)
        this.personalReplyList = []
        this.companyReplyList = []
      } finally {
        this.loading = false
      }
    },

    handleItemClick(item) {
      // 点击短语时emit事件，传递短语内容
      this.$emit("select-reply", item.content)
    },
  },

  created() {
    this.getDataList()
  },
}
</script>

<style lang="scss" scoped>
.reply-component {
  height: 300px;
  background: #fff;
  border-radius: 4px;
  overflow: hidden;
}
.no-results {
  text-align: center;
  color: #909399;
  font-size: 14px;
  padding: 20px;
}

.reply-wrapper {
  height: 100%;
  overflow-y: auto;
  padding: 8px 0;
}

.reply-item {
  display: flex;
  align-items: center;
  padding: 8px 12px;
  cursor: pointer;
  transition: background-color 0.2s ease;

  &:hover {
    background-color: #f2f2f2;
  }
}

.reply-type {
  flex-shrink: 0;
  padding: 2px 6px;
  margin-right: 8px;
  font-size: 12px;
  border-radius: 2px;
  font-weight: 500;

  &.personal {
    // background-color: #e6f7ff;
    color: #909399;
  }

  &.company {
    // background-color: #f6ffed;
    color: #909399;
  }
}

.reply-content {
  flex: 1;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  font-size: 14px;
  color: #333;
}
</style>
