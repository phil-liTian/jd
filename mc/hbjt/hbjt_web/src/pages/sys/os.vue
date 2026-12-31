<template>
  <div class="app-container">

    <!-- 查询和其他操作 -->
    <div class="filter-container">
      <el-input v-clearEmoij v-model="listQuery.key" clearable class="filter-item" style="width: 200px;" placeholder="请输入对象KEY" />
      <el-input v-clearEmoij v-model="listQuery.name" clearable class="filter-item" style="width: 200px;" placeholder="请输入对象名称" />
      <el-button v-permission="['GET /admin/storage/list']" class="filter-item" type="primary" @click="handleFilter">查找</el-button>
      <el-button v-permission="['POST /admin/storage/create']" class="filter-item" type="primary" @click="handleCreate">添加</el-button>
      <el-button :loading="downloadLoading" class="filter-item" type="primary" :disabled="list.length < 1" @click="handleDownload">导出</el-button>
    </div>

    <!-- 查询结果 -->
    <el-table v-loading="listLoading" :data="list" element-loading-text="正在查询中。。。" border fit highlight-current-row>

      <el-table-column align="center" label="对象KEY" prop="key" />

      <el-table-column align="center" label="对象名称" prop="name" />

      <el-table-column align="center" label="对象类型" prop="type" />

      <el-table-column align="center" label="对象大小" prop="size" />

      <el-table-column align="center" property="url" label="资源">
        <template v-slot="scope">
          <img :src="scope.row.url" v-if="scope.row.type.indexOf('image') != -1" width="40">
          <span v-else>{{ scope.row.name }}</span>
        </template>
      </el-table-column>

      <el-table-column align="center" label="图片链接" prop="url" />

      <el-table-column align="center" label="操作" width="200" class-name="small-padding fixed-width">
        <template v-slot="scope">
          <el-button v-permission="['POST /admin/storage/update']" type="primary" size="small" @click="handleUpdate(scope.row)">编辑</el-button>
          <el-button v-permission="['POST /admin/storage/delete']" type="danger" size="small" @click="handleDelete(scope.row)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <pagination v-show="total > 0" :total="total" v-model:current-page="listQuery.page" v-model:page-size="listQuery.limit" @pagination="getList" />

    <!-- 添加对话框 -->
    <lz-dialog v-model="createDialogVisible" title="上传对象">
      <el-upload ref="upload" :show-file-list="false" :limit="1" :http-request="handleUpload" action="#" list-type="picture">
        <el-button type="primary">点击上传</el-button>
      </el-upload>
    </lz-dialog>

    <!-- 修改对话框 -->
    <lz-dialog v-model="updateDialogVisible" title="修改对象名称">
      <el-form ref="dataForm" :rules="rules" :model="dataForm" status-icon label-position="left" label-width="100px" style="width: 400px; margin-left:50px;">
        <el-form-item label="对象名称" prop="name">
          <el-input v-clearEmoij v-model="dataForm.name" />
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="updateDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="updateData">确定</el-button>
      </div>
    </lz-dialog>

  </div>
</template>

<script>
import { listStorage, createStorage, updateStorage, deleteStorage } from '@/api/storage';
// Secondary package based on el-pagination

export default {
  name: 'Storage',

  data() {
    return {
      list: [],
      total: 0,
      listLoading: true,
      listQuery: {
        page: 1,
        limit: 20,
        key: undefined,
        name: undefined,
        sort: 'add_time',
        order: 'desc',
      },
      createDialogVisible: false,
      dataForm: {
        id: undefined,
        name: '',
      },
      updateDialogVisible: false,
      rules: {
        name: [{ required: true, message: '对象名称不能为空', trigger: 'blur' }],
      },
      downloadLoading: false,
    };
  },
  created() {
    this.getList();
  },
  methods: {
    getList() {
      this.listLoading = true;
      listStorage(this.listQuery).then((response) => {
        this.list = response.data.data.list;
        this.total = response.data.data.total;
        this.listLoading = false;
      }).catch(() => {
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
      this.dataForm = {
        id: undefined,
        name: '',
      };
    },
    handleCreate() {
      this.createDialogVisible = true;
    },
    handleUpload(item) {
      this.$refs.upload.clearFiles();

      const formData = new FormData();
      formData.append('file', item.file);
      createStorage(formData).then((response) => {
        this.list.unshift(response.data.data);
        this.createDialogVisible = false;
        ElMessage.success({
          title: '成功',
          message: '上传成功',
        });
      }).catch(() => {
        ElMessage.error('上传失败，请重新上传');
      });
    },
    handleUpdate(row) {
      this.dataForm = { ...row };
      this.updateDialogVisible = true;
      this.$nextTick(() => {
        this.$refs.dataForm.clearValidate();
      });
    },
    updateData() {
      this.$refs.dataForm.validate((valid) => {
        if (valid) {
          updateStorage(this.dataForm).then(() => {
            for (const v of this.list) {
              if (v.id === this.dataForm.id) {
                const index = this.list.indexOf(v);
                this.list.splice(index, 1, this.dataForm);
                break;
              }
            }
            this.updateDialogVisible = false;
            ElMessage.success({
              title: '成功',
              message: '更新成功',
            });
          }).catch((response) => {
            ElMessage.error({
              title: '失败',
              message: response.data.errmsg,
            });
          });
        }
      });
    },
    handleDelete(row) {
      ElMessageBox.confirm('是否确认删除该对象?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(() => {
        deleteStorage(row).then((response) => {
          ElMessage.success({
            title: '成功',
            message: '删除成功',
          });
          const index = this.list.indexOf(row);
          this.list.splice(index, 1);
        }).catch((response) => {
          ElMessage.error({
            title: '失败',
            message: response.data.errmsg,
          });
        });
      });
    },
    handleDownload() {
      this.downloadLoading = true;
      import('@/vendor/export2Excel').then((excel) => {
        const tHeader = ['ID', '对象KEY', '对象名称', '对象类型', '对象大小', '访问链接'];
        const filterVal = ['id', 'key', 'name', 'type', 'size', 'url'];
        excel.export_json_to_excel2(tHeader, this.list, filterVal, '对象存储信息');
        this.downloadLoading = false;
      });
    },
  },
};
</script>
