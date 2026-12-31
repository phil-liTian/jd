<template>
  <div class="app-container">
    <div class="pg-tit-bar">
      <h1>{{this.$route.meta.title}}</h1>
    </div>
    <div class="pg-box">
      <el-row :gutter="24">
        <el-col :span="8">
          <el-tree
            :data="categories"
            default-expand-all
            node-key="ID"
            ref="tree"
            :highlight-current="true"
            :props="defaultProps"
            @node-click="nodeClick"
          ></el-tree>
        </el-col>
        <el-col :span="16">
          <div>
            <el-button v-if="checkPermission('ProductCategory_Add')" class="table-top-btn mg-b-10" icon="el-icon-plus" type="primary" @click="addDialog">添加</el-button>
            <!-- <el-button class="table-top-btn" icon="el-icon-edit" @click="editCategoryDialog">编辑</el-button>
            <el-button class="table-top-btn" icon="el-icon-delete" @click="addDialog">删除</el-button>-->
          </div>
          <el-table
            v-loading="table.listLoading"
            :data="table.pageData"
            ref="multipleTable"
            border
            style="width: 90%"
          >
            <el-table-column label="序号" width="60" prop="ID">
              <!-- <template slot-scope="scope">{{scope.$index+1}}</template> -->
            </el-table-column>
            <el-table-column prop="Name" label="名称" width="120"></el-table-column>
            <el-table-column prop="SortNum" label="排序" width="120"></el-table-column>
            <el-table-column prop="Desc" label="描述" min-width="160"></el-table-column>
            <el-table-column fixed="right" label="操作" min-width="80">
              <template slot-scope="scope">
                <el-button v-if="checkPermission('ProductCategory_Update')" @click="editDialog(scope.row)" type="text" size="small">【编辑】</el-button>
                <el-button v-if="checkPermission('ProductCategory_Delete')" @click="deleteCategory(scope.row)" type="text" size="small">【删除】</el-button>
              </template>
            </el-table-column>
          </el-table>

          <pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </el-col>
      </el-row>
    </div>
    <el-dialog
      :title="formData.FormTitle"
      :visible.sync="dialogVisible"
      width="60%"
      :before-close="handleClose"
    >
      <div class>
        <el-form :model="formData" ref="Form" label-width="70px" :rules="formRules">
          <el-form-item label="名称" prop="Name">
            <el-input v-model="formData.Name" style="width:50%"></el-input>
          </el-form-item>
          <el-form-item label="排序" prop="SortNum">
            <el-input v-model="formData.SortNum" style="width:50%" type="number"></el-input>
          </el-form-item>
          <el-form-item label="描述" prop="Desc">
            <el-input type="textarea" v-model="formData.Desc" style="width: 50%;"></el-input>
          </el-form-item>
        </el-form>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="handleClose">取 消</el-button>
        <el-button type="primary" @click="btnSure">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>
<script>
import Pagination from '@/components/Pagination' // Secondary package based on el-pagination
import { getListApi, addApi, delApi, updateApi, getByIdApi, getPageListApi, getTreeListApi, getByIDApi } from '@/api/store/productcategory'
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {},
      dialogVisible: false,
      formData: { Name: '' }, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      formRules: {
        Name: [{ required: true, message: '请输入名称', trigger: 'blur' }],
      },
      categories: [],
      defaultProps: {
        children: 'Children',
        label: 'Label',
      },
      parentID: 0,
      mallID: 10008,
    }
  },
  created() {
    this.initTable()
    this.getTreeList()
  },
  methods: {
    initTable() {
      this.table.pageData = null
      this.table.total = 0
      this.table.listLoading = false
    },
    async nodeClick(obj) {
      this.parentID = obj.ID
      let res = await getPageListApi({ mallID: this.mallID, ParentID: this.parentID })
      if (res.d) {
        this.table.pageData =res.d.DataList
        this.table.total =res.d.TotalCount
      }
      this.table.listLoading = false
    },
    async getTreeList() {
      let data = await getTreeListApi({ mallID: this.mallID })
      this.categories = [data.d]
    },
    deleteCategory(e) {
      this.formData = _.cloneDeep(e)
      this.$confirm('是否要删除?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        let res = await delApi(this.formData)
        if (res.m == 1) {
          this.$message.success('删除成功')
          this.getList()
        } else {
          this.$message.error('删除失败')
        }
      })
    },
    btnSure() {
      this.$refs.Form.validate(valid => {
        if (valid) {
          if (this.formData.ID > 0) this.editCategory()
          else this.addCategory()
        } else {
          return false
        }
      })
    },
    async editCategory() {
      this.dialogVisible = false
      let res = await updateApi(this.formData)
      if (res.m == 1) {
        this.$message.success('更新成功')
        this.getTreeList()
        this.getList()
        this.nodeClick({ ID: this.parentID })
      }
    },
    async editCategoryDialog() {
      var node = this.$refs.tree.getCurrentKey()
      if (node) {
        let res = await getByIDApi({ ID: node })
        this.formData =res.d
        this.dialogVisible = true
      } else {
        this.$message.warning('请选中节点')
      }
    },

    editDialog(e) {
      this.dialogVisible = true
      this.formData = _.cloneDeep(e)
      this.formData.FormTitle = '编辑'
    },
    async addCategory() {
      this.dialogVisible = false
      var node = this.$refs.tree.getCurrentKey()
      if (node !== null) {
        this.formData.ParentID = node
        this.formData.mallID = this.mallID
        let res = await addApi(this.formData)
        this.getTreeList()
        this.getList()
      } else {
        this.$message.warning('请选中节点')
      }
    },
    addDialog() {
      var node = this.$refs.tree.getCurrentKey()
      if (node != null) {
        this.dialogVisible = true
        this.formData.FormTitle = '新增'
      } else {
        this.$message.warning('请选中节点')
      }
    },
    searchFuc() {
      this.table.pageIndex =1
      this.table.listLoading = true
      this.getList()
    },
    async getList() {
      this.searchData.pageIndex = this.table.pageIndex
      this.searchData.pageSize = this.table.pageSize
      let res = await getPageListApi(this.searchData)
      this.table.pageData =res.d
      this.table.total = res.TotalCount
      this.table.listLoading = false
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page
      this.table.pageSize = e.limit
      this.table.listLoading = true
      this.getList()
    },
    handleClose(e) {
      this.$refs['Form'].resetFields()
      this.dialogVisible = false
    },
  },
}
</script>
<style lang="scss" scoped>
.form-line-title {
  padding: 15px 0;
}
.mr30 {
  margin-right: 30px;
}
.newsadd {
  margin-bottom: 10px;
}
</style>
