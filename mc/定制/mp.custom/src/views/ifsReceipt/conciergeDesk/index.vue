<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box" v-if="!loading">
      <!-- <base-head>
        <el-form :inline="true" :model="formSearch" class="demo-form-inline">
          <el-form-item label="礼宾台名称">
            <el-input v-model="formSearch.conciergeName" placeholder="请输入关键字"></el-input>
          </el-form-item>
          <el-form-item label="状态" style="margin-left: 20px;">
            <el-select v-model="formSearch.status">
              <el-option label="启用" :value="1"></el-option>
              <el-option label="禁用" :value="0"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" @click="onSearch" round>查询</el-button>
          </el-form-item>
        </el-form>
      </base-head> -->
      <div class="content">
        <el-button
          v-if="checkPermission('ReceiptConciergeList')"
          type="primary"
          plain
          style="margin-bottom: 20px;"
          round
          @click="handlerConcierge(null)"
          >创建礼宾台</el-button
        >
        <el-table :data="tableData" style="width: 100%">
          <el-table-column prop="id" label="礼宾台ID" > </el-table-column>
          <el-table-column prop="conciergeName" label="礼宾台名称"> </el-table-column>
          <el-table-column prop="updator" label="更新人" > </el-table-column>
          <el-table-column prop="updateTime" label="更新时间"> </el-table-column>
          <el-table-column prop="status" label="状态">
            <template slot-scope="scope">
              <span v-if="!scope.row.status" :style="{ color: 'red' }">禁用</span>
              <span v-if="scope.row.status === 1" :style="{ color: 'green' }">启用</span>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="120">
            <template slot-scope="scope">
              <el-button
                v-if="checkPermission('ReceiptConciergeList')"
                type="text"
                @click="handlerConcierge(scope.row)"
                >编辑</el-button
              >
              <el-button
                v-if="checkPermission('ReceiptConciergeList')"
                type="text"
                @click="handlerStatus(scope.row)"
                >{{ !scope.row.status ? "启用" : "禁用" }}</el-button
              >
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

    <!-- 创建礼宾台弹窗 -->
    <el-dialog
      :title="dialogTitle"
      :visible.sync="dialogVisible"
      width="500px"
      @close="closeDialog"
    >
      <el-form
        :model="formModel"
        :rules="rules"
        ref="conciergeForm"
        label-width="100px"
        @submit.native.prevent
      >
        <el-form-item label="礼宾台名称" prop="conciergeName" v-if="dialogType === 'create'">
          <el-input
            v-model="formModel.conciergeName"
            placeholder="请输入礼宾台名称"
            maxlength="10"
          ></el-input>
        </el-form-item>
        <el-form-item label="礼宾台ID" prop="id" v-if="dialogType === 'edit'">
          <el-input v-model="formModel.id" disabled></el-input>
        </el-form-item>
        <el-form-item label="礼宾台名称" prop="conciergeName" v-if="dialogType === 'edit'">
          <el-input
            v-model="formModel.conciergeName"
            placeholder="请输入礼宾台名称"
            maxlength="10"
            clearable
          ></el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button round @click="closeDialog">取消</el-button>
        <el-button round type="primary" @click="submitForm">保存</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import baseHead from "../components/baseHead";
import { cloneDeep } from "lodash";
import { conciergePage, conciergeSave, conciergeUpdateStatus } from "@/api/ifsReceipt-api";
import { mapGetters } from "vuex";

const rawForm = {
  id: "",
  conciergeName: ""
};

export default {
  components: { baseHead },
  data() {
    return {
      loading: false,
      formSearch: {
        conciergeName: "",
        status: ""
      },
      tableData: [],
      pages: {
        pageSize: 10,
        pageIndex: 1
      },
      total: 0,
      dialogVisible: false,
      dialogType: "create",
      formModel: cloneDeep(rawForm),
      rules: {
        conciergeName: [
          { required: true, message: "请输入礼宾台名称", trigger: "blur" },
          { min: 1, max: 10, message: "长度在 1 到 10 个字符", trigger: "blur" }
        ]
      }
    };
  },

  computed: {
    dialogTitle() {
      return this.dialogType === "create" ? "创建礼宾台" : "编辑礼宾台";
    },
    ...mapGetters(["mallId"])
  },
  methods: {
    //更改状态
    async handlerStatus(item) {
      const status = !item.status ? 1 : 0; // 0禁用 1启用
      const params = {
        MallID: this.mallId,
        id: item.id,
        status
      };
      try {
        await conciergeUpdateStatus(params);
        this.$message.success("操作成功");
        this.getList();
      } catch (error) {
        this.$message.error("操作失败");
      }
    },

    //翻页
    handleCurrentChange(v) {
      this.pages.pageIndex = v;
      this.getList();
    },

    //新增 编辑礼宾台
    handlerConcierge(data) {
      if (data) {
        this.formModel = cloneDeep(data);
        this.dialogType = "edit";
      } else {
        this.formModel = cloneDeep(rawForm);
        this.dialogType = "create";
      }
      this.dialogVisible = true;
    },

    //搜索
    onSearch() {
      this.pages.pageIndex = 1;
      this.getList();
    },

    // 获取列表
    async getList() {
      this.loading = true;
      try {
        const params = {
          ...this.formSearch,
          ...this.pages
        };
        const {
          d: { bizCode, data }
        } = await conciergePage(params);
        if (bizCode === 1) {
          this.tableData = data.data || [];
          this.total = data.totalCount || 0;
        }
      } catch (error) {
        this.$message.error("获取数据失败");
      } finally {
        this.loading = false;
      }
    },

    // 提交表单
    async submitForm() {
      this.$refs.conciergeForm.validate(async valid => {
        if (valid) {
          try {
            const params = cloneDeep(this.formModel);
            if (this.dialogType === "create") {
              delete params.id;
            }
            const {
              d: { bizCode }
            } = await conciergeSave({
              id: params.id,
              conciergeName: params.conciergeName,
              MallID: this.mallId
            });
            if (bizCode === 1) {
              this.$message.success("保存成功");
              this.closeDialog();
              this.getList();
            }
          } catch (error) {
            this.$message.error("保存失败");
          }
        }
      });
    },

    // 关闭弹窗
    closeDialog() {
      this.dialogVisible = false;
      this.$refs.conciergeForm && this.$refs.conciergeForm.resetFields();
      this.formModel = cloneDeep(rawForm);
    }
  },
  mounted() {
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

.dialog-footer {
  text-align: right;
}
</style>
