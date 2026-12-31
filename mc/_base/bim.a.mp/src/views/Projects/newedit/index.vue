<template>
  <div v-if="project" class="mg-box projects">
    <div class="mg-tit-bar">
      <h1>{{ title }}</h1>
    </div>
    <div class="page-main edit">
      <div class="tab edit-tab">
        <el-tabs v-model="tabName" @tab-click="tabChange">
          <el-tab-pane v-for="tab in tabs" :key="tab.name" :label="tab.label" :name="tab.name" />
        </el-tabs>
      </div>
      <BaseInfo v-if="tabName == 'baseInfo'" :project="project" @reload="getProject" />
      <BindMall v-if="tabName == 'bindMall' && $commJs._point('BIM_F0003')" :project="project" />
      <BindGroup v-if="tabName == 'bindGroupMall'" :key="bindGroupkey" :project="project" @reload="getProject" />
      <Festival v-if="tabName == 'configurationHoliday'" :project="project" />
      <OtherSet v-if="tabName == 'configurationTag'" :project="project" @reload="getProject" />
    </div>
  </div>
</template>

<script>
import BaseInfo from './project.vue'
import BindMall from './bindMall.vue'
import BindGroup from './bindGroup.vue'
import Festival from './festival.vue'
import OtherSet from './otherSet.vue'
import BI_config from '@/utils/config'
import { getProjectInfo } from '@/api/api'

export default {
  name: 'Edit',
  components: { BaseInfo, BindMall, BindGroup, Festival, OtherSet },
  data() {
    var vm = this
    return {
      project: null,
      bindGroupkey: 1,
      projectID: this.$route.params.projectID,
      get title() {
        return vm.projectID ? '项目编辑' : '新增项目'
      },
      get tabs() {
        if (!vm.projectID) return [{ label: '基本信息', name: 'baseInfo', point: 'BIM_F0002' }]
        let tabs = [
          { label: '基本信息', name: 'baseInfo', point: 'BIM_F0002' },
          { label: '绑定节点', name: 'bindMall' },
          { label: '基础配置', name: 'configurationTag', point: 'BIM_F0005' },
          { label: '配置自定义节假日', name: 'configurationHoliday', point: 'BIM_F0006' },
        ]
        return tabs.filter(tab => !tab.point || vm.$commJs._point(tab.point))
      },
      tabName: '',
    }
  },
  mounted() {},
  created() {
    if (this.$EnvIsMallcoo && this.$route.name == 'addProject') {
      // this.$router.push({ path: `${BI_config.manageProxy}/manage/project/list` })
    }
    this.tabName = this.tabs[0].name
    this.getProject()
  },
  methods: {
    async getProject(type) {
      if (this.projectID) {
        let res = await getProjectInfo(this.projectID)
        this.project = res.data
        if (this.project.groupID == 0) {
          this.project.groupID = null
        }
      } else {
        this.project = {
          projectID: null,
          name: '',
          enName: '',
          projectType: 'Group',
          usage: null,
          groupIDs: [],
          isSyncGroupEventData: false,
          onlineDate: null,
          city: '',
          order: 0,
        }
      }
      if (type == 'bindGroup') {
        this.bindGroupkey++
      }
    },
    tabChange(item) {
      if (this.tabName == 'baseInfo') {
        this.getProject()
      }
    },
  },
}
</script>
<style lang="scss" scoped>
.edit {
  .edit-tab {
    margin-bottom: 15px;
  }
}
</style>
