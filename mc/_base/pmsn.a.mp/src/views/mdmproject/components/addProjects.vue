<template>
  <div v-if="!projects.some((x) => x.projectID == -1)" class="addProject">
    <el-dialog append-to-body :close-on-click-modal="false" title="添加项目" :visible.sync="dialogVisible" :before-close="close" width="65%">
      <div class="addProjectmain" v-loading.fullscreen.lock="loading" element-loading-background="rgba(0, 0, 0, 0.8)">
        <div class="top">
          <el-input
            v-model="keywordSearch"
            type="textarea"
            :rows="5"
            placeholder="请输入项目ID或项目ID、项目名称或项目名称关键字（支持批量搜索，每个项目一行）"
            @input="onInput"
          />
        </div>
        <div class="projectCheck">
          <el-checkbox v-show="canVisitAllProject" v-model="checkAllProject" @change="handleAll()">
            <b>全部项目(包括后续新增项目)</b>
          </el-checkbox>
          <el-checkbox v-show="!checkAllProject" v-model="checkAll" :indeterminate="isIndeterminate" @change="handleCheckAllChange">
            <b>全选</b>
          </el-checkbox>
          <el-checkbox-group
            v-show="!checkAllProject"
            v-infinite-scroll="load"
            infinite-scroll-distance="400"
            v-model="stateCheckedids"
            @change="handleCheckedProjectsChange"
          >
            <el-checkbox :style="{ '--width': checkbox__label_with }" v-for="item in projectShowList" :key="item.id" :label="item.id" :title="item.name">
              <el-tooltip v-if="item.isLgMaxWidth" class="item" effect="dark" :content="`${item.name}(${item.id})`" placement="top-start">
                <span>{{ item.name }}({{ item.id }})</span>
              </el-tooltip>
              <span v-else>{{ item.name }}({{ item.id }})</span>
            </el-checkbox>
          </el-checkbox-group>
        </div>
      </div>
      <div slot="footer" class="dialog-footer">
        <el-button size="small" @click="close">取 消</el-button>
        <el-button size="small" type="primary" @click="save">确 定</el-button>
      </div>
    </el-dialog>
    <div class="addProject_btn">
      <el-button type="text" @click="open">+添加项目</el-button>
    </div>
  </div>
</template>

<script>
import { getProjectmallrelations } from '@/api/mdmproject/index'
export default {
  name: 'AddProjects',
  props: {
    projects: {
      type: Array,
      default: function() {
        return []
      },
    },
    checkedids: {
      type: Array,
      default: function() {
        return []
      },
    },
    canVisitAllProject: {
      type: Boolean,
      default: function() {
        return false
      },
    },
  },
  data() {
    return {
      dialogVisible: false,
      keywordSearch: '', //关键字
      projectfilterList: [],
      projectmallrelations: [],
      checkAllProject: false,
      checkAll: false,
      isIndeterminate: false,
      stateCheckedids: [...this.checkedids],
      timer: null,
      page: 1,
      loading: false,
    }
  },
  watch: {
    checkedids: {
      handler() {
        this.stateCheckedids = [...this.checkedids]
      },
      deep: true,
      immediate: true,
    },
  },
  computed: {
    //宽度
    checkbox__label_with: function() {
      let maxWidth = 250
      let list = this.projects.map((x) => {
        let width = this.getWordsWidth(`${x.name}(${x.id})`)
        x.isLgMaxWidth = width > maxWidth
        return width
      })
      let max = Math.max(...list)
      return max > maxWidth ? maxWidth + 'px' : max + 'px'
    },
    projectShowList: function() {
      return this.projectfilterList.slice(0, this.page * 100)
    },
    stateProjects: function() {
      let projects = this.projects.map((x) => {
        let malls = this.projectmallrelations.find((p) => p.projectID == x.id)?.malls || []
        let strs = malls.map((m) => `${m.entityID}::#::${m.name}`)
        let joinkey = `${x.id}::#:::${x.name}:::#::${strs.join('::#::')}`
        return { id: x.id, name: x.name, joinkey }
      })
      return projects
    },
  },
  async created() {
    this.loading = true
    let res = await getProjectmallrelations()
    this.projectmallrelations = res.data
    this.loading = false
  },

  methods: {
    async open() {
      this.loading = true
      this.$forceUpdate()
      setTimeout(() => {
        this.loading = false
      }, 2000)
      this.page = 1
      this.stateCheckedids = [...this.checkedids]
      this.checkAllProject = this.stateCheckedids.some((x) => x == -1)
      this.onInput()
      this.refreshAllCheckStatus()
      this.dialogVisible = true
    },
    close() {
      this.dialogVisible = false
    },
    load() {
      this.page++
    },
    onInput() {
      if (this.timer != null) clearTimeout(this.timer)
      let self = this
      self.timer = setTimeout(() => {
        let nameItems = (this.keywordSearch || '').split('\n').filter((x) => x)
        this.stateProjects.forEach((x) => {
          x.selected = this.stateCheckedids.includes(x.id)
        })
        if (nameItems.length == 0) {
          this.projectfilterList = this.stateProjects
        } else {
          this.projectfilterList = this.stateProjects.filter((x) => nameItems.some((y) => x.joinkey.includes(y)))
        }
        this.refreshAllCheckStatus()
      }, 1000)
    },

    //获取文字宽度
    getWordsWidth: (v) => {
      let $span = document.createElement('span')
      document.body.appendChild($span)
      $span.innerText = v
      let w = $span.offsetWidth + 15
      document.body.removeChild($span)
      return w
    },

    handleCheckAllChange() {
      if (this.checkAll) {
        this.projectfilterList.forEach((p) => {
          p.selected = true
          if (!this.stateCheckedids.includes(p.id)) {
            this.stateCheckedids.push(p.id)
          }
        })
      } else {
        this.projectfilterList.forEach((p) => {
          p.selected = false
          var i = this.stateCheckedids.indexOf(p.id)
          if (i > -1) {
            this.stateCheckedids.splice(i, 1)
          }
        })
      }
      this.isIndeterminate = false
    },

    handleCheckedProjectsChange() {
      this.refreshAllCheckStatus()
    },

    handleAll() {
      if (this.checkAllProject) {
        this.stateCheckedids = [-1]
      } else {
        this.stateCheckedids = []
      }
      this.isIndeterminate = false
      this.checkAll = false
    },

    refreshAllCheckStatus() {
      let selectedcount = this.projectfilterList.filter((x) => this.stateCheckedids.some((y) => y == x.id)).length
      this.isIndeterminate = selectedcount > 0 && selectedcount < this.projectfilterList.length
      this.checkAll = selectedcount == this.projectfilterList.length && selectedcount > 0
    },

    save() {
      this.$emit('addProject', this.stateCheckedids)
      this.dialogVisible = false
    },
  },
}
</script>

<style lang="scss">
.addProject {
  .addProject_btn {
    .el-button {
      line-height: 20px;
    }
  }
}
.addProjectmain {
  .top {
  }

  .projectCheck {
    margin-top: 15px;

    > .el-checkbox {
      margin-bottom: 5px;
    }

    .el-checkbox-group {
      max-height: 250px;
      overflow-y: scroll;

      .el-checkbox {
        margin-left: 0;
        margin-right: 10px;
        float: left;
        line-height: 28px;

        .el-checkbox__input {
        }

        .el-checkbox__label {
          width: var(--width);
          height: 22px;
          vertical-align: middle;
          overflow: hidden;
          text-overflow: ellipsis;
        }
      }
    }
  }
}
</style>
