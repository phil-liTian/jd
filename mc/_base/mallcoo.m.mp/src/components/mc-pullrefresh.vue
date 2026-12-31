<template>
  <PullRefresh v-model="isRefreshing" @refresh="onRefresh">
    <List v-model="loading" :finished="finished" finished-text="没有更多了" @load="onLoad">
      <!-- 插槽，用于父组件自定义列表内容 -->
      <slot></slot>
    </List>
  </PullRefresh>
</template>

<script>
import { List, PullRefresh } from "vant"

export default {
  name: "McPullRefresh",
  props: {
    // 是否还有更多数据需要加载
    hasMore: {
      type: Boolean,
      default: true,
    },
  },
  components: { List, PullRefresh },

  data() {
    return {
      loading: false,
      finished: false,
      isRefreshing: false,
    }
  },
  watch: {
    hasMore(newVal) {
      this.finished = !newVal
    },
  },
  methods: {
    onLoad() {
      // 通知父组件加载更多数据
      this.$emit("load-more")
    },
    onRefresh() {
      this.finished = false // 重置加载状态
      // 通知父组件刷新数据
      this.$emit("refresh")
    },
  },
}
</script>
