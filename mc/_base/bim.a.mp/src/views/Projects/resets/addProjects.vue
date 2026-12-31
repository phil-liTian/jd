<template>
  <div class="project_list">
    <div v-if="!dialogVisible" class="projects" infinite-scroll-distance="200" v-infinite-scroll="load2">
      <div v-for="(p, i) in projectIDShowList" :key="i" class="apply-item">
        <span class="wordellipsis">{{ projectJson[p] || p }}<i @click="delProject(i)"/></span>
      </div>
    </div>
    <el-dialog
      :close-on-click-modal="false"
      title="添加项目"
      append-to-body
      custom-class="track_addProject_dialog"
      :visible.sync="dialogVisible"
      :destroy-on-close="true"
      :before-close="close"
      width="65%"
    >
      <div class="addProjectmain" v-loading.fullscreen.lock="loading" element-loading-background="rgba(0, 0, 0, 0.8)">
        <div class="top">
          <el-input
            v-model="keywordSearch"
            type="textarea"
            :rows="5"
            placeholder="请输入项目ID 或 项目名称关键字（支持批量搜索，每个项目一行）"
            @input="onInput"
          />
        </div>
        <div class="projectCheck">
          <el-checkbox v-if="!checkAllProject" v-model="checkAll" :indeterminate="isIndeterminate" @change="handleCheckAllChange">
            <b>全选</b>
          </el-checkbox>
          <el-checkbox-group
            v-if="!checkAllProject"
            infinite-scroll-distance="400"
            v-infinite-scroll="load"
            v-model="stateCheckedids"
            @change="handleCheckedProjectsChange"
          >
            <el-checkbox :style="{ '--width': checkbox__label_with }" v-for="item in projectShowList" :key="item.id" :label="item.id" :title="item.name">
              <el-tooltip v-if="item.isLgMaxWidth" class="item" effect="dark" :content="`${item.name}`" placement="top-start">
                <span>{{ item.name }}</span>
              </el-tooltip>
              <span v-else>{{ item.name }}</span>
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
export default {
  name: 'AddProjects',
  props: {
    projects: {
      type: Array,
      default: function() {
        return []
      },
    },
    projectids: {
      type: Array,
      default: function() {
        return []
      },
    },
  },
  data() {
    return {
      dialogVisible: false,
      keywordSearch: '', //关键字
      projectfilterList: [],
      checkAllProject: false,
      checkAll: false,
      isIndeterminate: false,
      stateCheckedids: [],
      stateProjects: [],
      timer: null,
      page: 1,
      page2: 1,
      loading: true,
    }
  },

  computed: {
    projectShowList: function() {
      return this.projectfilterList.slice(0, this.page * 100)
    },
    projectIDShowList: function() {
      return this.projectids.slice(0, this.page2 * 100)
    },
    projectJson: function() {
      let json = {}
      this.projects.forEach(x => {
        json[x.id] = x.name
      })
      return json
    },
    //宽度
    checkbox__label_with: function() {
      let maxWidth = 250
      let list = this.projects.map(x => {
        let width = this.getWordsWidth(`${x.name}`)
        x.isLgMaxWidth = width > maxWidth
        return width
      })
      let max = Math.max(...list)
      return max > maxWidth ? maxWidth + 'px' : max + 'px'
    },
  },

  async created() {},

  methods: {
    async open() {
      this.loading = true
      setTimeout(() => {
        this.loading = false
      }, 2000)
      this.stateCheckedids = [...this.projectids]
      this.stateProjects = this.projects.map(x => ({ id: x.id, name: x.name }))
      this.page = 1
      this.page2 = 1
      this.checkAllProject = this.stateCheckedids.some(x => x == -1)
      this.onInput()
      this.refreshAllCheckStatus()
      this.dialogVisible = true
    },

    close() {
      this.dialogVisible = false
      this.stateCheckedids = [...this.projectids]
      this.stateProjects = this.projects.map(x => ({ id: x.id, name: x.name }))
    },

    load() {
      this.page++
    },

    load2() {
      this.page2++
    },

    onInput() {
      if (this.timer != null) clearTimeout(this.timer)
      let self = this
      self.timer = setTimeout(() => {
        let nameItems = (this.keywordSearch || '').split('\n').filter(x => x)
        this.stateProjects.forEach(x => {
          x.selected = this.stateCheckedids.includes(x.id)
        })
        if (nameItems.length == 0) {
          this.projectfilterList = this.stateProjects
        } else {
          this.projectfilterList = this.stateProjects.filter(x => {
            return nameItems.some(y => x.name.includes(y))
          })
        }
        this.refreshAllCheckStatus()
      }, 1000)
    },

    //获取文字宽度
    getWordsWidth: v => {
      let $span = document.createElement('span')
      document.body.appendChild($span)
      $span.innerText = v
      let w = $span.offsetWidth + 15
      document.body.removeChild($span)
      return w
    },

    handleCheckAllChange() {
      if (this.checkAll) {
        this.projectfilterList.forEach(p => {
          p.selected = true
          if (!this.stateCheckedids.includes(p.id)) {
            this.stateCheckedids.push(p.id)
          }
        })
      } else {
        this.projectfilterList.forEach(p => {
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
      let selectedcount = this.projectfilterList.filter(x => this.stateCheckedids.some(y => y == x.id)).length
      this.isIndeterminate = selectedcount > 0 && selectedcount < this.projectfilterList.length
      this.checkAll = selectedcount == this.projectfilterList.length && selectedcount > 0
    },

    delProject(i) {
      this.$emit('delProject', i)
    },

    save() {
      this.$emit('addProject', this.stateCheckedids)
      this.dialogVisible = false
    },
  },
}
</script>
<style lang="scss" scoped>
.projects {
  line-height: 32px;
  display: flex;
  flex-wrap: wrap;
  .apply-item {
    display: inline-block;
    margin-right: 10px;
    span {
      display: inline-block;
      border-radius: 20px;
      background: #e9f3ff;
      border: 1px solid #cdd6e1;
      font-size: 14px;
      color: #666;
      padding: 0 10px;
      height: 32px;
      line-height: 30px;
      position: relative;
      cursor: pointer;
      text-overflow: ellipsis;
      i {
        display: none;
        position: absolute;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        text-align: center;
        line-height: 100%;
        border-radius: 30px;
        background: #929daa;
        border: 1px solid #929daa;
        color: #fff;
        &::before {
          content: '删除';
          line-height: 30px;
          font-size: 14px;
        }
      }
      &:hover {
        i {
          display: block;
        }
      }
    }
  }
  .addInput {
    display: inline-block;
    width: 330px;
    margin-right: 10px;
  }
  max-height: 200px;
  overflow-y: scroll;
}
</style>
<style lang="scss">
.track_addProject_dialog {
  .addProjectmain {
    .top {
    }
    .projectCheck {
      margin-top: 15px;
      > .el-checkbox {
        margin-bottom: 5px;
      }
      .el-checkbox-group {
        max-height: 300px;
        overflow-y: scroll;
        .el-checkbox {
          margin-left: 0;
          margin-right: 10px;
          float: left;
          line-height: 24px;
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
  .addProject_btn {
    .el-button {
      line-height: 20px;
    }
  }
}
</style>
