<template>
  <div>
    <div class="mg-con-box">
      <div class="mg-search-box">
        <el-form ref="form" label-width="100px" size="large">
          <el-row>
            <el-col>
              <el-form-item label="一级分类名">
                <el-select
                  v-model="searchData.parentId"
                  style="width: 20%"
                  clearable
                  filterable
                  @change="searchHandle"
                >
                  <el-option
                    v-for="item in categoryList"
                    :key="item.id"
                    :value="item.id"
                    value-key="id"
                    :label="'[' + item.id + ']' + item.catName"
                  ></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>
      </div>
      <div v-if="checkPermission('AddCategory')" class="mg-operation-box">
        <span style="margin-right: 20px; font-size: 18px">产品类别管理</span>
        <el-button type="primary" icon="el-icon-search" round @click="searchHandle">查询</el-button>
        <el-button type="info" round @click="clearParent">重置</el-button>
      </div>

      <div class="hasloading">
        <LoadingArea v-show="loading" />
        <el-table v-if="tableData.length" :data="tableData" ref="multipleTable" stripe>
          <el-table-column prop="id" label="分类ID" width="100"></el-table-column>
          <el-table-column prop="parentName" label="一级分类名" width="150">
            <template slot-scope="scope">
              <el-tooltip
                v-if="scope.row.parentName && scope.row.parentName.length > 10"
                class="item"
                effect="dark"
                :content="scope.row.parentName"
                placement="top"
              >
                <span>{{ scope.row.parentName.substring(0, 10) }}</span>
              </el-tooltip>
              <span v-else>{{ scope.row.parentName }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="catName" label="二级分类名" width="150">
            <template slot-scope="scope">
              <el-tooltip
                v-if="scope.row.catName && scope.row.catName.length > 10"
                class="item"
                effect="dark"
                :content="scope.row.catName"
                placement="top"
              >
                <span>{{ scope.row.catName.substring(0, 10) }}</span>
              </el-tooltip>
              <span v-else>{{ scope.row.catName }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="ranks" label="排序权重" width="150"></el-table-column>
          <el-table-column prop="description" label="描述" width="300">
            <template slot-scope="scope">
              <el-tooltip
                v-if="scope.row.description && scope.row.description.length > 30"
                class="item"
                effect="dark"
                :content="scope.row.description"
                placement="top"
              >
                <span>{{ scope.row.description.substring(0, 30) }}</span>
              </el-tooltip>
              <span v-else>{{ scope.row.description }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="updater" label="操作人" min-width="100"></el-table-column>
          <el-table-column prop="updateTime" label="操作时间" min-width="150"></el-table-column>
          <el-table-column label="操作" width="200" fixed="right">
            <template slot-scope="scope">
              <el-button v-if="checkPermission('UpdateCategory')" type="text" size="small" @click="updateSubDialog(scope.row)"
                >编辑</el-button
              >
              <el-button v-if="checkPermission('DeleteCategory')" type="text" size="small" @click="deleteSubConfirm(scope.row)"
                >删除</el-button
              >
            </template>
          </el-table-column>
        </el-table>
      </div>
      <EmptyArea v-show="!loading && !tableData.length" />
    </div>

    <div>
      <el-dialog
        :title="dialogTitle"
        :visible.sync="dialogVisible"
        style="width: 70%; margin: 0 auto"
      >
        <el-form ref="cateFrom" :model="formData" :rules="formRules">
          <el-form-item label="类别名称" label-width="100px" prop="catName">
            <el-input v-model="formData.catName" maxlength="20"></el-input>
          </el-form-item>
          <el-form-item label="排序权重" label-width="100px" prop="ranks">
            <el-input type="text" v-model="formData.ranks" maxlength="9"></el-input>
          </el-form-item>
          <el-form-item label="描述" label-width="100px" prop="description">
            <el-input type="textarea" v-model="formData.description" maxlength="50"></el-input>
          </el-form-item>
        </el-form>
        <div slot="footer" class="dialog-footer">
          <el-button @click="dialogVisible = false">取消</el-button>
          <el-button type="primary" @click="saveSubCategory">保存</el-button>
        </div>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import {
  getCategoryList,
  updateCategory,
  deleteCategory,
  addSubCategory
} from "@/api/prodcategory";
import EmptyArea from "@/components/MP/empty";
import LoadingArea from "@/components/MP/loading";
export default {
  name: "categoryList",
  components: {
    EmptyArea,
    LoadingArea
  },
  data() {
    return {
      searchData: {
        type: 2,
        parentId: null
      },
      loading: true,
      tableData: [],
      categoryList: [],
      actionType: 0,
      dialogVisible: false,
      dialogTitle: "",
      formData: { catName: "", ranks: 0, description: "", parentId: 0 }, //表单数据
      formRules: {
        catName: [{ required: true, message: "请输入类别名称", trigger: "blur" }],
        ranks: [
          { required: true, message: "请输入排序权重", trigger: "blur" },
          { pattern: /^[1-9]\d*$/, message: "请输入数字" }
        ],
        description: [{ max: 50, message: "类别描述不能超过50个字符", trigger: "blur" }]
      }
    };
  },
  activated() {},
  created() {},
  mounted() {
    this.getCategoryList();
  },
  computed: {},
  methods: {
    searchHandle() {
      this.loading = true;
      this.tableData = [];
      this.getSubCategoryList();
    },
    async getCategoryList() {
      let submitdata = { type: 1 };
      let res = await getCategoryList(submitdata);
      this.categoryList = res.d.data || {};
      this.searchHandle();
    },
    async clearParent() {
      this.searchData.parentId = null;
      this.searchHandle();
    },
    async getSubCategoryList() {
      let submitdata = { ...this.searchData };
      let res = await getCategoryList(submitdata);
      let { bizCode, data, msg } = res.d || {};
      this.loading = false;
      this.tableData = data;
      if (bizCode != 1) {
        this.$message.error(msg);
      }
    },
    resultCallback(res, info) {
      let { bizCode, msg } = res.d || {};
      if (bizCode == 1) {
        this.$message.success(info == null ? "保存成功" : info);
        this.getSubCategoryList();
      } else {
        this.$message.error(msg);
      }
    },
    //保存分类
    saveSubCategory(row) {
      if (this.actionType == 2) {
        this.updateSubCategory(row);
      } else if (this.actionType == 3) {
        this.addSubCategory(row);
      }
    },

    //创建产品分类
    addSubDialog(row) {
      this.dialogTitle = "新增二级分类";
      this.dialogVisible = true;
      this.actionType = 3;
      this.formData = { parentId: this.searchData.parentId };
    },
    //创建产品分类
    addSubCategory() {
      this.$refs.cateFrom.validate(async valid => {
        if (valid) {
          let res = await addSubCategory(this.formData);
          if (res.m == 1 && res.d.bizCode == 1) {
            this.dialogVisible = false;
          }
          this.resultCallback(res);
        }
      });
    },
    updateSubDialog(row) {
      this.dialogTitle = "编辑二级分类";
      this.dialogVisible = true;
      this.actionType = 2;
      this.formData = _.cloneDeep(row);
    },
    //产品分类
    updateSubCategory() {
      this.$refs.cateFrom.validate(async valid => {
        if (valid) {
          let res = await updateCategory(this.formData);
          if (res.m == 1 && res.d.bizCode == 1) {
            this.dialogVisible = false;
          }
          this.resultCallback(res);
        }
      });
    },

    deleteSubConfirm(row) {
      this.$confirm("确认要删除该分类?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        this.deleteSubCategory(row);
      });
    },
    //删除产品分类
    async deleteSubCategory(row) {
      let params = { id: row.id };
      let res = await deleteCategory(params);
      this.resultCallback(res, "删除成功");
    }
  }
};
</script>
