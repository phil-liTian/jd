<template>
  <div class="page-content detailList">
    <div class="home-top dis_flex" :style="{ width: 'calc(100% - 0px)' }">
      <h2>明细查询列表</h2>
    </div>
    <div class="page-container">
      <!-- <el-tabs v-model="detailtype" @tab-click="onTabChanged">
        <el-tab-pane v-for="(badge, index) in tabList" :key="index" :name="badge.name" :label="badge.label">
          <span slot="label">{{ badge.label }}({{ badge.count }})</span>
        </el-tab-pane>
      </el-tabs> -->
      <!-- 明细数据查询 -->
      <div v-if="detailtype == 'search'">
        <detailSearch />
      </div>
      <!-- 明细数据备份 -->
      <div v-if="detailtype == 'backup'">
        <detailBackups />
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import detailSearch from './detailSearch/index.vue'
import detailBackups from './detailBackups/index.vue'
import { getDatabackupBadge } from '@/api/details'

export default {
  name: 'detaildata',
  components: { detailSearch, detailBackups },
  data() {
    return {
      detailtype: 'search',
      tabList: [],
    }
  },
  computed: {
    ...mapState({}),
  },
  async created() {
    this.detailtype = this.$route.query.detailtype || 'search'
    this.getBadges()
  },
  methods: {
    onTabChanged() {
      this.$router.replace({
        path: this.$route.path,
        query: { detailtype: this.detailtype },
      })
    },
    getBadges() {
      getDatabackupBadge().then(v => {
        this.tabList = [
          {
            name: 'search',
            label: '明细数据查询',
            count: (v.data && v.data.detailDataBookmarkCnt) || 0,
          },
        ]
        // if (this.$commonJs._point('BI_M0113')) {
        //   this.tabList.push({
        //     name: 'backup',
        //     label: '明细数据备份',
        //     count: (v.data && v.data.dataBackupTaskCnt) || 0,
        //   })
        // }
      })
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.page-content {
  height: fit-content;
  width: calc(100% - 40px) !important;
  margin: 0 20px;
  position: relative;
  border-radius: 10px;
}
.home-top {
  position: relative !important;
  border-radius: 10px 10px 0 0;
}
.detailList {
  .page-container {
    height: 100%;
    padding: 16px 20px;
    border-radius: 0 0 10px 10px;
  }
}
</style>
