<template>
  <div class="app-container">
    <!-- 查询和其他操作 -->
    <div class="filter-container">
      <el-input v-clearEmoij v-model.trim="selectParams.name" clearable maxlength="30" class="filter-item" style="width: 200px;" placeholder="请输入服务名称" />
      <el-button
        class="filter-item"
        type="primary"
        @click="getTableData">查询
      </el-button>
      <el-button
        @click="reset">重置
      </el-button>
    </div>

    <!-- 查询结果 -->
    <el-table v-loading="listLoading" :data="list" element-loading-text="正在查询中。。。" border fit highlight-current-row>

      <el-table-column align="center" label="服务ID" prop="id" />

      <el-table-column align="center" label="服务名称" prop="name" />

      <el-table-column align="center" label="图标" prop="iconUrl">
        <template v-slot="scope">
          <img v-if="scope.row.iconUrl" :src="scope.row.iconUrl" width="50" height="50" alt="" />
        </template>
      </el-table-column>

      <el-table-column align="center" label="服务等级" prop="level" />
      <el-table-column align="center" label="服务分类" prop="mainId">
        <template v-slot="scope">
          <div> {{ scope.row.mainId == 1 ? '车主服务' : scope.row.mainId == 2 ? '购物餐饮' : scope.row.mainId == 3 ? '爱心服务' : '--' }}</div>
        </template>
      </el-table-column>

      <el-table-column v-permission="['GET /admin/serviceCategory/sort']" align="center" label="操作" min-width="100">
        <template v-slot="scope">
          <el-button v-debounce size="small" @click="goUpOrDown(scope, 0)" :disabled="(scope.$index === 0 && selectParams.pageNum === 1) || findFlag"> 上移</el-button>
          <el-button v-debounce size="small" @click="goUpOrDown(scope, 1)" :disabled="(scope.$index + 1 + (selectParams.pageNum - 1) * selectParams.pageSize === total) || findFlag"> 下移</el-button>
          <el-button size="small" type="primary" @click="handleUpdate(scope)">编辑</el-button>
        </template>
      </el-table-column>
    </el-table>

    <pagination
      v-show="total > 0"
      :total="total"
      v-model:current-page="selectParams.pageNum"
      v-model:page-size="selectParams.pageSize"
      @pagination="getTableData" />

    <!-- 添加或修改对话框 -->
    <lz-dialog style="width: 750px" :title="textMap[dialogStatus]" v-model="dialogFormVisible">
      <el-form
        ref="dataForm"
        :rules="rules"
        :model="dataForm"
        label-position="left"
        label-width="130px"
        style="margin-left:50px;">
        <el-form-item label="分类名称" prop="name">
          <el-input v-clearEmoij style="width: 350px" v-model="dataForm.name" type="text" maxlength="10" show-word-limit />
        </el-form-item>
        <el-form-item label="服务类目图标" prop="iconUrl">
          <pic-select
            :pic-type="1"
            :square="true"
            :picType="2"
            v-model="dataForm.iconUrl"
            @change="handlePicChange"
            picFormatTip="请上传jpg/png/jpeg格式文件，建议尺寸90*90，比例为1：1，大小不超过1MB" />
        </el-form-item>
      </el-form>
      <div class="dialog-footer">
        <el-button @click="dialogFormVisible = false">取消</el-button>
        <el-button v-if="dialogStatus == 'create'" type="primary" @click="createData" v-debounce>确定</el-button>
        <el-button v-else type="primary" @click="updateData" v-debounce>确定</el-button>
      </div>
    </lz-dialog>

  </div>
</template>

<style lang="scss" scoped />

<script>
import { getList, addOne, updateOne, deleteOne, sort, updateStatus } from '@/api/serviceCategory';
import { getToken } from '@/utils/auth';

export default {
  name: 'serviceCategory',
  data() {
    return {
      selectParams: {
        name: '',
        pageNum: 1,
        pageSize: 10,
      },
      total: 0,
      listLoading: true,
      list: [],
      dialogFormVisible: false,
      dialogStatus: '',
      textMap: {
        update: '编辑分类信息',
        create: '创建分类',
      },
      dataForm: {
        id: '',
        name: '',
        iconUrl: '',
      },
      rules: {
        name: [
          { required: true, message: '广告标题不能为空', trigger: 'blur' },
        ],
        iconUrl: [
          { required: true, message: '服务类目图标不能为空', trigger: ['blur', 'change'] },
        ],
      },
      findFlag: false,
      downloadLoading: false,
      shopDict: {},
      activeName: '0',
      templist: [], // 后续优化，临时添加
    };
  },

  created() {
    this.getTableData();
  },

  methods: {
    // 清除表单验证
    handlePicChange() {
      this.$refs.dataForm.clearValidate('iconUrl');
    },
    getTableData() {
      this.listLoading = true;
      getList(this.selectParams)
        .then((response) => {
          this.list = response.data.data.records;
          this.total = response.data.data.total;
          this.listLoading = false;
        })
        .catch(() => {
          console.log('catch');
          this.list = [];
          this.total = 0;
          this.listLoading = false;
        });
    },
    reset() {
      this.selectParams.name = '';
      this.getTableData();
    },
    handleUpdate(scope) {
      this.dataForm = { ...scope.row };
      this.dialogStatus = 'update';
      this.dialogFormVisible = true;
      // 移除整个表单的校验效果
      this.$nextTick(() => {
        this.$refs.dataForm.clearValidate();
      });
    },
    updateData() {
      this.$refs.dataForm.validate((valid) => {
        if (valid) {
          updateOne(this.dataForm)
            .then(() => {
              this.getTableData();
              this.dialogFormVisible = false;
              ElMessage.success({
                title: '成功',
                message: '更新图标成功',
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
    goUpOrDown(scope, type) {
      const param = {
        id: scope.row.id,
        direction: type,
      };
      sort(param).then((res) => {
        if (res.data.errno === 0) {
          this.getTableData();
          ElMessage.success({
            title: '成功',
            message: '操作成功',
          });
        }
      });
    },
  },
};
</script>
