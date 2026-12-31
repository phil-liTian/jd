<template>
  <div v-if="role" style="z-index:100" v-loading.fullscreen.lock="loading" element-loading-background="rgba(0, 0, 0, 0.8)" class="addOrEditRole">
    <div class="page-title">
      <h2>{{ title }}</h2>
    </div>
    <div class="page-main">
      <div class="step-main">
        <label> <i class="red-icon">*</i> 角色名称 : </label>
        <el-input v-model="role.name" placeholder="30字以内" maxlength="30" size="small" />
      </div>
      <div class="step-main">
        <label>角色描述 :</label>
        <el-input v-model="role.desc" placeholder="30字以内" maxlength="30" size="small" />
      </div>
      <div class="step-main">
        <label> <i class="red-icon">*</i>适用项目 : </label>
        <div class="step-right">
          <el-select v-model="role.projectID" filterable size="small" :disabled="!!roleId" @change="onChangeProject()">
            <el-option v-for="item in projects" :key="item.id" :value="item.id" :label="item.name" />
          </el-select>
        </div>
      </div>
      <div class="step-main">
        <label> <i class="red-icon">*</i>添加权限 : </label>
        <div class="step-right">
          <div v-for="(l, index) in points" :key="index" class="system">
            <h3 @click="switchSystem(l, index)" v-show="!l.system.includes('BI1.0')">
              <span v-text="l.system" />
              <i :class="l.open ? 'el-icon-arrow-up' : 'el-icon-arrow-down'" />
            </h3>
            <template>
              <div :key="key1" v-show="l.open && !l.system.includes('BI1.0')" class="system-box2">
                <div v-for="(g, gidx) in l.points" :key="gidx" class="groupitem">
                  <h3>
                    <el-checkbox v-model="g.checkAll" :indeterminate="g.isIndeterminate" @change="onChangeGroup(g)">{{ g.group }}</el-checkbox>
                  </h3>
                  <div class="group-r">
                    <div v-for="(c, cidx) in g.points" :key="cidx" class="categoryitem">
                      <h4>{{ c.category }}</h4>
                      <ul>
                        <li v-for="(t, tidx) in c.points" :key="tidx">
                          <el-checkbox v-model="t.checked" @change="onChangPoint(g)">{{ t.name }}</el-checkbox>
                        </li>
                      </ul>
                    </div>
                  </div>
                </div>
              </div>
            </template>
          </div>
        </div>
      </div>
    </div>
    <div class="footerbtn">
      <el-button size="small" @click="onClose">返回</el-button>
      <el-button v-if="canSave()" type="primary" size="small" @click="onSave">保存</el-button>
    </div>
  </div>
</template>
<script>
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
import { getRole, getProjectList, getRolePoints, updateRole, addRole } from '@/api/api'
export default {
  name: 'AddOrEditRole',
  data() {
    var vm = this
    return {
      points: [],
      role: null,
      key1: 1,
      roleId: this.$route.params.roleId,
      loading: false,
      projects: [],
      get title() {
        return vm.roleId ? '编辑角色' : '新增角色'
      },
      rules: {
        name: [
          {
            validator: function(rule, value, callback) {
              if (!value || value === '' || value.trim().length == 0) {
                return callback(new Error('请输入用户名称'))
              }
              callback()
            },
            required: true,
            message: '请输入用户名称',
            trigger: 'blur',
          },
        ],
        projects: [
          {
            validator: function(rule, value, callback) {
              if (!value) {
                return callback(new Error('请选择项目'))
              }
              callback()
            },
            required: true,
            message: '请选择项目',
            trigger: 'blur',
          },
        ],
        roles: [
          {
            validator: function(rule, value, callback) {
              if (!value) {
                return callback(new Error('请选择项角色'))
              }
              callback()
            },
            required: true,
            message: '请选择项角色',
            trigger: 'blur',
          },
        ],
      },
    }
  },
  computed: {
    ...mapState({
      userInfo: state => state.userInfo,
    }),
  },
  created() {
    this.init()
  },
  methods: {
    async init() {
      this.loading = true
      if (this.roleId) {
        await this.getRole()
      } else {
        await this.getOwnProjects()
      }
      await this.getRolePoints()
      this.loading = false
    },

    canSave() {
      if (this.userInfo.isSuperAdmin) {
        return true
      }
      if (this.role.projectID == -1) {
        return false
      }
      if (this.roleId) {
        return this.$commJs._point('后台_角色管理_编辑')
      } else {
        return this.$commJs._point('后台_角色管理_新增')
      }
    },

    onChangeProject() {
      this.getRolePoints()
    },

    onChangeGroup(g) {
      g.points.forEach(x => {
        x.points.forEach(c => {
          c.checked = g.checkAll
        })
      })
      g.isIndeterminate = false
      this.points = JSON.parse(JSON.stringify(this.points))
    },

    onChangPoint(g) {
      g.isIndeterminate = g.points.some(x => x.points.some(y => y.checked)) && !g.points.every(x => x.points.every(y => y.checked))
      g.checkAll = g.points.every(x => x.points.every(y => y.checked))
      this.points = JSON.parse(JSON.stringify(this.points))
    },

    async getRole() {
      let res = await getRole(this.roleId)
      let { desc, id, name, projectID, points, projectName } = res.data
      this.role = { desc, roleID: id, name, projectID, points }
      if (projectID == -1) {
        this.projects.unshift({ id: -1, name: '通用' })
      } else {
        this.projects.unshift({ id: projectID, name: projectName })
      }
    },

    async getOwnProjects() {
      let res = await getProjectList()
      res.data.forEach(x => (x.name = `${x.name}(${x.id})`))
      if (this.userInfo.isSuperAdmin) {
        res.data.unshift({ id: -1, name: '通用' })
      }
      this.projects = res.data.filter(x => x.id != 1)
      this.role = {
        projectID: this.projects[0].id,
      }
    },

    async getRolePoints() {
      this.key1++
      let res = await getRolePoints(this.role.projectID)
      if (this.roleId) {
        res.data.forEach(system => {
          system.open = true
          system.points.forEach(group => {
            group.points.forEach(category => {
              category.points.forEach(point => {
                point.checked = this.role.points.includes(point.code)
              })
            })
            group.isIndeterminate = group.points.some(x => x.points.some(y => y.checked)) && !group.points.every(x => x.points.every(y => y.checked))
            group.checkAll = group.points.every(x => x.points.every(y => y.checked))
          })
        })
      } else {
        res.data.forEach(system => {
          system.open = true
          system.points.forEach(group => {
            group.isIndeterminate = false
            group.checkAll = false
          })
        })
      }
      this.points = res.data
    },

    switchSystem(item, idx) {
      this.points[idx].open = !item.open
    },

    async onSave() {
      let codes = []
      this.points.forEach(system => {
        system.points.forEach(group => {
          group.points.forEach(category => {
            let checkedCodes = category.points.filter(x => x.checked).map(x => x.code)
            checkedCodes.forEach(x => codes.push(x))
          })
        })
      })
      this.role.points = codes
      if (!this.role.name || this.role.name.trim().length == 0) {
        this.$message.error('请输入角色名称')
        return
      }
      if (codes.length == 0) {
        this.$message.error('请添加权限')
        return
      }
      if (this.roleId) {
        await updateRole(this.role)
      } else {
        await addRole(this.role)
      }
      this.$message.success('保存成功')
      this.$router.push({ path: `${BI_config.manageProxy}/manage/permissions/roles` })
    },

    onClose() {
      this.$router.push({ path: `${BI_config.manageProxy}/manage/permissions/roles` })
    },
  },
}
</script>
<style lang="scss" scoped>
.addOrEditRole {
  .page-main {
    margin-top: 15px;
    padding: 20px 15px;
    background: #fff;
    .step-main {
      padding-left: 65px;
      margin-bottom: 20px;
      &:after {
        content: '';
        display: block;
        height: 0;
        clear: both;
        visibility: hidden;
      }
      > label {
        width: 65px;
        font-size: 14px;
        color: #333;
        line-height: 32px;
        margin-right: 10px;
        float: left;
        position: relative;
        i {
          position: absolute;
          top: 0;
          left: -10px;
          line-height: 38px;
          color: red;
          font-size: 20px;
          list-style: none;
          font-style: normal;
        }
      }
      .el-input {
        width: 300px;
      }
      .step-right {
        float: left;
        width: calc(100% - 75px);
        .el-select {
          display: block;
          width: 300px;
        }
        .system {
          margin-bottom: 20px;
          > h3 {
            border-bottom: 1px solid lavender;
            span {
              font-weight: normal;
              font-size: 14px;
              line-height: 32px;
              position: relative;
              display: inline-block;
              text-decoration: none;
              padding: 0 10px;
              z-index: 1;
              &::after {
                content: '';
                position: absolute;
                top: 0;
                left: 0;
                right: 0;
                bottom: 0;
                background: lavender;
                transform: perspective(15px) scale(1, 1) rotateX(4deg);
                -webkit-transform: perspective(15px) scale(1, 1) rotateX(4deg);
                z-index: -1;
                transform-origin: left;
                -webkit-transform-origin: left;
                border-radius: 5px 5px 0 0;
              }
            }
            i {
              float: right;
              cursor: pointer;
              line-height: 32px;
              margin-right: 10px;
            }
          }
          .system-box2 {
            border: 1px solid #ebeef5;
            border-top: 0;
            .groupitem {
              border-bottom: 1px solid #ebeef5;
              display: flex;
              align-items: center;
              &:last-of-type {
                border-bottom: 0;
              }
              > h3 {
                width: 100px;
                text-align: center;
                font-weight: normal;
                line-height: 32px;
                .el-checkbox {
                  margin-right: 5px;
                }
              }
              .group-r {
                width: 100%;
                border-left: 1px solid #ebeef5;
                padding: 10px;
                .categoryitem {
                  padding: 10px 0;
                  h4 {
                    margin-bottom: 5px;
                  }
                  ul {
                    overflow: hidden;
                    li {
                      float: left;
                      width: 25%;
                      margin: 5px 0;
                    }
                  }
                }
              }
            }
          }
        }
      }
      .step-foot {
        margin-top: 40px;
      }
    }
  }
  .btns {
    display: flex;
    justify-content: center;
  }
  .footerbtn {
    margin-top: 300px;
    padding-top: 300px;
    width: calc(100% - 280px);
    position: fixed;
    bottom: 0;
    z-index: 99;
    text-align: center;
    padding: 9px 5px;
    background-color: #fff;
    border-top: 1px solid rgba(170, 170, 170, 0.3);
    transition: bottom 0.3s ease 0s;
    box-shadow: 0 0 8px 0 rgb(136 152 170 / 15%);
  }
}
</style>
<style lang="scss">
.addOrEditRole {
}
</style>
