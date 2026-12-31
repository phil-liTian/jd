<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="6">
                <el-form-item label="任务名称">
                  <el-input v-model="searchData.PlanName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="IMS规则ID">
                  <el-input v-model="searchData.PlanId" clearable type="Number"></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="searchData.Status" placeholder="请选择" clearable>
                    <el-option label="启用" :value="1"> </el-option>
                    <el-option label="禁用" :value="0"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button size="small" type="primary" plain @click="addQuest()">新增任务</el-button>
          <el-button size="small" type="primary" plain @click="questRecord()">奖励记录</el-button>
        </div>
        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="ID" label="编号" width="100" align="center"></el-table-column>
            <el-table-column prop="PlanName" label="任务名称" > </el-table-column>
            <el-table-column prop="PlanId" label="IMS规则ID" width="120"> </el-table-column>
            <el-table-column prop="HasRewardBonus" label="奖励积分" width="120">
              <template slot-scope="{ row }">
                {{ row.HasRewardBonus ? row.RewardBonus + "积分" : "无" }}
              </template>
            </el-table-column>
            <el-table-column prop="HasRewardGreenBonus" label="奖励绿心" width="120">
              <template slot-scope="{ row }">
                {{ row.HasRewardGreenBonus ? row.RewardGreenBonus + "绿心" : "无" }}
              </template>
            </el-table-column>
              <el-table-column prop="HasCertificate" label="证书" width="120">
              <template slot-scope="{ row }">
                {{ row.HasCertificate ? "有" : "无" }}
              </template>
            </el-table-column>
            <el-table-column prop="CreateTime" label="创建时间" >
              <template slot-scope="{ row }">
                {{ $moment(row.CreateTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
            </el-table-column>
            <el-table-column label="状态" width="100">
              <template slot-scope="{ row }">
                {{ statusEnum[row.Status] }}
              </template>
            </el-table-column>
            <el-table-column prop="updateTime" label="修改人/修改时间">
              <template slot-scope="{ row }">
                {{ `${row.Updator}/${$moment(row.UpdateTime).format("YYYY-MM-DD HH:mm:ss")}` }}
              </template>
            </el-table-column>
            <el-table-column prop="operation" width="220" label="操作" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="editQuest(row.ID)">编辑</el-button>
                <el-button
                  type="text"
                  size="small"
                  @click="offQuest(row.ID, row.PlanName)"
                  v-if="row.Status == 1"
                  >禁用</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="onlineQuest(row.ID, row.PlanName)"
                  v-if="row.Status == 0"
                  >启用</el-button
                >
                <el-button type="text" size="small" @click="questRecord(row.ID)"
                  >奖励记录</el-button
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
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import customDateTime from "@/components/customDateTimeV2";
import { getGreenMemberQuestList, updateDonationProjectStatus ,updateGreenMemberQuestStatus} from "@/api/xtd-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, customDateTime },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        RuleName: "",
        RuleId: "",
        Status: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      statusEnum: {
        1: "启用",
        0: "禁用"
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
  },
  methods: {
    addQuest() {
      this.$router.push(`memberQuestEdit?mallid=${this.mallId}`);
    },
    editQuest(id) {
      this.$router.push(`memberQuestEdit?mallid=${this.mallId}&id=${id}`);
    },
    questRecord(id) {
      if (id) {
        this.$router.push(`memberQuestRecord?mallid=${this.mallId}&questId=${id}`);
      } else {
        this.$router.push(`memberQuestRecord?mallid=${this.mallId}`);
      }
    },
    offQuest(id, name) {
      this.$confirm(`将对【${name}】执行禁用操作, 是否确认?`, "禁用", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateGreenMemberQuestStatus({ id: id, status: 0 }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("禁用成功!");
                this.getList(1);
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        })
        .catch(() => {});
    },
    onlineQuest(id, name) {
      this.$confirm(`将对【${name}】执行启用操作, 是否确认?`, "启用", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateGreenMemberQuestStatus({ id: id, status: 1 }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("启用成功!");
                this.getList(1);
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        })
        .catch(() => {});
    },
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      getGreenMemberQuestList(this.searchData).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.tableData = response.d.data.data;
            this.table.total = response.d.data.totalCount;
            if (c) {
              this.table.pageIndex = 1;
              this.table.pageSize = 10;
            }
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    }
  }
};
</script>
<style scoped>
.top20 {
  margin-top: 20px;
}
.max {
  width: 100%;
}
.tiaozhengtip {
  margin-top: 10px;
  margin-left: 10px;
}
.upload-demo {
  display: inline-block;
  margin-left: 10px;
}
</style>
