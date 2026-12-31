<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="searchform" label-width="170px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="藏品名称">
                  <el-input v-model="searchData.Name" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="藏品AppID">
                  <el-input v-model="searchData.CollectionAppID" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select
                    v-model="searchData.Status"
                    style="width: 100%"
                    clearable
                    placeholder="请选择状态"
                  >
                    <el-option :value="0" label="草稿"></el-option>
                    <el-option :value="1" label="已上架"></el-option>
                    <el-option :value="2" label="已下架"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="发行方">
                  <el-input v-model="searchData.Publisher" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="发售时间">
                  <el-date-picker
                    v-model="searchData.SaleTime"
                    type="daterange"
                    range-separator="至"
                    start-placeholder="开始日期"
                    value-format="yyyy-MM-dd"
                    end-placeholder="结束日期"
                    clearable
                  >
                  </el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="search">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button
            plain
            size="small"
            type="primary"
            style="margin-right: 15px"
            @click="addCollection(0)"
            >新建数字藏品</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="this.table.pageData"
            ref="multipleTable"
            stripe
            size="small"
            highlight-current-row
          >
            <el-table-column
              prop="Name"
              label="藏品名称"
              width="150"
              :show-overflow-tooltip="true"
            ></el-table-column>
            <el-table-column prop="CollectionAppID" label="藏品AppID" width="100"></el-table-column>
            <el-table-column prop="FormatPrice" label="价格" width="80"></el-table-column>

            <el-table-column prop="Publisher" label="发行方" width="120"></el-table-column>
            <el-table-column label="库存" prop="RemainCount" width="80">
              <template slot-scope="scope"
                ><el-link icon="el-icon-edit" @click="changeCount(scope.row)">{{
                  scope.row.RemainCount
                }}</el-link></template
              >
            </el-table-column>
            <el-table-column label="已销售" width="80">
              <template slot-scope="scope"
                >{{ scope.row.TotalCount - scope.row.RemainCount }}
              </template>
            </el-table-column>
            <el-table-column label="发售时间" width="180">
              <template slot-scope="scope"
                >{{ scope.row.StartTime }}<br />{{ scope.row.EndTime }}</template
              >
            </el-table-column>
            <el-table-column label="状态" prop="StatusStr" width="100"> </el-table-column>
            <el-table-column label="创建时间" prop="CreateTime" width="160"> </el-table-column>
            <el-table-column label="最后修改" :show-overflow-tooltip="true">
              <template slot-scope="scope">
                <span>{{ scope.row.Updator == null ? scope.row.Creator : scope.row.Updator }}</span
                ><br />
                <span>
                  {{ scope.row.UpdateTime == null ? scope.row.CreateTime : scope.row.UpdateTime }}
                </span>
              </template>
            </el-table-column>
            <el-table-column fixed="right" label="操作" min-width="120">
              <template slot-scope="scope">
                <el-button
                  v-if="scope.row.Status != 1"
                  @click="addCollection(scope.row.ID)"
                  type="text"
                  size="small"
                  >编辑</el-button
                >
                <el-button @click="buyRecord(scope.row.ID)" type="text" size="small"
                  >购买记录</el-button
                >
                <el-button
                  v-if="scope.row.Status == 1"
                  @click="updateStatus(scope.row.ID, -1)"
                  type="text"
                  size="small"
                  >下架</el-button
                >
                <br />
                <el-button
                  v-if="scope.row.Status != 1"
                  @click="updateStatus(scope.row.ID, 1)"
                  type="text"
                  size="small"
                  >上架</el-button
                >
                <el-button
                  v-if="scope.row.Status != 1"
                  @click="updateStatus(scope.row.ID, 0)"
                  type="text"
                  size="small"
                  >删除</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.totalCount > 0"
            :total="table.totalCount"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="doPagination"
          />
        </div>
      </div>
    </div>
    <el-dialog title="调整库存" :visible.sync="changeCountDialogVisible" width="30%" center>
      <div style="text-align: center">
        <el-radio-group v-model="changeValRadio" @change="changeRadioHandle">
          <el-radio :label="1" style="margin-right: 15px">增加</el-radio>
          <el-radio :label="-1" style="margin-right: 10px">减少</el-radio>
        </el-radio-group>
        <el-input-number
          v-model="changeVal"
          :precision="0"
          :min="1"
          :max="changeValMax"
        ></el-input-number>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="changeCountDialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="changeConfirm">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import {
  GetDigitalCollectionList,
  UpdateDigitalCollectionStatus,
  ChangeDigitalCollectionCount
} from "@/api/wuyeu-api";
import { mapGetters } from "vuex";
export default {
  components: {
    Pagination
  },
  data() {
    return {
      table: {
        pageIndex: 1,
        pageSize: 10,
        totalCount: 0,
        pageData: [],
        listLoading: true
      },
      searchData: { Status: "" },
      changeCountDialogVisible: false,
      changeVal: null,
      changeValRadio: 1,
      changeValMax: 99999,
      currentChnage: {}
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    addCollection(id) {
      this.$router.push({
        path: "/a/custom/nft/digitalCollectionEdit",
        query: { mallId: this.mallId, ID: id }
      });
    },
    buyRecord(id) {
      this.$router.push({
        path: "/a/custom/nft/orderList",
        query: { mallId: this.mallId, cid: id }
      });
    },
    updateStatus(id, status) {
      var op = status == 1 ? "上架" : status == 0 ? "删除" : "下架";
      this.$confirm("是否" + op + "该藏品?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          UpdateDigitalCollectionStatus({ ID: id, Status: status }).then(res => {
            if (res.m == 1) {
              this.$message.success("操作成功");
              this.search();
            }
          });
        })
        .catch(() => {});
    },
    async search() {
      this.table.pageIndex = 1;
      await this.getList();
    },
    async getList() {
      this.table.listLoading = true;
      this.searchData.pageSize = this.table.pageSize;
      if (this.searchData.SaleTime && this.searchData.SaleTime.length > 0) {
        this.searchData.StartTime = this.searchData.SaleTime[0] + " 00:00:00";
        this.searchData.EndTime = this.searchData.SaleTime[1] + " 23:59:59";
      }
      this.searchData.pageIndex = this.table.pageIndex;
      await GetDigitalCollectionList(this.searchData)
        .then(res => {
          this.table.listLoading = false;
          if (res != null && res.m == 1) {
            this.table.pageData = res.d;
            this.table.totalCount = res.c;
          } else {
            this.table.pageData = [];
            this.table.totalCount = 0;
          }
        })
        .catch(async () => {
          this.table.listLoading = false;
        });
    },
    doPagination(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
    changeCount(row) {
      this.changeCountDialogVisible = true;
      this.changeVal = null;
      this.changeValRadio = 1;
      this.changeValMax = 99999;
      this.currentChnage = row;
    },
    changeRadioHandle(e) {
      if (e == -1) {
        this.changeValMax = this.currentChnage.RemainCount;
        this.changeVal = null;
      } else {
        this.changeValMax = 99999;
        this.changeVal = null;
      }
      console.log(e);
    },
    changeConfirm() {
      ChangeDigitalCollectionCount({ ID: this.currentChnage.ID, Count: this.changeVal }).then(
        res => {
          if (res.m == 1) {
            this.$message.success("操作成功");
            this.search();
            this.changeCountDialogVisible = false;
          } else {
            this.$message.error(res.e);
          }
        }
      );
    }
  },
  mounted() {
    this.getList();
  }
};
</script>
<style scoped>
</style>
