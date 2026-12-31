<template>
  <!-- 规则引擎、营销插件不支持黑名单过滤 -->
  <div class="desc" v-if="!['4', '5', '6'].includes(atype) && list.length">自动过滤黑名单用户 '<span style="color: #45a697">{{ list.map((item) => item.value).join('、') }}</span>'</div>
</template>

<script setup lang="ts">
import useMarketStore from '@/stores/market'
const route = useRoute()
const marketStore = useMarketStore()

const atype = ref(route.query.atype)
const injectEventType = inject('eventType')
const eventType = computed(() => injectEventType.value)

const list = computed(() => {
  const blackListItem: any = marketStore.blackListData.find((item: any) => item.type === eventType.value)
  return blackListItem?.targetTags || []
})
</script>

<style lang="scss" scoped></style>
