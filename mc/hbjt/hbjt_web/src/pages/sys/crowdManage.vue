<template>
  <div class="lz-pane">
    <el-form
      class="lz-query-criteria"
      :label-width="80"
      status-icon
      @submit.prevent
      ref="listQuery"
    >
      <el-form-item label="标签名称" prop="channelName">
        <el-input v-clearEmoij v-model.trim="searchParams.crowdName" clearable placeholder="请输入标签名称" maxlength="30" show-word-limit />
      </el-form-item>
      <div style="display: flex; margin-left: 20px">
        <el-button
          class="filter-item"
          type="primary"
          @click="getTableData">查询
        </el-button>
        <el-button
          @click="reset">重置
        </el-button>
        <el-button
          type="primary"
          v-permission="['POST /admin/crowdManage/addOrUpdate']"
          @click="handleEditOrAdd(null)">添加标签
        </el-button>
      </div>

    </el-form>

    <el-table v-loading="tableLoading" :data="tableData" element-loading-text="正在查询中。。。" border fit highlight-current-row>

      <el-table-column align="center" label="标签ID" prop="id" />

      <el-table-column align="center" label="标签名称" prop="crowdName" />

      <el-table-column align="center" label="最后更新时间" prop="updateTime" />

      <el-table-column align="center" label="操作" class-name="small-padding fixed-width">
        <template v-slot="scope">
          <el-button
            type="primary"
            size="small"
            v-permission="['POST /admin/crowdManage/addOrUpdate']"
            @click="handleEditOrAdd(scope.row)"
          >编辑
          </el-button>
          <el-button
            type="danger"
            size="small"
            v-permission="['GET /admin/crowdManage/delete']"
            @click="handleDelete(scope.row)">删除
          </el-button>
        </template>
      </el-table-column>
    </el-table>

    <pagination
      v-show="total > 0"
      :total="total"
      v-model:current-page="searchParams.pageNum"
      v-model:page-size="searchParams.pageSize"
      @pagination="getTableData" />

    <lz-dialog :close-on-click-modal="false" :title="dialogStatusMap[dialogStatus]" v-model="dialogFormVisible">
      <el-form
        :rules="rules"
        @submit.prevent
        ref="dialogFormData"
        :model="dialogFormData"
      >
        <el-form-item label="标签名称:" prop="crowdName">
          <el-input v-model.trim="dialogFormData.crowdName" clearable placeholder="请输入标签名称" @keyup="onkeyup" @blur="onkeyup" maxlength="30" show-word-limit />
        </el-form-item>
      </el-form>
      <div style="text-align: center">
        <el-button style="width: 80px" @click="dialogFormVisible = false">取消</el-button>
        <el-button type="primary" style="width: 80px" @click="handleDialogFormConfirm">确 定</el-button>
      </div>
    </lz-dialog>
  </div>
</template>

<script>

import { getList, addOrUpdate, deleteCrowd } from '@/api/crowdManage';
import emojiRegex from 'emoji-regex';

export default {
  name: 'crowdManage',
  data() {
    return {
      searchParams: { // 搜索条件参数
        crowdName: '',
        pageNum: 1,
        pageSize: 10,
      },
      tableData: [],
      tableLoading: false,
      total: 0,
      dialogFormData: {
        id: '',
        crowdName: '',
      },
      dialogFormVisible: false,
      dialogStatusMap: {
        create: '添加标签',
        update: '编辑信息',
      },
      dialogStatus: '',
      rules: {
        crowdName: [{
          required: true,
          message: '标签名称不能为空！',
          trigger: 'blur',
        }],
      },
    };
  },

  created() {
    this.getTableData();
  },

  methods: {
    onkeyup() {
      const regex = emojiRegex();
      this.dialogFormData.crowdName = this.dialogFormData.crowdName.replace(/[^\u4e00-\u9fa5]/g, '');
      const match = regex.exec(this.dialogFormData.crowdName); // 也可以直接用正则表达式判断
      if (match) {
        this.dialogFormData.crowdName = this.dialogFormData.crowdName.replace(/(\ud83c[\udc00-\udfff])|(\ud83d[\udc00-\udfff])|(\ud83e[\udc00-\udfff])|[\u2100-\u32ff]|[\u0030-\u007f][\u20d0-\u20ff]|[\u0080-\u00ff]/g, '');
      }
    },
    getTableData() {
      this.tableLoading = true;
      getList(this.searchParams)
        .then((res) => {
          console.log(res);
          this.tableData = res.data.data.records;
          this.total = res.data.data.total;
          this.tableLoading = false;
        })
        .catch((res) => {
          console.log('catch');
          this.tableData = [];

          this.total = 0;
          this.tableLoading = false;
        });
    },
    reset() {
      this.searchParams.crowdName = '';
      this.getTableData();
    },
    handleEditOrAdd(row) {
      this.resetDialogForm();
      this.$nextTick(() => {
        this.$refs.dialogFormData.clearValidate();
      });
      if (row != null) {
        this.dialogStatus = 'update';
        this.dialogFormData.id = row.id;
        this.dialogFormData.crowdName = row.crowdName;
        console.log(this.dialogFormData);
      } else {
        this.dialogFormData.crowdName = '';
        this.dialogStatus = 'create';
      }
      this.dialogFormVisible = true;
    },
    resetDialogForm() {
      this.dialogFormData.id = '';
      this.dialogFormData.crowdName = '';
    },
    handleDialogFormConfirm() {
      this.$refs.dialogFormData.validate((valid) => {
        if (valid) {
          addOrUpdate(this.dialogFormData)
            .then((response) => {
              this.dialogFormVisible = false;
              this.getTableData();
              ElMessage.success({
                title: '成功',
                message: '操作成功',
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
    handleDelete(row) {
      ElMessageBox.confirm('如果标签已经被引用，删除后，引用标签位置功能将失效，是否继续删除？', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          deleteCrowd(row.id)
            .then((response) => {
              this.getTableData();
              ElMessage.success({
                title: '成功',
                message: '删除成功',
              });
            })
            .catch((response) => {
              ElMessage.error({
                title: '失败',
                message: response.data.errmsg,
              });
            });
        });
    },
  },
};

</script>

<style scoped lang="scss">

</style>
