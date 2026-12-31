<template>
  <div>
    <el-form ref="form" label-width="140px">
      <el-row :gutter="24">
        <el-col :span="8">
          <el-form-item label="创建时间">
            <el-date-picker
              v-model="searchData.DateTime"
              type="daterange"
              range-separator="至"
              style="width:100%"
              value-format="yyyy-MM-dd"
            ></el-date-picker>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商品名称">
            <el-input v-model="searchData.Name" placeholder="商品名称"></el-input>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商品编号">
            <el-input v-model="searchData.Code" placeholder="商品编号"></el-input>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row :gutter="24">
        <el-col :span="8">
          <el-form-item label="操作人">
            <el-input v-model="searchData.Updator" placeholder="操作人账号"></el-input>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商品分类">
            <el-cascader
              v-model="categories"
              :props="defaultProps"
              :options="options"
              @change="handleChange"
              style="width:100%"
              clearable
            ></el-cascader>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="状态">
            <el-select
              v-model="searchData.ShelfStatus"
              style="width:100%"
              clearable
              placeholder="请选择"
            >
              <el-option :value="1" label="下架"></el-option>
              <el-option :value="2" label="上架"></el-option>
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>

      <el-form-item>
        <el-button type="primary" @click="searchFuc" icon="el-icon-search">搜索</el-button>
      </el-form-item>
    </el-form>
    <div>
      <el-button
        type="primary"
        v-if="checkPermission('Product_Add')"
        class="mg-b-10"
        @click="addDialog"
        icon="el-icon-plus"
      >添加商品</el-button>
      <el-table
        v-loading="table.listLoading"
        :data="table.pageData"
        ref="multipleTable"
        border
        style="width: 99%"
      >
        <el-table-column label="序号" width="60" prop="ID">
          <!-- <template slot-scope="scope">{{scope.$index+1}}</template> -->
        </el-table-column>
        <el-table-column prop="CreateTime" label="创建时间" width="140"></el-table-column>
        <el-table-column prop="PrizeType" label="类别" min-width="80">
          <template slot-scope="scope">{{covertPrizeType(scope.row.PrizeType)}}</template>
        </el-table-column>
        <el-table-column prop="Code" label="商品编号" min-width="80"></el-table-column>
        <el-table-column prop="Name" label="名称" min-width="140"></el-table-column>
        <el-table-column prop="Cost" label="成本价" min-width="80"></el-table-column>
        <el-table-column prop="Price" label="零售价" min-width="80"></el-table-column>
        <el-table-column prop="TotalStockCount" label="初始库存" min-width="80"></el-table-column>
        <el-table-column prop="StockCount" label="剩余库存" min-width="80"></el-table-column>
        <el-table-column prop="ShelfStatus" label="状态" width="80">
          <template slot-scope="scope">{{convertShelfStatus(scope.row.ShelfStatus)}}</template>
        </el-table-column>
        <!-- <el-table-column prop="OfflineTime" label="下架时间" width="140"></el-table-column> -->
        <el-table-column prop="Updator" label="操作人" min-width="140"></el-table-column>
        <el-table-column prop="UpdateTime" label="操作时间" min-width="140"></el-table-column>
        <el-table-column fixed="right" label="操作" min-width="260">
          <template slot-scope="scope">
            <el-button
              v-if="checkPermission('Product_GetByID')"
              @click="editRedirect(scope.row.ID)"
              type="text"
              size="small"
            >【编辑】</el-button>
            <el-button
              v-if="scope.row.ShelfStatus==2 && checkPermission('Product_UpdateShelf')"
              @click="changeShelfOff(scope.row.ID)"
              type="text"
              size="small"
            >【下架】</el-button>
            <el-button
              v-if="scope.row.ShelfStatus==1 && checkPermission('Product_UpdateShelf')"
              @click="changeShelfOn(scope.row.ID)"
              type="text"
              size="small"
            >【上架】</el-button>
            <el-button
              v-if="checkPermission('Product_UpdateChangStock')"
              @click="changeStock(scope.row)"
              type="text"
              size="small"
            >【调整库存】</el-button>
            <el-button
              v-if="checkPermission('ProductHistory_GetPageList')"
              @click="getStockHistory(scope.row.ID)"
              type="text"
              size="small"
            >【查看库存流水】</el-button>
            <el-button
              v-if="scope.row.ShelfStatus==1"
              @click="showShelf(scope.row.ShelfOffReason)"
              type="text"
              size="small"
            >【查看下架说明】</el-button>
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
    </div>
    <div>
      <el-dialog title="调整库存" :visible.sync="dialogStockVisible" style="width:50%;margin:0 auto">
        <el-form :model="formData">
          <el-form-item label="当前剩余库存">{{formData.StockCount}}</el-form-item>
          <el-form-item label="调整库存" label-width="100px">
            <el-input type="number" v-model="formData.ChangeCount"></el-input>
          </el-form-item>
        </el-form>
        <div slot="footer" class="dialog-footer">
          <el-button @click="dialogStockVisible = false">取 消</el-button>
          <el-button type="primary" @click="saveChangeStock">确 定</el-button>
        </div>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import Pagination from '@/components/Pagination' // Secondary package based on el-pagination
import { getListApi, addApi, offlineApi, updateApi, updateShelfApi, updateChangStockApi, getByIdApi, getPageListApi } from '@/api/store/product'
import { getTreeListApi } from '@/api/store/productcategory'
export default {
  name: 'productlist',
  components: { Pagination },
  data() {
    return {
      searchData: { MallID: this.$store.getters.mallInfo.MallID },
      dialogVisible3: false,
      detailVisible: false,
      dialogStockVisible: false,
      formData: { Content: '', ChangeCount: 0 }, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      formRules: {
        Content: [{ required: true, message: '请输入内容', trigger: 'blur' }],
      },
      dialogVisible: false,
      defaultProps: {
        children: 'Children',
        label: 'Label',
        value: 'ID',
      },
      options: [],
      categories: [],
    }
  },
  created() {
    this.getList()
    this.getTreeList()
  },
  mounted() {},
  methods: {
    showShelf(msg) {
      this.$alert(msg, '下架原因', {
        confirmButtonText: '确定',
        callback: action => {},
      })
    },
    handleChange(e) {},
    async getTreeList() {
      let res = await getTreeListApi({ mallID: this.formData.MallID })
      this.options = [res.d]
    },
    covertPrizeType(state) {
      switch (state) {
        case 1:
          return '实物'
        case 2:
          return '虚拟商品'
        case 3:
          return '券'
        default:
          return '积分'
      }
    },
    getStockHistory(id) {
      this.$router.push({ name: 'productHistoryList', query: { productID: id, mallID: this.searchData.MallID } })
    },
    changeStock(row) {
      this.formData = _.cloneDeep(row)
      this.dialogStockVisible = true
    },
    async saveChangeStock() {
      let res = await updateChangStockApi(this.formData)
      if (res.m == 1) {
        this.$message.success('更新成功')
        this.dialogStockVisible = false
        this.getList()
      } else if (res.m == 1001) {
        this.$message.error('剩余库存不能小于0')
      } else {
        this.$message.error(res.e)
      }
    },
    handleClose() {
      this.dialogVisible = false
    },
    editRedirect(id) {
      this.$router.push({ name: 'productAdd', query: { mallID: this.$store.getters.mallInfo.MallID, id: id } })
    },
    addDialog() {
      this.dialogVisible = true
      this.$router.push({ name: 'productAdd', query: { mallID: this.$store.getters.mallInfo.MallID } })
    },
    //下架
    async changeShelfOff(id) {
      this.$prompt('填写下架原因:', '', {
        inputValidator: value => {
          if (!value) {
            return '输入不能为空'
          }
          if (value.length > 20) {
            return '限制20个字符'
          }
        },
        confirmButtonText: '递交',
        inputErrorMessage: '下架原因必填',
        inputPlaceholder: '下架原因（必填）',
      })
        .then(async ({ value }) => {
          var res = await updateShelfApi({ ID: id, ShelfStatus: 1, ShelfOffReason: value })
          if (res.m == 1) {
            this.$message.success('下架成功')
            this.getList()
          } else {
            this.$message.error(res.e)
          }
        })
        .catch(async () => {})
    },
    async changeShelfOn(id) {
      let res = await updateShelfApi({ id: id, ShelfStatus: 2 })
      if (res.m == 1) {
        this.$message.success('上架成功')
        this.getList()
      } else {
        this.$message.error('上架失败')
      }
    },

    convertShelfStatus(state) {
      switch (state) {
        case 1:
          return '下架'
        case 2:
          return '上架'
      }
    },
    deleteCategory(e) {
      this.formData = _.cloneDeep(e)
      this.$confirm('是否要删除?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(() => {
        this.deleteCategoryAsync()
      })
    },
    async deleteCategoryAsync() {
      let res = await delApi(this.formData)
      if (res.m == 1) {
        this.$message.success('删除成功')
        this.getList()
      } else {
        this.$message.error('删除失败')
      }
    },
    btnSure() {
      this.$refs.categoryForm.validate(valid => {
        if (valid) {
          if (this.formData.ID > 0) this.edit()
          else this.add()
          this.getList()
        } else {
          return false
        }
      })
    },
    async edit() {
      this.dialogVisible3 = false
      let res = await updateApi(this.formData)
      if (res.m == 1) {
        this.$message.success('更新成功')
        this.getList()
      }
    },

    editDialog(e) {
      this.dialogVisible3 = true
      this.formData = _.cloneDeep(e)
      this.formData.FormTitle = '编辑'
    },
    async add() {
      this.dialogVisible3 = false
      let res = await addApi(this.formData)
      if (res.m == 1) {
        this.formData.Content = ''
      }
      this.getList()
    },

    searchFuc() {
      this.table.pageIndex = 1
      this.table.listLoading = true
      this.getList()
    },
    async getList() {
      if (this.searchData.DateTime) {
        this.searchData.CreateStartTime = this.searchData.DateTime[0]
        this.searchData.CreateEndTime = this.searchData.DateTime[1]
      } else {
        this.searchData.CreateStartTime = ''
        this.searchData.CreateEndTime = ''
      }
      if (this.categories) {
        this.searchData.CategoryID = this.categories[this.categories.length - 1]
      }
      this.searchData.pageIndex = this.table.pageIndex
      this.searchData.pageSize = this.table.pageSize
      let res = await getPageListApi(this.searchData)
      if (res.d) {
        this.table.pageData = res.d.DataList
        this.table.total = res.d.TotalCount
      } else {
        this.table.pageData = []
        this.table.total = 0
      }

      this.table.listLoading = false
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page
      this.table.pageSize = e.limit
      this.table.listLoading = true
      this.getList()
    },
    handleClose3(e) {
      this.$refs['categoryForm'].resetFields()
      this.dialogVisible3 = false
    },
  },
}
</script>
<style scoped>
</style>