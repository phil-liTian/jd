<template>
  <div class="app-container">
    <div class="mg-box mg-main">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="inner-box">
        <el-form class="item" size="large" label-width="170px">
          <el-form-item label="站点">
            <el-select
              v-model="searchData.siteId"
              placeholder="请选择"
              style="width: 300px"
              filterable
              clearable
              @change="siteChanged"
            >
              <el-option v-for="item in siteIds" :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
          </el-form-item>
          <el-form-item class="mg-t-30">
            <el-button v-show="isHasEdiGroup" type="primary" plain size="small" @click="addGroup">新增权限组</el-button>
            <el-button v-show="checkPermission('PermissionEdit')" type="primary" plain size="small" @click="addPoint"
              >新增权限点</el-button
            >
          </el-form-item>
        </el-form>
      </div>
      <div class="inner-box">
        <div class="inner-table-box">
          <div v-for="(item, index) in permissions" :key="index" class="tab-main mg-b-20">
            <div class="tab-head">
              <strong>{{ item.desc + '【' + item.name + '】' }}</strong>
              <el-button
                v-show="checkPermission('PermissionEdit')"
                type="text"
                icon="el-icon-edit"
                @click="editGroup(item)"
                >编辑</el-button
              >
              <!-- <el-button
                v-show="checkPermission('Permission_Del')"
                type="text"
                icon="el-icon-delete"
                @click="delGroup(item)"
              >删除</el-button>-->
            </div>
            <div class="tab-body">
              <!-- <label v-for="(child, indexc) in item.children" :key="indexc">
                {{ child.desc }}
                <el-button
                  v-show="isHasEdiItem"
                  type="text"
                  icon="el-icon-edit"
                  @click="editPoint(child)"
                >编辑</el-button>

              <el-button
                  v-show="isDelPermisison"
                  type="text"
                  icon="el-icon-delete"
                  @click="delPoint(child)"
                >删除</el-button>
              </label>-->

              <el-tooltip
                v-for="(child, indexc) in item.children"
                :key="indexc"
                class="item mg-b-10"
                effect="dark"
                :content="child.desc"
                placement="top"
                @click.native="editPoint(child)"
              >
                <el-button class="functionbtn">{{ child.desc }}</el-button>
              </el-tooltip>
            </div>
          </div>
        </div>
      </div>
      <el-dialog
        title="添加权限组"
        :visible.sync="group.dialogVisible"
        width="600px"
        :before-close="handleCloseGroup"
        :close-on-click-modal="false"
      >
        <el-form ref="groupForm" :model="group.form" label-width="150px" :rules="groupRules">
          <el-form-item prop="name" label="名称：">
            <el-input v-model="group.form.name" size="small" placeholder="请输入" />
          </el-form-item>
          <el-form-item prop="desc" label="描述：">
            <el-input v-model="group.form.desc" size="small" placeholder="请输入" />
          </el-form-item>
        </el-form>
        <span slot="footer" class="dialog-footer">
          <div style="display: flex;justify-content: space-between;">
            <div>
              <el-button v-if="group.form.id" size="small" type="danger" @click="delGroup(group.form)">删 除</el-button>
            </div>
            <div>
              <el-button size="small" @click="group.dialogVisible = false">取 消</el-button>
              <el-button type="primary" size="small" @click="confirmAddGroup">确 定</el-button>
            </div>
          </div>
        </span>
      </el-dialog>
      <el-dialog
        title="添加权限点"
        :visible.sync="point.dialogVisible"
        width="600px"
        :before-close="handleClosePoint"
        :close-on-click-modal="false"
      >
        <el-form ref="pointForm" :model="point.form" label-width="150px" :rules="pointRules">
          <el-form-item prop="parentId" label="权限组：">
            <el-select
              v-model="point.form.parentId"
              placeholder="请选择"
              size="small"
              style="width: 300px"
              filterable
              clearable
            >
              <el-option v-for="item in permissions" :key="item.id" :label="item.desc" :value="item.id" />
            </el-select>
          </el-form-item>
          <el-form-item prop="name" label="名称：">
            <el-input v-model="point.form.name" size="small" placeholder="请输入" />
          </el-form-item>
          <el-form-item prop="desc" label="描述：">
            <el-input v-model="point.form.desc" size="small" placeholder="请输入" />
          </el-form-item>
        </el-form>
        <span slot="footer" class="dialog-footer">
          <div style="display: flex;justify-content: space-between;">
            <div>
              <el-button v-if="point.form.id" size="small" type="danger" @click="deletPoint">删 除</el-button>
            </div>
            <div>
              <el-button size="small" @click="point.dialogVisible = false">取 消</el-button>
              <el-button type="primary" size="small" @click="confirmAddPoint">确 定</el-button>
            </div>
          </div>
        </span>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import { Message } from 'element-ui'
import {
  getSiteListApi,
  getPermissionListApi,
  addPermissionApi,
  updatePermissionApi,
  deletePermissionApi,
} from '@/api/permission/permission'
export default {
  data() {
    return {
      state: '',
      siteIds: [],
      permissions: [],
      searchData: {},
      isHasEdiItem: true,
      isHasEdiGroup: true,
      isDelPermisison: true,
      isHasPermissionCopy: true,
      group: {
        dialogVisible: false,
        form: {
          name: '',
          desc: '',
        },
      },
      point: {
        dialogVisible: false,
        form: {
          name: '',
          desc: '',
          parentId: '',
        },
      },
      groupRules: {
        name: [{ required: true, message: '必填', trigger: 'blur' }],
        desc: [{ required: true, message: '必填', trigger: 'blur' }],
      },
      pointRules: {
        name: [{ required: true, message: '必填', trigger: 'blur' }],
        desc: [{ required: true, message: '必填', trigger: 'blur' }],
        parentId: [{ required: true, message: '必填', trigger: 'blur' }],
      },
      tagType: 'info',
    }
  },
  created() {
    if (![1, 6]?.includes(this.$store.getters.userType)) {
      this.$router.push({
        path: '/noauth',
      })
    }
    this.getSiteList()
  },
  methods: {
    async getSiteList() {
      try {
        const res = await getSiteListApi()
        if (res.d) {
          this.siteIds = res.d
        }
      } catch (e) {
        this.siteIds = []
      }
    },
    siteChanged() {
      this.getPermissionList()
    },
    async getPermissionList() {
      try {
        if (this.searchData.siteId) {
          const requestData = { siteIds: [this.searchData.siteId] }
          const res = await getPermissionListApi(requestData)
          if (res.d !== undefined && res.d.length > 0) {
            this.permissions = res.d[0].group
          } else {
            this.permissions = []
          }
        } else {
          this.permissions = []
        }
      } catch (e) {
        this.permissions = []
      }
    },
    editGroup(row) {
      this.group.form = {
        name: row.name,
        desc: row.desc,
        id: row.id,
      }
      this.group.dialogVisible = true
    },
    delGroup(row) {
      this.$confirm('此操作将永久删除该权限组, 是否继续?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          this.group.dialogVisible = false
          this.delPermission(row.id)
        })
        .catch(() => {
          this.$message({
            type: 'info',
            message: '已取消删除',
          })
        })
    },
    delPoint(row) {
      this.$confirm('此操作将永久删除该权限点, 是否继续?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          this.point.dialogVisible = false
          this.delPermission(row.id)
        })
        .catch(() => {
          this.$message({
            type: 'info',
            message: '已取消删除',
          })
        })
    },
    // 删除权限点
    deletPoint(row) {
      console.log(this.point.form)
      this.$confirm('此操作将永久删除该权限点, 是否继续?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
      })
        .then(() => {
          console.log(this.point.form)
          this.point.dialogVisible = false
          this.delPermission(this.point.form.id)
        })
        .catch(() => {
          this.$message({
            type: 'info',
            message: '已取消删除',
          })
        })
    },

    editPoint(row) {
      this.point.form = {
        name: row.name,
        desc: row.desc,
        id: row.id,
        parentId: row.parentId,
      }
      this.point.dialogVisible = true
    },
    addGroup() {
      this.group.form = {}
      if (!this.searchData.siteId) {
        Message({
          message: '请选择站点',
          type: 'error',
          duration: 2 * 1000,
        })
      } else {
        this.group.dialogVisible = true
      }
    },
    async delPermission(id) {
      const res = await deletePermissionApi(id)
      if (res.m === 1) {
        Message({
          message: '删除成功',
          type: 'success',
          duration: 2 * 1000,
        })
        this.getPermissionList()
      }
    },
    async addPermission(data) {
      const res = await addPermissionApi(data)
      if (res.m === 1) {
        Message({
          message: '添加成功',
          type: 'success',
          duration: 2 * 1000,
        })
        this.group.dialogVisible = false
        this.point.dialogVisible = false
        this.getPermissionList()
        this.group.form = {}
        this.point.form = {}
      }
    },
    async updatePermission(id, data) {
      const res = await updatePermissionApi(id, data)
      if (res.m === 1) {
        Message({
          message: '修改成功',
          type: 'success',
          duration: 2 * 1000,
        })
        this.group.dialogVisible = false
        this.point.dialogVisible = false
        this.getPermissionList()
        this.group.form = {}
        this.point.form = {}
      }
    },
    async confirmAddGroup() {
      this.$refs.groupForm.validate((val) => {
        if (val) {
          if (!this.group.form.id) {
            const requestform = {
              siteId: this.searchData.siteId,
              name: this.group.form.name,
              desc: this.group.form.desc,
            }
            this.addPermission(requestform)
          } else {
            const requestform = {
              name: this.group.form.name,
              desc: this.group.form.desc,
            }
            this.updatePermission(this.group.form.id, requestform)
          }
        }
      })
    },
    async confirmAddPoint() {
      this.$refs.pointForm.validate((val) => {
        if (val) {
          if (!this.point.form.id) {
            const requestform = {
              siteId: this.searchData.siteId,
              name: this.point.form.name,
              desc: this.point.form.desc,
              parentId: this.point.form.parentId,
            }
            this.addPermission(requestform)
          } else {
            const requestform = {
              name: this.point.form.name,
              desc: this.point.form.desc,
              parentId: this.point.form.parentId,
            }
            this.updatePermission(this.point.form.id, requestform)
          }
        }
      })
    },
    addPoint() {
      this.point.form = {}
      if (!this.searchData.siteId) {
        Message({
          message: '请选择站点',
          type: 'error',
          duration: 2 * 1000,
        })
      } else {
        this.point.dialogVisible = true
      }
    },
    handleCloseGroup() {
      this.group.dialogVisible = false
    },
    handleClosePoint() {
      this.point.dialogVisible = false
    },
    select() {
      if (this.tagType === 'info') {
        this.tagType = ''
      } else {
        this.tagType = 'info'
      }
    },
  },
}
</script>

<style lang="scss" scoped>
.mg-main {
  .title {
    line-height: 60px;
    padding: 0 20px;
    font-size: 18px;
  }
  .border-bot {
    border-bottom: 1px solid #ccc;
  }
  .inner-box {
    padding: 20px;
    font-size: 14px;
  }
  ::v-deep .el-dialog__header {
    border-bottom: 1px solid #eee;
  }
  ::v-deep .el-dialog__footer {
    border-top: 1px solid #eee;
  }
  .inner-table-box {
    .tab-main {
      border: 1px solid #dcdfe6;
      border-radius: 2px;
    }
    .tab-head {
      line-height: 40px;
      padding: 0 20px;
      background: #f5f7fa;
      border-bottom: 1px solid #dcdfe6;
      strong {
        margin-right: 10px;
      }
    }
    .tab-body {
      padding: 20px;
      .functionbtn {
        margin-left: 0px;
        margin-right: 10px;
      }
    }
  }
}
</style>
