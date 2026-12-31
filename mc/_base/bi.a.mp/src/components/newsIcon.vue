<template>
  <li v-if="showicon">
    <span>
      <el-tooltip class="item" :effect="stateradioTheme == '0' ? 'light' : 'dark'" content="公告" placement="bottom">
        <div class="newsicon">
          <a :href="news && news.detailUrl" target="_blank">
            <el-icon :size="18"><Bell /></el-icon>
          </a>
          <i v-if="news && news.isShow && news.detailUrl" class="dot"></i>
        </div>
      </el-tooltip>
    </span>
  </li>
</template>

<script setup lang="ts">
import { ref, reactive, watch, computed, onMounted } from 'vue'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
import BI_config from '@/utils/config'
const news = computed(() => globalStore.news)
const basicInfo = computed(() => globalStore.basicInfo)

const stateradioTheme = ref('1')
const mpnewslistUrl = BI_config.mpmanage + '/News/IndexList'
const showicon = ref(false)

const init = () => {
  stateradioTheme.value = basicInfo.value?.project?.theme.toString()
  showicon.value = BI_config.tenantMode == 'Mallcoo'
}
onMounted(() => {
  init()
})
</script>

<style lang="scss" scoped>
.newsicon {
  align-items: center;
  display: flex;
  font-size: 18px;
  margin-top: 4px;

  .dot {
    position: absolute;
    margin-left: 13px;
    top: 20px;
    width: 4px;
    height: 4px;
    border-radius: 100%;
    background: red;
  }
}
</style>
