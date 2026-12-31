<template>
  <div class="app-container">
    <div class="bonus-list-main pg-box">
      <page-head name="客服台积分列表" />
      <el-form
        ref="form"
        v-model="formData"
        class="memberpool-search-form search-form"
        size="large"
        label-width="170px"
        :rules="rules"
        :model="formData"
      >
        <el-row>
          <el-col :span="8">
            <el-form-item label="会员卡号" prop="card">
              <el-input v-model="formData.card" placeholder="请输入" maxlength="20" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="手机号" prop="mobile">
              <el-input v-model="formData.mobile" maxlength="30" placeholder="请输入" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item class="large-box" label="录入时间" prop="inputTime">
              <el-date-picker
                v-model="formData.inputTime"
                style="width: 100%"
                clearable
                type="datetimerange"
                range-separator="至"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
                :default-time="['00:00:00', '23:59:59']"
              />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="8">
            <el-form-item class="large-box" label="消费时间" prop="useTime">
              <el-date-picker
                v-model="formData.useTime"
                clearable
                type="datetimerange"
                style="width: 100%"
                range-separator="至"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
                :default-time="['00:00:00', '23:59:59']"
              />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="8">
            <el-form-item label prop>
              <el-button round size="small" icon="el-icon-search" @click="searchTable()"
                >搜索</el-button
              >
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <div class="btns-box">
        <el-button
          v-if="checkPermission('ConsBonusHistoryInsert')"
          type="primary"
          plain
          size="small"
          @click="
            $router.push(
              `/point/serviceinput?projectId=${$store.getters.projectId}&groupId=${$store.getters.groupId}`
            )
          "
          >录入消费积分</el-button
        >
        <el-button
          v-if="checkPermission('CsTicketBonusListExport') && table.total > 0"
          icon="el-icon-download"
          plain
          size="small"
          type="primary"
          @click="exportHandle"
          >导出</el-button
        >
      </div>
      <div class="pg-result-box hasloading">
        <LoadingArea v-show="table.loading" />
        <transition name="fade">
          <el-table
            v-if="table.data && table.data.length"
            ref="multipleTable"
            :data="table.data"
            stripe
          >
            <el-table-column prop="cardNo" label="会员卡号" fixed min-width="140" />
            <el-table-column prop="mobile" label="手机号" min-width="120" />
            <el-table-column prop="approvedTime" label="录入时间" min-width="160" />
            <el-table-column prop="shopName" label="商户" min-width="120" />
            <el-table-column prop="amount" label="积分金额" min-width="120" />
            <el-table-column prop="tradeTime" label="消费时间" min-width="160" />
            <el-table-column prop="remark" label="备注" min-width="160">
              <template slot-scope="{ row }">
                <span :title="row.remark">{{ row.remark | remarkFilter }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="bonus" label="获得积分值" min-width="120">
              <template slot-scope="{ row }">
                <span :class="Number(row.bonus) >= 0 ? 'green' : 'red'">{{ row.bonus }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="verifyMsg" label="失败原因" min-width="160" />
            <el-table-column prop="updateTime" label="最后更新时间" min-width="160" />
            <el-table-column prop="operation" label="操作" min-width="160" fixed="right">
              <template slot-scope="{ row }">
                <el-button
                  v-if="row.posTicketBonusStatus == 3"
                  type="text"
                  size="small"
                  @click="goHandle(row.id)"
                  >处理</el-button
                >
                <el-button v-else type="text" size="small" @click="goDetail(row.id)"
                  >查看</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </transition>
        <EmptyArea v-show="!table.loading && !table.data.length" />
      </div>
      <div class="pg-pagination-box">
        <pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="pageIndex"
          :limit.sync="pageSize"
          @pagination="pagination"
        />
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination";
import { getBonusList, exportCsTicketBonus } from "@/api/memberpool";
import { parseTime } from "@/utils/index";
import pageHead from "@/components/pagehead";
import { validateMobile } from "@/utils/validate";

export default {
  name: "CustomerServiceList",
  components: {
    Pagination,
    pageHead
  },
  data() {
    return {
      formData: {
        card: "",
        mobile: "",
        inputTime: ["", ""],
        useTime: ["", ""]
      },
      rules: {
        mobile: [{ required: false, message: "请输入手机号", trigger: "foucus" }]
      },
      table: {
        loading: true,
        data: [],
        total: 0
      },
      pageIndex: 1,
      pageSize: 10,
      pagePreIndex: 1
    };
  },
  beforeRouteLeave(to, from, next) {
    if (to.name == "customer-service-detail") {
      this.$store.dispatch("app/cacheComponent", [from.name]);
    } else {
      this.$store.dispatch("app/cacheComponent", []);
    }

    next();
  },
  activated() {
    this.getList();
  },
  created() {
    this.getList();
  },
  computed: {
    ...mapGetters(["groupId", "projectId"])
  },
  methods: {
    pagination(val) {
      this.pageSize = val.limit;
      this.pageIndex = val.page;
      this.getList();
    },
    searchTable() {
      this.$refs.form.validate(valid => {
        if (!valid) {
          return false;
        }
        this.table.loading = true;
        this.table.data = [];
        this.pageIndex = 1;
        this.pageSize = 10;
        this.getList();
      });
    },
    getList() {
      this.table.loading = true;
      getBonusList({
        groupId: this.$store.getters.groupId,
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
        prePageIndex: this.pagePreIndex,
        projectId: this.$store.getters.projectId,
        approvedTimeEnd:
          this.formData.inputTime && this.formData.inputTime[1]
            ? parseTime(this.formData.inputTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
            : "",
        approvedTimeStart:
          this.formData.inputTime && this.formData.inputTime[0]
            ? parseTime(this.formData.inputTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
            : "",
        cardNo: this.formData.card,
        mobile: this.formData.mobile,
        tradeTimeEnd:
          this.formData.useTime && this.formData.useTime[1]
            ? parseTime(this.formData.useTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
            : "",
        tradeTimeStart:
          this.formData.useTime && this.formData.useTime[0]
            ? parseTime(this.formData.useTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
            : ""
      })
        .then(res => {
          // console.log(res)
          this.table.loading = false;
          if (res && res.bizCode == 1) {
            this.pagePreIndex = this.pageIndex;
            this.table.data = res.data.list;
            this.table.total = res.data.totalCount;
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(err => {
          this.table.loading = false;
          this.table.data = [];
          this.table.total = 0;
        });
    },
    goDetail(id) {
      this.$router.push(
        `/point/servicedetail?projectId=${this.$store.getters.projectId}&groupId=${this.$store.getters.groupId}&id=${id}`
      );
    },
    goHandle(id) {
      this.$router.push(
        `/point/servicehandle?projectId=${this.$store.getters.projectId}&groupId=${this.$store.getters.groupId}&id=${id}`
      );
    },
    exportHandle() {
      this.$showExport
        .show({
          totalNum: this.table.total
        })
        .then(res => {
          if (res.type) {
            this.exportCsTicketBonus(res.type);
          }
        });
    },
    async exportCsTicketBonus(exportCount) {
      const approvedTimeStart =
        this.formData.inputTime && this.formData.inputTime[0]
          ? parseTime(this.formData.inputTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const approvedTimeEnd =
        this.formData.inputTime && this.formData.inputTime[1]
          ? parseTime(this.formData.inputTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const tradeTimeStart =
        this.formData.useTime && this.formData.useTime[0]
          ? parseTime(this.formData.useTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const tradeTimeEnd =
        this.formData.useTime && this.formData.useTime[1]
          ? parseTime(this.formData.useTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const submitdata = {
        groupId: this.$store.getters.groupId,
        pageIndex: this.pageIndex,
        pageSize: exportCount,
        prePageIndex: this.pagePreIndex,
        projectId: this.$store.getters.projectId,
        approvedTimeEnd: approvedTimeEnd,
        approvedTimeStart: approvedTimeStart,
        cardNo: this.formData.card,
        mobile: this.formData.mobile,
        tradeTimeEnd: tradeTimeEnd,
        tradeTimeStart: tradeTimeStart
      };
      let res = await exportCsTicketBonus(submitdata),
        { bizCode, data, msg } = res || {};
      if (bizCode == 1) {
        if (data) {
          let that = this,
            { groupId, projectId } = this;
          this.$confirm("任务生成成功, 是否前往下载中心?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "success"
          })
            .then(() => {
              that.$router.push({
                name: "exportList",
                query: { orgId: groupId, projectId, appId: 5 }
              });
            })
            .catch(() => {});
        } else {
          this.$message({
            message: msg,
            type: "warning",
            onClose: () => {}
          });
        }
      }
    }
  },
  filters: {
    statusHandle(val) {
      if (!val) return "";
      return {
        1: "待审核",
        2: "已审核",
        3: "驳回"
      }[val];
    },
    remarkFilter(val) {
      if (!val) return "";
      if (val.length > 20) {
        return val.slice(0, 20) + "...";
      }
      return val;
    }
  }
};
</script>

<style lang="scss" scoped>
.bonus-list-main {
  .memberpool-search-form {
    padding: 20px 20px 0;
  }
  .under-line {
    color: #409eff;
    text-decoration: underline;
  }
  .green {
    color: #67c23a;
  }
  .red {
    color: #f56c6c;
  }
}
</style>
