<template>
  <div class="app-container">
    <el-form
      class="lz-query-criteria"
      :label-width="80"
      status-icon
      ref="listQuery"
      @submit.prevent
      :model="listQuery">
      <el-form-item label="角色名称">
        <el-input v-clearEmoij v-model.trim="listQuery.name" placeholder="请输入角色名称" maxlength="30" clearable />
      </el-form-item>
      <div style="display: flex; margin-left: 20px">
        <el-button v-permission="['GET /admin/role/list']" class="filter-item" type="primary" @click="handleFilter">查询</el-button>
        <el-button @click="resetForm">重置</el-button>

        <el-button v-permission="['POST /admin/role/create']" class="filter-item" type="primary" @click="handleCreate">添加角色</el-button>
      </div>

    </el-form>

    <!-- 查询和其他操作 -->
    <!--    <div class="filter-container">-->
    <!--      <el-input v-clearEmoij v-model.trim="listQuery.name" clearable class="filter-item" style="width: 200px;" placeholder="请输入角色名称" maxlength="30" />-->
    <!--      <el-button v-permission="['GET /admin/role/list']" class="filter-item" type="primary" @click="handleFilter">查找</el-button>-->
    <!--      <el-button v-permission="['POST /admin/role/create']" class="filter-item" type="primary" @click="handleCreate">添加</el-button>-->
    <!--    </div>-->

    <!-- 查询结果 -->
    <el-table v-loading="listLoading" :data="list" element-loading-text="正在查询中。。。" border fit highlight-current-row>
      <el-table-column align="center" label="角色名称" prop="name" />

      <el-table-column align="center" label="说明" prop="desc">
        <template v-slot="scope">
          <span>{{ scope.row.desc ? scope.row.desc : '--' }}</span>
        </template>
      </el-table-column>

      <el-table-column align="center" label="创建时间" prop="addTime" />

      <el-table-column align="center" label="操作" class-name="small-padding fixed-width">
        <template v-slot="scope">
          <el-button v-permission="['POST /admin/role/update']" type="primary" size="small" @click="handleUpdate(scope.row)">编辑</el-button>
          <el-button v-permission="['POST /admin/role/delete']" type="danger" size="small" @click="handleDelete(scope.row)">删除</el-button>
          <el-button v-permission="['POST /admin/role/permissions']" type="primary" size="small" @click="handlePermission(scope.row)">分配权限</el-button>
        </template>
      </el-table-column>
    </el-table>

    <pagination v-show="total > 0" :total="total" v-model:current-page="listQuery.page" v-model:page-size="listQuery.limit" @pagination="getList" />

    <!-- 添加或修改对话框 -->
    <lz-dialog :title="textMap[dialogStatus]" v-model="dialogFormVisible">
      <el-form ref="dataForm" :rules="rules" :model="dataForm" status-icon label-position="left" label-width="100px" style="width: 400px; margin-left:50px;">
        <el-form-item label="角色名称" prop="name">
          <el-input v-clearEmoij v-model.trim="dataForm.name" maxlength="15" placeholder="请输入角色名称" show-word-limit />
        </el-form-item>
        <el-form-item label="角色说明" prop="desc">
          <el-input type="textarea" v-clearEmoij v-model.trim="dataForm.desc" maxlength="100" show-word-limit />
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogFormVisible = false">取消</el-button>
        <el-button v-if="dialogStatus == 'create'" type="primary" @click="createData">确定</el-button>
        <el-button v-else type="primary" @click="updateData">确定</el-button>
      </div>
    </lz-dialog>
    <!-- 权限配置对话框 -->
    <lz-dialog v-model="permissionDialogFormVisible" title="分配权限">
      <el-tree
        ref="tree"
        :data="systemPermissions"
        :default-checked-keys="assignedPermissions"
        show-checkbox
        node-key="id"
        highlight-current>
        <template #default="{ node, data }">
          <div class="custom-tree-node">
            <span>{{ data.label }}</span>
          </div>
          <!-- <el-tag v-if="data.api" type="success" size="small">{{ data.api }}</el-tag> -->
        </template>
      </el-tree>
      <template #footer>
        <div style="display:flex; justify-content: center">
          <el-button type="primary" @click="updatePermission">确定</el-button>
          <el-button @click="permissionDialogFormVisible = false">取消</el-button>
        </div>
      </template>
    </lz-dialog>
  </div>
</template>
<style scoped lang="scss">
.addNew_btn {
  display: flex;
  margin: 10px 20px 20px 10px;
}
</style>

<script>
import { listRole, createRole, updateRole, deleteRole, getPermission, updatePermission } from '@/api/role';

export default {
  name: 'Role',
  data() {
    return {
      list: null,
      total: 0,
      listLoading: true,
      listQuery: {
        page: 1,
        limit: 20,
        name: undefined,
        sort: 'add_time',
        order: 'desc',
      },
      dataForm: {
        id: undefined,
        name: undefined,
        desc: undefined,
      },
      dialogFormVisible: false,
      dialogStatus: 'create',
      textMap: {
        update: '编辑角色',
        create: '新建角色',
      },
      rules: {
        name: [
          {
            required: true,
            message: '角色名称不能为空',
            trigger: 'blur',
          },
        ],
      },
      permissionDialogFormVisible: false,
      systemPermissions: null,
      assignedPermissions: null,
      permissionForm: {
        roleId: undefined,
        permissions: [],
      },
    };
  },
  created() {
    this.getList();
  },
  methods: {
    getList() {
      this.listLoading = true;
      listRole(this.listQuery)
        .then((response) => {
          this.list = response.data.data.list;
          this.total = response.data.data.total;
          this.listLoading = false;
        })
        .catch(() => {
          this.list = [];
          this.total = 0;
          this.listLoading = false;
        });
    },
    handleFilter() {
      this.listQuery.page = 1;
      this.getList();
    },
    resetForm() {
      this.listQuery.name = '';
      this.listQuery.page = 1;
      this.getList();
    },
    handleCreate() {
      this.dataForm.id = undefined;
      this.dataForm.name = undefined;
      this.dataForm.desc = undefined;
      this.dialogStatus = 'create';
      this.dialogFormVisible = true;
      this.$nextTick(() => {
        this.$refs.dataForm.clearValidate();
      });
    },
    createData() {
      this.$refs.dataForm.validate((valid) => {
        if (valid) {
          createRole(this.dataForm)
            .then((response) => {
              this.list.unshift(response.data.data);
              this.dialogFormVisible = false;
              this.getList();
              ElMessage.success({
                title: '成功',
                message: '添加角色成功',
              });
            })
            .catch((response) => {
              ElMessage.error({
                title: '失败',
                message: response.data.errmsg,
              });
            });
        }
      });
    },
    handleUpdate(row) {
      this.dataForm = { ...row };
      this.dialogStatus = 'update';
      this.dialogFormVisible = true;
      this.$nextTick(() => {
        this.$refs.dataForm.clearValidate();
      });
    },
    updateData() {
      this.$refs.dataForm.validate((valid) => {
        if (valid) {
          updateRole(this.dataForm)
            .then(() => {
              for (const v of this.list) {
                if (v.id === this.dataForm.id) {
                  const index = this.list.indexOf(v);
                  this.list.splice(index, 1, this.dataForm);
                  break;
                }
              }
              this.dialogFormVisible = false;
              ElMessage.success({
                title: '成功',
                message: '更新管理员成功',
              });
              this.getList();
            })
            .catch((response) => {
              ElMessage.error({
                title: '失败',
                message: response.data.errmsg,
              });
            });
        }
      });
    },
    handleDelete(row) {
      ElMessageBox.confirm('是否确认删除该角色?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          deleteRole(row)
            .then((response) => {
              ElMessage.success({
                title: '成功',
                message: '删除角色成功',
              });
              this.getList();
            })
            .catch((response) => {
              ElMessage.error({
                title: '失败',
                message: response.data.errmsg,
              });
            });
        });
    },
    handlePermission(row) {
      this.permissionForm.roleId = row.id;
      this.assignedPermissions = [];

      getPermission({ roleId: row.id })
        .then((response) => {
          this.assignedPermissions = response.data.data.assignedPermissions;
          this.systemPermissions = response.data.data.systemPermissions;
          this.permissionDialogFormVisible = true;

          //以下几个菜单权限是商家端使用的，交投端手动去掉
          this.systemPermissions.forEach((item) => {
            this.systemPermissions = this.systemPermissions.filter(item => item.id !== '退款管理' && item.id !== '订单管理' && item.id !== '商品管理');
            if (item.id == '系统管理') {
              item.children = item.children.filter(item0 => item0.id !== '店员账号管理' && item0.id !== '店员角色管理');
            }
          });
        })
        .catch((response) => {
          if (response.data.errno < 501 || response.data.errno > 506) {
            ElMessage.error({
              title: '失败',
              message: response.data.errmsg,
            });
          }
        });
    },
    updatePermission() {
      this.permissionForm.permissions = this.$refs.tree.getCheckedKeys(true);
      updatePermission(this.permissionForm)
        .then((response) => {
          this.permissionDialogFormVisible = false;
          ElMessage.success({
            title: '成功',
            message: '授权成功',
          });
        })
        .catch((response) => {
          ElMessage.error({
            title: '失败',
            message: response.data.errmsg,
          });
        });
    },
  },
};
</script>
