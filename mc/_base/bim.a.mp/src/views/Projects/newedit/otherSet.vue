<template>
  <div v-if="!loading">
    <div class="row">
      <label class="col_title">预设标签更新：</label>
      <div>
        <el-switch v-model="project.isUpdateDefaultTag" @change="defaultTagSetting()" />
        <span class="desc"> 开启后，项目中的所有预设标签均按照标签规则定时更新，关闭后，所有预设标签均不更新。</span>
      </div>
    </div>
    <div class="row">
      <label class="col_title">标签统计库更新：</label>
      <div>
        <el-switch v-model="isSyncingTagsData" @change="toggleProjectTagsDataSyncStatus()" />
        <span class="desc"> 开启后，标签统计库的数据将会自动更新，即第三方通过 “ 用户标签查询 ” 接口可以查到截止昨日的用户标签数据。</span>
      </div>
    </div>
    <div class="row">
      <label class="col_title">数据导出方式：</label>
      <div style="margin-top: 2px;">
        <el-radio-group v-model="dataExportMode" @change="setDataExportMode">
          <el-radio :label="1">小于10000条直接导出</el-radio>
          <el-radio :label="2">全部通过下载中心导出</el-radio>
        </el-radio-group>
      </div>
    </div>
    <div class="row">
      <label class="col_title">数据下载审核：</label>
      <div>
        <el-switch v-model="enableFileDownloadAudit" @change="setFileDownloadAudit" />
        <span class="desc"> 开启后，下载中心生成的下载文件需要审核通过才可以下载。</span>
      </div>
    </div>
  </div>
</template>

<script>
import {
  updateDefaultTag,
  setWatermark,
  setFileDownloadAudit,
  setDataExportMode,
  putRealtime,
  putProjectEncryptConfig,
  thirdTagInvisibleConfigure,
  getThirdTagInvisibleConfig,
  getThridTagPrefixs,
  toggleTagsDataSyncStatus,
} from '@/api/api'

export default {
  name: 'OtherSet',
  props: {
    project: {
      type: Object,
      default: function() {
        return null
      },
    },
  },
  data() {
    return {
      projectID: this.$route.params.projectID,
      disableWatermark: !this.project.disableWatermark,
      thirdTagInvisible: 'all',
      allThridTagPrefixs: [],
      thridTagPrefixs: [],
      selectedPrefix: '',
      loading: false,
      isSyncingTagsData: this.project.isSyncingTagsData || false,
      enableRealtimeRefresh: this.project.enableRealtimeRefresh || false,
      enableEncrypt: this.project.enableEncrypt || false,
      dataExportMode: this.project.dataExportMode || 1,
      enableFileDownloadAudit: this.project.enableFileDownloadAudit || false,
    }
  },
  mounted() {},
  created() {
    this.initData()
  },
  methods: {
    async defaultTagSetting() {
      let param = {
        projectID: this.projectID,
        isUpdate: this.project.isUpdateDefaultTag,
      }
      await updateDefaultTag(param)
      this.$emit('reload')
    },

    async setRealtime() {
      const param = {
        projectID: this.projectID,
        enableRealtimeRefresh: this.enableRealtimeRefresh,
      }
      await putRealtime(param)
      this.$message.success('保存成功')
      this.$emit('reload')
    },
    async setEncrypt() {
      await putProjectEncryptConfig(this.projectID)
      this.$message.success('保存成功')
      this.$emit('reload')
    },
    async setWatermark() {
      await setWatermark(this.projectID)
      this.$message.success('保存成功')
      this.$emit('reload')
    },

    async toggleProjectTagsDataSyncStatus() {
      await toggleTagsDataSyncStatus(this.projectID)
      this.$message.success('保存成功')
      this.$emit('reload')
    },

    async setDataExportMode() {
      await setDataExportMode({ projectID: this.projectID, dataExportMode: this.dataExportMode })
      this.$message.success('保存成功')
      this.$emit('reload')
    },

    async setFileDownloadAudit() {
      await setFileDownloadAudit(this.projectID)
      this.$message.success('保存成功')
      this.$emit('reload')
    },

    async initData() {
      let self = this
      self.loading = true
      let res = await getThirdTagInvisibleConfig(self.projectID)
      if (res.data && res.data.length > 0) {
        self.thirdTagInvisible = 'part'
        self.thridTagPrefixs.push(...res.data)
        getThridTagPrefixs(self.projectID).then(res => {
          self.allThridTagPrefixs = res.data.map(x => ({ prefix: x, disabled: false }))
          self.thridTagPrefixs.forEach(x => {
            let item = self.allThridTagPrefixs.find(y => y.prefix == x)
            if (item) {
              item.disabled = true
            }
          })
        })
      } else {
        getThridTagPrefixs(self.projectID).then(res => {
          self.allThridTagPrefixs = res.data.map(x => ({ prefix: x, disabled: false }))
        })
      }
      self.loading = false
    },

    onSelected(value) {
      this.thridTagPrefixs.push(value)
      let item = this.allThridTagPrefixs.find(x => x.prefix == value)
      item.disabled = true
      this.selectedPrefix = null
      thirdTagInvisibleConfigure({ ProjectID: this.projectID, TagPrefixs: this.thridTagPrefixs })
    },

    onRemove(value) {
      let index = this.thridTagPrefixs.findIndex(x => x == value)
      this.thridTagPrefixs.splice(index, 1)
      let item = this.allThridTagPrefixs.find(x => x.prefix == value)
      item.disabled = false
      thirdTagInvisibleConfigure({ ProjectID: this.projectID, TagPrefixs: this.thridTagPrefixs })
    },

    onModeChange() {
      if (this.thirdTagInvisible == 'all') {
        this.thridTagPrefixs = []
        this.allThridTagPrefixs.forEach(x => {
          x.disabled = false
        })
        thirdTagInvisibleConfigure({ ProjectID: this.projectID, TagPrefixs: this.thridTagPrefixs })
      }
    },
  },
}
</script>
<style lang="scss" scoped>
.selected {
  display: flex;
  flex-wrap: wrap;
  margin-bottom: 10px;
  margin-top: 10px;
  width: 90%;
  .wordellipsis {
    max-width: 361px;
    text-overflow: ellipsis;
    white-space: nowrap;
    overflow: hidden;
  }
  li {
    position: relative;
    margin-right: 10px;
    background: #eee;
    border-radius: 9px;
    line-height: 25px;
    padding: 0px 3px;
    margin-bottom: 5px;
    display: flex;
    span {
      display: none;
      position: relative;
      border-radius: 9px;
      cursor: pointer;
    }
    &:hover {
      .del {
        display: flex;
        align-items: center;
        justify-content: center;
        width: 100%;
        height: 100%;
        background: #aaaaaa;
        color: #f2f6fc;
        border-radius: 20px;
        position: absolute;
        left: 0;
        top: 0;
      }
    }
    .del {
      display: none;
    }
  }
}
.row {
  display: flex;
  margin-bottom: 20px;
  .desc {
    display: block;
    margin: 10px 0;
  }
  .col_title {
    display: inline-block;
    width: 140px;
    text-align: right;
  }
}
</style>
