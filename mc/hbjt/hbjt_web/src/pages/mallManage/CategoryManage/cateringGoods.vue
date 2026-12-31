<template>
  <div>
    <div>
      <el-button style="margin-bottom: 10px; width: 150px" type="primary" v-permission="['POST /admin/goodsCategory/addOrUpdateCategory']" @click="addCategory">添加</el-button>
    </div>
    <el-table v-loading="tableLoading" :data="tableDate" element-loading-text="正在查询中。。。" border fit highlight-current-row>
      <el-table-column align="center" min-width="80" label="类目ID" prop="id" />
      <el-table-column align="center" label="类目名" prop="goodsTypeName" />
      <el-table-column align="center" label="级别" prop="levelName" />

      <el-table-column align="center" label="操作">
        <template v-slot="scope">
          <el-button size="small" type="primary" v-permission="['POST /admin/goodsCategory/addOrUpdateCategory']" @click="updateCategory(scope)">编辑</el-button>
          <el-button size="small" v-debounce v-permission="['GET /admin/goodsCategory/sort']" @click="goUpOrDown(scope.row.id, 0)" :disabled="(scope.$index === 0 && listQuery.pageNum === 1) || findFlag"> 上移</el-button>
          <el-button size="small" v-debounce v-permission="['GET /admin/goodsCategory/sort']" @click="goUpOrDown(scope.row.id, 1)" :disabled="(scope.$index + 1 + (listQuery.pageNum - 1) * listQuery.pageSize === total) || findFlag"> 下移</el-button>
          <el-button size="small" type="danger" v-permission="['GET /admin/goodsCategory/deleteGoodsCategory']" @click="deleteCategory(scope.row.id)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <pagination
      v-show="total > 0"
      :total="total"
      v-model:current-page="listQuery.pageNum"
      v-model:page-size="listQuery.pageSize"
      @pagination="getTableData" />

    <!--   新建商品类目弹出框-->
    <lz-dialog :title="textMap[dialogStatus]" v-model="dialogFormVisible">
      <el-form
        :rules="rules"
        @submit.prevent
        ref="dialogFormData"
        v-loading="listLoading"
        :model="dialogFormData">
        <el-form-item label="类目名称" prop="goodsTypeName">
          <el-input v-clearEmoij v-model.trim="dialogFormData.goodsTypeName" placeholder="请输入类目名称" clearable maxlength="5" show-word-limit />
        </el-form-item>
        <!--        <el-form-item label="级别" prop="level">-->
        <!--          <el-select style="width: 100%" v-model="dialogFormData.level" placeholder="选择类目级别">-->
        <!--            <el-option-->
        <!--              v-for="item in options"-->
        <!--              :key="item.dictValue"-->
        <!--              :label="item.dictLable"-->
        <!--              :value="item.dictValue"-->
        <!--            />-->
        <!--          </el-select>-->
        <!--        </el-form-item>-->
        <div style="text-align: center">
          <el-button type="primary" @click="handleDialogFormConfirm" v-debounce>确定</el-button>
          <el-button size="default" @click="dialogFormVisible = false">取消</el-button>
        </div>
      </el-form>
    </lz-dialog>
  </div>
</template>

<script>
import { addOrUpdateCategory, deleteCategory, getList, sort, checkDelete } from '../../../api/categoryManage';
import { ElMessage } from 'element-plus';

export default {
  name: 'cateringGoods',
  data() {
    return {
      listQuery: {
        goodsType: 5,
        pageNum: 1,
        pageSize: 20,
      },
      tableLoading: false,
      tableDate: [],
      total: 0,
      findFlag: false,
      dialogFormVisible: false,
      listLoading: false,
      textMap: {
        update: '编辑商品目录',
        create: '新建商品目录',
      },
      dialogStatus: '',
      dialogFormData: {
        id: null,
        goodsType: 5, // 餐饮的类型
        goodsTypeName: '',
        // level: '',
      },
      options: [],
      rules: {
        goodsTypeName: [{
          required: true,
          message: '商品类目名称不可为空！',
          trigger: 'blur',
        }],
        level: [{
          required: true,
          message: '类目级别不可为空！',
          trigger: 'blur',
        }],
      },
    };
  },
  created() {
    this.getTableData();
  },
  methods: {
    getTableData() {
      this.tableLoading = true;
      getList(this.listQuery)
        .then((response) => {
          this.tableDate = response.data.data.records;
          this.total = response.data.data.total;
          this.tableLoading = false;
        })
        .catch(() => {
          this.tableDate = [];
          this.total = 0;
          this.tableLoading = false;
        });
    },
    addCategory() {
      this.dialogStatus = 'create';
      this.resetDialogFormData();
      this.dialogFormVisible = true;
    },
    resetDialogFormData() {
      this.$nextTick(() => {
        this.$refs.dialogFormData.clearValidate();
      });
      this.dialogFormData.goodsTypeName = '';
    },
    // getCategoryLevelOptions() {
    //   getCategoryLevelOptions({ dictType: 'category_level' })
    //     .then((response) => {
    //       this.options = response.data.data;
    //     })
    //     .catch(() => {
    //       this.options = [];
    //     });
    // },
    handleDialogFormConfirm() {
      this.$refs.dialogFormData.validate((valid) => {
        if (valid) {
          addOrUpdateCategory(this.dialogFormData)
            .then((response) => {
              ElMessage.success({
                title: '成功',
                message: '操作成功',
              });
              this.dialogFormVisible = false;
              this.getTableData();
            })
            .catch((response) => {
              ElMessage.error(response.data.errmsg);
            });
        }
      });
    },
    updateCategory(scope) {
      this.resetDialogFormData();
      this.dialogStatus = 'update';
      this.dialogFormData.id = scope.row.id;
      this.dialogFormData.goodsTypeName = scope.row.goodsTypeName;
      this.dialogFormVisible = true;
    },
    deleteCategory(id) {
      // 删除前check
      checkDelete({ id })
        .then(() => {
          ElMessageBox.confirm('是否继续删除？', '提示', {
            confirmButtonText: '确定',
            cancelButtonText: '取消',
            type: 'warning',
          })
            .then(() => {
              deleteCategory({ id })
                .then((response) => {
                  ElMessage.success({
                    title: '成功',
                    message: '操作成功',
                  });
                  this.getTableData();
                })
                .catch(() => {
                  ElMessage.error({
                    title: '失败',
                    message: '操作失败',
                  });
                });
            });
        })
        .catch((res) => {
          ElMessage.error({ message: res.data.errmsg });
        });
    },
    goUpOrDown(id, direction) {
      sort({
        id,
        direction,
      })
        .then((res) => {
          this.getTableData();
          ElMessage.success({
            title: '成功',
            message: '操作成功',
          });
        })
        .catch(() => {
          ElMessage.error({
            title: '失败',
            message: '操作失败',
          });
        });
    },

  },
};

</script>

<style scoped lang="scss">

</style>
