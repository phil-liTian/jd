<template>
  <div class="app-container">
    <div class="mg-box">
      <base-head></base-head>
      <div class="content">
        <div style="margin-bottom: 20px;">
          <el-button type="primary" plain @click="handlerData(null, '创建')"
            >创建活动分类</el-button
          >
        </div>
        <el-table :data="tableData" style="width: 100%">
          <el-table-column prop="id" label="分类ID"> </el-table-column>
          <el-table-column prop="classifyName" label="分类名称"> </el-table-column>
          <el-table-column prop="updator" label="更新人"> </el-table-column>
          <el-table-column prop="updateTime" label="更新时间"> </el-table-column>
          <el-table-column prop="status" label="状态">
            <template slot-scope="scope">
              <span :style="{ color: scope.row.status === 1 ? 'green' : 'red' }">{{
                scope.row.status === 1 ? "启用" : "禁用"
              }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="classifyName" label="操作" width="120">
            <template slot-scope="scope">
              <el-button type="text" @click="handlerData(scope.row, '编辑')">编辑</el-button>
              <el-button type="text" @click="hanglerStatus(scope.row)">{{
                scope.row.status === 1 ? "禁用" : "启用"
              }}</el-button>
            </template>
          </el-table-column>
        </el-table>
        <el-pagination
          @current-change="handleCurrentChange"
          :current-page.sync="pages.pageIndex"
          :page-size="pages.pageSize"
          layout="total, prev, pager, next, jumper"
          :total="total"
        >
        </el-pagination>
      </div>
    </div>
    <el-dialog
			:close-on-click-modal="false"
      :title="dialogTitle + '分类'"
      :visible.sync="dialogVisible"
      width="40%"
      destroy-on-close
      :before-close="onClose"
    >
      <el-form
        :model="form"
        ref="formRef"
        :rules="rules"
        class="demo-form-inline"
        label-position="right"
        label-width="auto"
      >
        <el-form-item label="分类ID" prop="id" v-if="form.id">
          <el-input disabled v-model="form.id" placeholder="请输入关键字"></el-input>
        </el-form-item>
        <el-form-item label="分类名称" prop="classifyName">
          <el-input
            :class="[errorTip ? 'error-style' : '']"
            v-model="form.classifyName"
            placeholder="请输入关键字"
          ></el-input>
          <div style="color: red" v-show="errorTip">{{ errorTip }}</div>
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="onClose" round>取 消</el-button>
        <el-button type="primary" @click="onSubmit" round>确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>
<script>
import baseHead from "../components/baseHead";
import { classifyGetPager, classSave, classifyUpdateStatus } from "@/api/ifsReceipt-api";
export default {
  components: { baseHead },
  data() {
    return {
      rules: {
        classifyName: { required: true, message: "请输入分类名称", trigger: "blur" }
      },
      tableData: [],
      pages: {
        pageSize: 10,
        pageIndex: 1
      },
      total: 0,
      dialogVisible: false,
      form: {},
      errorTip: "",
      dialogTitle: "创建"
    };
  },
  methods: {
    handlerData(data, text) {
      this.dialogTitle = text;
      this.dialogVisible = true;
      if (data) {
        this.form = { ...data };
      } else {
        this.form = {};
      }
    },
    //启用禁用
    async hanglerStatus(item) {
      const {
        d: { bizCode }
      } = await classifyUpdateStatus({ id: item.id, status: item.status === 1 ? 0 : 1 });
			if(bizCode===1){
				this.$message.success(`活动已${item.status === 1 ? "禁用" : "启用"}`);
				this.getList();
			}
    },
    async getList() {
      const {
        d: { bizCode, data }
      } = await classifyGetPager(this.pages);
      if (bizCode === 1) {
        this.tableData = data.data;
        this.total = data.totalCount;
      }
    },
    //提交
    async onSubmit() {
      try {
        await this.$refs.formRef.validate();
        const {
          d: { bizCode }
        } = await classSave(this.form);
        if (bizCode === 1) {
          this.$message.success(this.dialogTitle + "成功");
          this.errorTip = "";
          this.onClose();
          this.getList();
        } else {
          this.errorTip = "当前名称已存在";
        }
      } catch (e) {
        console.log(e);
      }
    },
    //翻页
    handleCurrentChange(v) {
      this.pages.pageIndex = v;
      this.getList();
    },
    onClose() {
      this.dialogVisible = false;
      this.errorTip = "";
    }
  },
  created() {
    this.getList();
  }
};
</script>
<style lang="scss" scoped>
.content {
  padding: 20px;
}
.app-container {
  margin-left: 0;
}

.error-style {
  ::v-deep .el-input__inner {
    border-color: red;
  }
}
</style>
