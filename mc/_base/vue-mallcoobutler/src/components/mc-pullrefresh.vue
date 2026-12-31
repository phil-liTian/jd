<template>
  <van-pull-refresh v-model="isRefreshing" @refresh="handleRefresh">
    <van-list v-model="isLoading" :finished="finished" loading-text="" :finished-text="showFinishText ? '以上为全部' : ''" @load="handleLoadMore">
      <!-- 插槽用于外部传入列表内容 -->
      <slot></slot>
    </van-list>
  </van-pull-refresh>
</template>

<script>
import { PullRefresh, List } from 'vant'

export default {
  name: 'McPullrefresh',
  components: {
    [PullRefresh.name]: PullRefresh,
    [List.name]: List,
  },
  props: {
    // 可以接受外部传入的方法
    onRefresh: {
      type: Function,
      required: true,
    },
    onLoadMore: {
      type: Function,
      required: true,
    },
    showFinishText: {
      type: Boolean,
      default: true,
    },
  },
  setup(props) {
    const isRefreshing = ref(false)
    const isLoading = ref(false)
    const finished = ref(false)
    const handleRefresh = async () => {
      isRefreshing.value = true
      await props.onRefresh()
      isRefreshing.value = false
    }

    const handleLoadMore = async () => {
      isLoading.value = true
      const isFinished = await props.onLoadMore()
      isLoading.value = false
      if (isFinished) {
        finished.value = true
      }
    }

    return {
      isRefreshing,
      isLoading,
      finished,
      handleRefresh,
      handleLoadMore,
    }
  },
}
</script>
<style lang="scss" scoped>
.van-popup {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
}
</style>
