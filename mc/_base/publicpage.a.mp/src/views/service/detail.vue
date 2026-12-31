<template>
  <div class="publicservice-con pd-5">详情</div>
</template>
<script lang="ts">
import { defineComponent, onMounted } from 'vue'
import { useStore } from 'vuex'
export default defineComponent({
  setup() {
    const store = useStore()
    onMounted(() => {
      console.log(store.getters.mallId, 'mallId')
    })
  },
})
</script>
<style lang="scss" scoped>
.publicservice-con {
  .service-title {
    display: flex;
    align-items: center;
    font-size: 26px;
    color: #303133;
  }
  .service-time {
    color: #606266;
    font-size: 16px;
  }
  .service-ques {
    .ques-title {
      font-family: PingFangSC-Regular;
      font-size: 16px;
      color: #606266;
      font-weight: 400;
    }
  }
  .publicservice-item {
    padding: 30px 0px;
    border-bottom: 1px solid #e9ecef;
    &:last-child {
      border-bottom: 0 none;
    }
  }
}
</style>
