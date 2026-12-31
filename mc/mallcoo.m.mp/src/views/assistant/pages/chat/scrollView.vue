<template>
  <div class="infinite-scroll" ref="scrollView" @scroll="handleScroll">
    <div ref="listContainer"><slot /></div>
    <div v-if="isLoadingMore && !isTop" class="loading-more">正在加载更多...</div>
    <div v-else-if="!hasMore && !isTop && total != 0" class="no-more">没有更多内容了</div>
  </div>
</template>

<script>
export default {
  name: "scrollView",
  props: {
    isLoadingMore: {
      type: Boolean,
      default: false,
    },
    hasMore: {
      type: Boolean,
      default: true,
    },
    isTop: {
      type: Boolean,
      default: false,
    },
    total: {
      type: Number,
      default: 0,
    },
  },
  data() {
    return {}
  },
  mounted() {},
  methods: {
    setScrollTop(row) {
      if (row) {
        this.$refs.scrollView.scrollTo({
          top: this.$refs.scrollView.scrollHeight - row,
          behavior: "instant",
        })
      } else {
        this.$refs.scrollView.scrollTo({
          top: 999999,
          behavior: "instant",
        })
      }
    },
    getScrollViewTop() {
      return this.$refs.scrollView.scrollTop
    },
    setScrollViewTop(row) {
      this.$refs.scrollView.scrollTo({
        top: row,
        behavior: "instant",
      })
    },
    handleScroll() {
      if (this.isTop && !this.isLoadingMore && this.hasMore && this.$refs.scrollView.scrollTop == 0) {
        console.log("到顶了")
        this.$emit("loadTopMore")
      } else if (
        !this.isTop &&
        !this.isLoadingMore &&
        this.hasMore &&
        this.$refs.scrollView.scrollTop + this.$refs.scrollView.clientHeight >= this.$refs.scrollView.scrollHeight
      ) {
        console.log("到底了")
        this.$emit("loadMore")
      }
    },
  },
}
</script>

<style scoped>
.infinite-scroll {
  overflow-y: auto;
  height: 400px; /* 调整为合适的容器高度 */
  padding-bottom: 20px;
}

.loading-more,
.no-more {
  text-align: center;
  margin: 1rem;
}
</style>
