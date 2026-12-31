<template>
  <div>
    <div class="mg-con-box">
      <div v-if="checkPermission('AddCategory')" class="mg-b-10">
        <el-button type="primary" plain @click="addDialog">新增一级分类</el-button>
      </div>

      <div class="hasloading">
        <LoadingArea v-show="loading" />
        <el-table v-if="tableData.length" :data="tableData" ref="multipleTable" stripe>
          <el-table-column prop="id" label="分类ID" width="100"></el-table-column>
          <el-table-column prop="catName" label="一级分类名" width="150">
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
          <el-table-column prop="description" label="描述" width="500">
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
          <el-table-column prop="updater" label="操作人" min-width="140"></el-table-column>
          <el-table-column prop="updateTime" label="操作时间" min-width="150"></el-table-column>
          <el-table-column label="操作" fixed="right" width="200">
            <template slot-scope="scope">
              <el-button
                v-if="checkPermission('UpdateCategory')"
                type="text"
                size="small"
                @click="updateDialog(scope.row)"
                >编辑</el-button
              >
              <el-button
                v-if="checkPermission('AddCategory')"
                type="text"
                size="small"
                @click="addSubDialog(scope.row)"
                >新增二级分类</el-button
              >
              <el-button
                v-if="checkPermission('DeleteCategory')"
                type="text"
                size="small"
                @click="deleteConfirm(scope.row)"
                >删除</el-button
              >
            </template>
          </el-table-column>
        </el-table>
      </div>
      <EmptyArea v-show="!loading && !tableData.length" />
    </div>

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
        <el-button type="primary" @click="saveCategory">保存</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import {
  getCategoryList,
  addCategory,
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
        type: 1
      },
      loading: true,
      tableData: [],

      actionType: 0,
      dialogVisible: false,
      dialogTitle: "",
      formData: { catName: "", ranks: null, description: "", parentId: 0 }, //表单数据
      formRules: {
        catName: [{ required: true, message: "请输入类别名称", trigger: "blur" }],
        ranks: [
          { required: true, message: "请输入排序权重", trigger: "blur" },
          { pattern: /^[1-9]\d*$/, message: "请输入数字" }
        ]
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
      this.getCategoryList();
    },
    async getCategoryList() {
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
        this.getCategoryList();
      } else {
        this.$message.error(msg);
      }
    },
    //保存分类
    saveCategory(row) {
      if (this.actionType == 1) {
        this.addCategory();
      } else if (this.actionType == 2) {
        this.updateCategory(row);
      } else if (this.actionType == 3) {
        this.addSubCategory(row);
      }
    },
    //创建产品分类
    addDialog() {
      this.dialogTitle = "新增一级分类";
      this.formData = {};
      this.dialogVisible = true;
      this.actionType = 1;
    },
    //创建产品分类
    addCategory() {
      this.$refs.cateFrom.validate(async valid => {
        if (valid) {
          let res = await addCategory(this.formData);
          if (res.m == 1 && res.d.bizCode == 1) {
            this.dialogVisible = false;
          }
          this.resultCallback(res);
        }
      });
    },
    updateDialog(row) {
      this.dialogTitle = "编辑一级分类";
      this.dialogVisible = true;
      this.actionType = 2;
      this.formData = _.cloneDeep(row);
    },
    //产品分类
    updateCategory() {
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
    //创建产品分类
    addSubDialog(row) {
      debugger;
      this.dialogTitle = "新增二级分类";
      this.dialogVisible = true;
      this.actionType = 3;
      this.formData = { parentId: row.id };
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
    deleteConfirm(row) {
      this.$confirm("确认要删除该分类?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        this.deleteCategory(row);
      });
    },
    //删除产品分类
    async deleteCategory(row) {
      let params = { id: row.id };
      let res = await deleteCategory(params);
      this.resultCallback(res, "删除成功");
    }
  }
};
</script>
