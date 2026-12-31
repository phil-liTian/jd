<template>
  <el-popover placement="top-start" :width="180" trigger="hover" popper-class="malls-prop">
    <template #reference>
      <div class="malls-box">
        <div class="malls-select-btn">
          <span class="malls-s-t">
            <span class="malls_names">{{ `${mallName || '选择项目'}` }}</span>
          </span>
          <i class="iconfont iconqiehuan1"></i>
        </div>
      </div>
    </template>
    <template #default>
      <el-input v-model="searchKeyword" size="small" clearable placeholder="请输入关键字" />
      <el-scrollbar height="240px" v-if="filteredMallsList.length" style="height: 240px;">
        <p class="malls-p" v-for="(item, index) in filteredMallsList" :key="index" @click="selectMall(item)">{{ item.name }}</p>
      </el-scrollbar>
      <p v-else class="no-match">没有匹配的项目</p>
    </template>
  </el-popover>
</template>

<script>
import BI_config from '@/utils/config'

export default {
  name: 'headerBox',
  data() {
    return {
      mallName: '',
      mallsNumber: 0,
      mallsList: [],
      searchKeyword: '',
    }
  },
  computed: {
    filteredMallsList() {
      return this.mallsList.filter(mall => mall.name.toLowerCase().includes(this.searchKeyword.toLowerCase()))
    },
  },
  created() {
    this.getProject()
  },
  methods: {
    selectMall(item) {
      this.mallName = item.name
      const projectID = item.projectID || item.id || 0
      location.href = `${BI_config.dashboardUrl}${BI_config.dashboardProxy}/index/${projectID}?projectID=${projectID}`
    },
    getProject() {
      const microData = window && window.microApp?.getGlobalData()
      if (microData && microData.mallsList) {
        this.mallsList = microData.mallsList
        this.mallsNumber = this.mallsList.length
        if (this.$route.query.projectID || this.$route.query.projectId) {
          const item = this.mallsList.find(f => f.id === Number(this.$route.query.projectID || this.$route.query.projectId))
          this.mallName = item?.name || ''
        }
      }
    },
  },
}
</script>

<style lang="scss" scoped>
.malls-box {
  height: 50px;
  display: flex;
  flex-direction: column;
  justify-content: center;
  margin-left: 16px;
  .malls-select-btn {
    width: 178px;
    height: 30px;
    background: #f7f8fc;
    border: 1px solid rgba(212, 220, 237, 1);
    border-radius: 4px;
    padding: 5px 12px;
    display: flex;
    align-items: center;
    justify-content: space-between;
    cursor: pointer;
    color: #244159;
  }
  .malls_names {
    display: inline-block;
    max-width: 120px;
    text-overflow: ellipsis;
    overflow: hidden;
    white-space: nowrap;
  }
  .malls-s-t {
    display: flex;
    align-items: center;
    width: 140px;
  }
}
.malls-prop {
  width: 240px !important;
  .el-input {
    margin-bottom: 10px;
  }
  .malls-p {
    cursor: pointer;
    transition: all 0.15s;
    color: #244159;
    line-height: 32px;
    &:hover {
      color: var(--ec-color-primary);
    }
  }
  .no-match {
    text-align: center;
    color: #999;
    padding: 10px 0;
  }
}
</style>
