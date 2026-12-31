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
                <el-form-item label="活动ID：" prop="ConfigID">
                  <el-input
                    v-model="form.ConfigID"
                    placeholder="请输入活动ID"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号：" prop="Mobile">
                  <el-input
                    v-model="form.Mobile"
                    placeholder="请输入手机号"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="是否已使用：" prop="IsUse">
                  <el-select
                    v-model="form.IsUse"
                    style="width: 100%"
                    placeholder="请选择"
                    clearable
                  >
                    <el-option label="未使用" :value="0"></el-option>
                    <el-option label="已使用" :value="1"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="升级状态：" prop="UpgradeStatus">
                  <el-select
                    v-model="form.UpgradeStatus"
                    style="width: 100%"
                    placeholder="请选择"
                    clearable
                  >
                    <el-option
                      v-for="item in upgradeStatusOptions"
                      :key="item.Code"
                      :label="item.Desc"
                      :value="item.Code"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="领取时间：" prop="StartTime">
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
          <el-button
            plain
            size="small"
            type="primary"
            :loading="exportLoading"
            @click="exportHandle"
            >导出参与记录</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="table.data" stripe>
            <el-table-column prop="ID" label="ID" width="120"></el-table-column>
            <el-table-column prop="ConfigID" label="活动ID" width="120"></el-table-column>
            <el-table-column
              prop="ConfigName"
              label="活动名称"
              min-width="180"
              show-overflow-tooltip
            ></el-table-column>
            <el-table-column
              prop="VCode"
              label="二维码"
              min-width="160"
              show-overflow-tooltip
            ></el-table-column>
            <el-table-column label="是否已使用" width="100">
              <template slot-scope="{ row }">
                {{ row.IsUse ? "是" : "否" }}
              </template>
            </el-table-column>
            <el-table-column prop="UserId" label="用户ID" width="140">
              <template slot-scope="{ row }">
                {{ !row.UserId ? "" : row.UserId }}
              </template>
            </el-table-column>
            <el-table-column prop="Mobile" label="手机号" width="140"></el-table-column>
            <el-table-column prop="CardNo" label="会员卡号" width="160"></el-table-column>
            <el-table-column
              prop="CardTypeNameBefore"
              label="升级前等级"
              width="140"
            ></el-table-column>
            <el-table-column
              prop="CardTypeNameAfter"
              label="升级后等级"
              width="140"
            ></el-table-column>
            <el-table-column prop="CardLevelBefore" label="升级前Level" width="110">
              <template slot-scope="{ row }">
                {{ row.CardLevelBefore == null ? "--" : row.CardLevelBefore }}
              </template>
            </el-table-column>
            <el-table-column prop="TargetCardLevel" label="目标Level" width="100">
              <template slot-scope="{ row }">
                {{ row.TargetCardLevel == null ? "--" : row.TargetCardLevel }}
              </template>
            </el-table-column>
            <el-table-column label="升级状态" width="110">
              <template slot-scope="{ row }">
                {{ getUpgradeStatusName(row.UpgradeStatus) }}
              </template>
            </el-table-column>
            <el-table-column prop="RewardTime" label="领取时间" width="170"></el-table-column>
            <el-table-column prop="CreateTime" label="创建时间" width="170"></el-table-column>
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
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination";
import {
  getXJZXQRUpgradeRecordList,
  getXJZXUpgradeStatusEnums,
  exportXJZXQRUpgradeRecordList,
} from "@/api/xjzx-api";

export default {
  components: { Pagination },
  data() {
    return {
      form: {
        ConfigID: "",
        Mobile: "",
        IsUse: "",
        UpgradeStatus: "",
        StartTime: "",
        EndTime: "",
      },
      upgradeStatusOptions: [],
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        data: [],
        listLoading: false,
      },
      exportLoading: false,
    };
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
  async mounted() {
    if (this.$route.query.configId) {
      this.form.ConfigID = String(this.$route.query.configId);
    }
    await this.loadStatusEnums();
    this.getList();
  },
  methods: {
    async loadStatusEnums() {
      try {
        const res = await getXJZXUpgradeStatusEnums({ MallID: this.mallId });
        if (res.m == 1 && res.d && res.d.bizCode == 1 && Array.isArray(res.d.data)) {
          this.upgradeStatusOptions = res.d.data || [];
        }
      } catch (e) {
        console.error("获取升级状态枚举失败:", e);
      }
    },
    getUpgradeStatusName(code) {
      if (code == null) return "";
      const item = this.upgradeStatusOptions.find(x => x.Code === code);
      return item ? item.Desc : "";
    },
    buildRequestData() {
      const data = { ...this.form, MallID: this.mallId };
      if (data.ConfigID === "" || data.ConfigID == null) {
        delete data.ConfigID;
      } else {
        data.ConfigID = Number(data.ConfigID);
      }
      if (data.IsUse === "" || data.IsUse == null) {
        delete data.IsUse;
      }
      if (data.UpgradeStatus === "" || data.UpgradeStatus == null) {
        delete data.UpgradeStatus;
      }
      if (!data.StartTime) {
        delete data.StartTime;
        delete data.EndTime;
      }
      return data;
    },
    async getList() {
      this.table.listLoading = true;
      try {
        const data = {
          ...this.buildRequestData(),
          pageIndex: this.table.pageIndex,
          pageSize: this.table.pageSize,
        };
        const res = await getXJZXQRUpgradeRecordList(data);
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
      this.form = {
        ConfigID: "",
        Mobile: "",
        IsUse: "",
        UpgradeStatus: "",
        StartTime: "",
        EndTime: "",
      };
      this.getSearchList();
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.getList();
    },
    async exportHandle() {
      this.exportLoading = true;
      try {
        const data = this.buildRequestData();
        const res = await exportXJZXQRUpgradeRecordList(data);
        if (!res || !res.data) {
          this.$message.error("导出失败");
          return;
        }
        const blob = res.data;
        let fileName = `新嘉中心扫码升级参与记录-${this._formatDate(new Date())}.xlsx`;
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
        this.$message.success("导出成功");
      } catch (e) {
        this.$message.error("导出失败");
      } finally {
        this.exportLoading = false;
      }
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