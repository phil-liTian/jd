<template>
  <div class="headerBox dis_flex">
    <div class="logo">
      <a class="dis_flex_center" :href="projectlisturl()" target="_self">
        <img v-if="system == 'me'" src="~@/assets/images/melogo.png" alt="" />
        <img v-if="['sale', 'crm', 'bi'].includes(system)" src="~@/assets/images/eyelogo.png" alt="" />
      </a>
    </div>
    <div class="logo-r dis_flex">
      <div class="name dis_flex">
        <el-icon @click="openLeft"><Expand v-if="headInfo.closeLeft" /><Fold v-if="!headInfo.closeLeft" /></el-icon>
        <h3 v-if="basicdata && basicdata.project" class="wordellipsis changespace">
          {{ basicdata.project.name }}
          <el-popover
            v-if="basicdata.project && basicdata.project.updateDate"
            popper-class="wenhao-pop"
            placement="right-start"
            title=""
            width="300"
            trigger="click"
          >
            <div class="project_info">{{ '数据更新时间: ' + basicdata.project.updateDate }}</div>
            <div v-if="maintInfo" class="project_info">{{ '维保到期时间: ' + maintInfo.endTime }}</div>
            <div v-if="maintInfo" class="project_info project_info_status">{{ '维保状态: ' + maintInfo.maintStatusDesc }}</div>
            <template #reference>
              <i class="wenhao iconfont iconshizhong"></i>
            </template>
          </el-popover>
        </h3>
      </div>
      <headnav :headdata="headInfo.menus" :menuKey="0" />
    </div>
    <headRight />
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import headnav from './headnav.vue'
import headRight from './headRight.vue'
import BI_config from '@/utils/config'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()

const system = computed(() => globalStore.system)
const basicInfo = computed(() => globalStore.basicInfo)
const maintInfo = computed(() => globalStore.maintInfo)

const props = defineProps<{
  headInfo: any
}>()
const emit = defineEmits(['getInfo'])
const headdataInfo = ref(props.headInfo)

const basicdata = ref()

const projectlisturl = () => {
  let path = system.value == 'me' ? 'me' : 'list'
  return `${BI_config.SiteHost}${BI_config.dashboardProxy}/${path}`
}
const openLeft = () => {
  headdataInfo.value['closeLeft'] = !headdataInfo.value['closeLeft']
  emit('getInfo', headdataInfo.value)
}

onMounted(() => {
  basicdata.value = basicInfo.value
})
</script>

<style lang="scss" scoped>
@import '@/assets/style/pages/head.scss';
</style>
