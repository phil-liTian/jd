<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="searchForm" :model="form" label-width="120px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="活动名称：" prop="Name">
                  <el-input
                    v-model="form.Name"
                    placeholder="请输入活动名称"
                    clearable
                    maxlength="50"
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="活动状态：" prop="Status">
                  <el-select
                    v-model="form.Status"
                    style="width: 100%"
                    placeholder="请选择"
                    clearable
                  >
                    <el-option
                      v-for="item in statusOptions"
                      :key="item.value"
                      :label="item.label"
                      :value="item.value"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="活动时间：" prop="StartTime">
                  <el-date-picker
                    style="width: 100%"
                    v-model="dateTimeValue"
                    type="datetimerange"
                    range-separator="至"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    value-format="yyyy-MM-dd HH:mm:ss"
                    format="yyyy-MM-dd HH:mm:ss"
                    :default-time="['00:00:00', '23:59:59']"
                  >
                  </el-date-picker>
                </el-form-item>
                <el-form-item prop="EndTime" style="display: none;"></el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button
                size="small"
                type="primary"
                icon="el-icon-search"
                round
                plain
                @click="getSearchList"
                >查询</el-button
              >
              <el-button size="small" round plain @click="resetForm">重置</el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button plain size="small" type="primary" @click="addHandle">新增活动</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="table.data" ref="multipleTable" stripe>
            <el-table-column prop="Id" label="活动ID" width="120"></el-table-column>
            <el-table-column
              prop="Name"
              label="活动名称"
              min-width="180"
              show-overflow-tooltip
            ></el-table-column>
            <el-table-column prop="StartTime" label="开始时间" width="170"></el-table-column>
            <el-table-column prop="EndTime" label="结束时间" width="170"></el-table-column>
            <el-table-column
              prop="TargetCardTypeName"
              label="目标会员等级"
              width="160"
            ></el-table-column>
            <el-table-column prop="ExportedNum" label="已导出二维码数" width="140"></el-table-column>
            <el-table-column prop="Status" label="状态" width="100">
              <template slot-scope="{ row }">
                <el-tag
                  :type="row.Status === 1 ? 'success' : 'info'"
                  size="small"
                  effect="plain"
                >
                  {{ getStatusName(row.Status) }}
                </el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="Creator" label="创建人" width="120"></el-table-column>
            <el-table-column prop="CreateTime" label="创建时间" width="170"></el-table-column>
            <el-table-column label="操作" width="320" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="large" @click="viewHandle(row)">查看</el-button>
                <el-button type="text" size="large" @click="editHandle(row)">编辑</el-button>
                <el-button type="text" size="large" @click="generateHandle(row)"
                  >生成二维码</el-button
                >
                <el-button
                  type="text"
                  size="large"
                  v-if="row.Status === 1"
                  @click="updateStatus(row, 0)"
                  >停用</el-button
                >
                <el-button
                  type="text"
                  size="large"
                  v-if="row.Status === 0"
                  @click="updateStatus(row, 1)"
                  >启用</el-button
                >
                <el-button type="text" size="large" @click="goRecordList(row)"
                  >参与记录</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            layout="total, sizes, prev, pager, next, jumper"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>

    <!-- 生成二维码弹窗 -->
    <el-dialog
      title="生成二维码"
      :visible.sync="qrDialogVisible"
      :close-on-click-modal="false"
      width="420px"
    >
      <el-form
        ref="qrForm"
        :model="qrForm"
        :rules="qrRules"
        label-width="120px"
        @submit.native.prevent
      >
        <el-form-item label="活动名称：">
          <span>{{ qrForm.Name }}</span>
        </el-form-item>
        <el-form-item label="已导出数量：">
          <span>{{ qrForm.ExportedNum }}</span>
        </el-form-item>
        <el-form-item label="本次导出数量：" prop="ExportNum">
          <el-input-number
            v-model="qrForm.ExportNum"
            :min="1"
            :max="1000"
            :step="1"
            controls-position="right"
            style="width: 200px"
          ></el-input-number>
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="qrDialogVisible = false">取 消</el-button>
        <el-button type="primary" :loading="qrLoading" @click="doGenerateQR">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination";
import {
  getXJZXQRUpgradeConfigList,
  updateXJZXQRUpgradeConfigStatus,
  generateXJZXQRCodes,
} from "@/api/xjzx-api";

export default {
  components: { Pagination },
  data() {
    return {
      form: {
        Name: "",
        Status: null,
        StartTime: "",
        EndTime: "",
      },
      statusOptions: [
        { label: "启用", value: 1 },
        { label: "停用", value: 0 },
      ],
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        data: [],
        listLoading: false,
      },
      qrDialogVisible: false,
      qrLoading: false,
      qrForm: {
        Id: 0,
        Name: "",
        ExportedNum: 0,
        ExportNum: 0,
      },
      qrRules: {
        ExportNum: [
          { required: true, message: "请输入本次导出数量", trigger: "blur", type: "number" },
        ],
      },
    };
  },
  mounted() {
    this.getList();
  },
  computed: {
    ...mapGetters(["mallId"]),
    dateTimeValue: {
      get() {
        return this.form.StartTime ? [this.form.StartTime, this.form.EndTime] : [];
      },
      set(value) {
        if (value && value.length) {
          this.form.StartTime = value[0];
          this.form.EndTime = value[1];
        } else {
          this.form.StartTime = "";
          this.form.EndTime = "";
        }
      },
    },
  },
  methods: {
    getStatusName(status) {
      const item = this.statusOptions.find(x => x.value === status);
      return item ? item.label : "";
    },
    async getList() {
      this.table.listLoading = true;
      try {
        const data = {
          ...this.form,
          MallID: this.mallId,
          pageIndex: this.table.pageIndex,
          pageSize: this.table.pageSize,
        };
        if (data.Status === null || data.Status === "") {
          delete data.Status;
        }
        const res = await getXJZXQRUpgradeConfigList(data);
        if (res.m == 1 && res.d && res.d.bizCode == 1) {
          const result = res.d.data || {};
          this.table.data = result.data || [];
          this.table.total = result.totalCount || 0;
        }
      } finally {
        this.table.listLoading = false;
      }
    },
    getSearchList() {
      this.table.pageIndex = 1;
      this.getList();
    },
    resetForm() {
      this.$refs.searchForm.resetFields();
      this.form = { Name: "", Status: null, StartTime: "", EndTime: "" };
      this.getSearchList();
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.getList();
    },
    addHandle() {
      this.$router.push({
        name: "XJZXQRUpgradeEdit",
        query: { mallid: this.mallId },
      });
    },
    viewHandle(row) {
      this.$router.push({
        name: "XJZXQRUpgradeEdit",
        query: { mallid: this.mallId, id: row.Id, isedit: 0 },
      });
    },
    editHandle(row) {
      this.$router.push({
        name: "XJZXQRUpgradeEdit",
        query: { mallid: this.mallId, id: row.Id, isedit: 1 },
      });
    },
    goRecordList(row) {
      this.$router.push({
        name: "XJZXQRUpgradeRecordList",
        query: { mallid: this.mallId, configId: row.Id },
      });
    },
    updateStatus(row, status) {
      const text = status === 1 ? "启用" : "停用";
      this.$confirm(`确定要${text}该活动吗？`, "温馨提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(async () => {
          const res = await updateXJZXQRUpgradeConfigStatus({
            Id: row.Id,
            Status: status,
            MallID: this.mallId,
          });
          if (res.m == 1 && res.d && res.d.bizCode == 1) {
            this.$message.success("操作成功");
            this.getList();
          }
        })
        .catch(() => {});
    },
    generateHandle(row) {
      this.qrForm = {
        Id: row.Id,
        Name: row.Name,
        ExportedNum: row.ExportedNum || 0,
        ExportNum: 0,
      };
      this.qrDialogVisible = true;
      this.$nextTick(() => {
        this.$refs.qrForm && this.$refs.qrForm.clearValidate();
      });
    },
    doGenerateQR() {
      this.$refs.qrForm.validate(async valid => {
        if (!valid) return;
        this.qrLoading = true;
        try {
          const res = await generateXJZXQRCodes({
            ConfigID: this.qrForm.Id,
            ExportNum: this.qrForm.ExportNum,
            MallID: this.mallId,
          });
          if (!res || !res.data) {
            this.$message.error("生成失败");
            return;
          }
          const blob = res.data;
          let fileName = `XJZX_QRCodes_${this._formatDate(new Date())}.zip`;
          const dispo =
            (res.headers &&
              (res.headers["content-disposition"] || res.headers["Content-Disposition"])) ||
            "";
          const match = dispo.match(/filename\*?=(?:utf-8'[^']*')?([^;]+)/i);
          if (match && match[1]) {
            try {
              fileName = decodeURIComponent(match[1].replace(/\"/g, "").trim());
            } catch (e) {
              fileName = match[1].replace(/\"/g, "").trim();
            }
          }
          this._downloadFile(blob, fileName);
          this.$message.success("生成成功");
          this.qrDialogVisible = false;
          this.getList();
        } catch (e) {
          this.$message.error("生成失败");
        } finally {
          this.qrLoading = false;
        }
      });
    },
    _formatDate(d) {
      const pad = n => (n < 10 ? "0" + n : "" + n);
      return (
        d.getFullYear() +
        pad(d.getMonth() + 1) +
        pad(d.getDate()) +
        pad(d.getHours()) +
        pad(d.getMinutes()) +
        pad(d.getSeconds())
      );
    },
    _downloadFile(blob, fileName) {
      const link = document.createElement("a");
      link.style.display = "none";
      link.href = URL.createObjectURL(blob);
      link.download = fileName;
      document.body.appendChild(link);
      link.click();
      URL.revokeObjectURL(link.href);
      document.body.removeChild(link);
    },
  },
};
</script>

<style lang="scss" scoped></style>