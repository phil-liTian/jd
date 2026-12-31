<template>
  <div class="app-container">
    <div class="mg-box">
      <PageHead :name="this.$route.meta.title" />
      <el-tabs v-model="activeName" @tab-click="tabChangeHandle" class="search-tabs">
        <el-tab-pane label="基础设置" name="first"><BaseSet /></el-tab-pane>
        <el-tab-pane label="分享设置" name="second">
          <ShareSet />
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref } from 'vue'
import { useStore } from 'vuex'
import { useRouter } from 'vue-router'
import BaseSet from './baseset.vue'
import ShareSet from './shareset.vue'
import PageHead from '@/components/PageHead/index.vue'
export default defineComponent({
  components: { BaseSet, ShareSet, PageHead },
  setup() {
    const store = useStore()
    const router = useRouter()

    return {
      activeName: ref('first'),
    }
  },
})
</script>
<style lang="scss">
.tab-tip {
  color: #909294;
}
</style>
