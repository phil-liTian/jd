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
              <el-col :span="8">
                <el-form-item label="标签">
                  <el-input placeholder="请输入标签名称" v-model="searchData.LabelName" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="星级">
                  <el-select v-model="searchData.StarLevel" clearable>
                    <el-option :label="'1'" :value="1"></el-option>
                    <el-option :label="'2'" :value="2"></el-option>
                    <el-option :label="'3'" :value="3"></el-option>
                    <el-option :label="'4'" :value="4"></el-option>
                    <el-option :label="'5'" :value="5"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="反馈时间">
                  <custom-date-time
                    ref="customTime"
                    v-model="searchData"
                    beginKey="TimeStart"
                    endKey="TimeEnd"
                  ></custom-date-time>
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
          <el-button plain size="small" @click="exportRecord" type="primary">导出</el-button>
          <el-button plain size="small" @click="showLabel" type="primary">标签管理</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="CardNo" label="会员ID"></el-table-column>
            <el-table-column prop="Mobile" label="手机号"></el-table-column>
            <el-table-column prop="StarLevel" label="星级评论"></el-table-column>
            <el-table-column prop="LabelName" label="标签"></el-table-column>
            <el-table-column
              prop="Content"
              label="反馈内容"
              show-overflow-tooltip
              width="250"
            ></el-table-column>
            <el-table-column prop="CreateTime" label="反馈时间"></el-table-column>
            <el-table-column label="操作" width="250" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="show(row)">查看</el-button>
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
    <el-dialog
      :title="'查看详情'"
      :visible.sync="isShowEditDialog"
      width="60%"
      v-if="isShowEditDialog"
    >
      <el-form :model="dialogFormData" label-width="180px" ref="dialogFormData">
        <el-form-item label="会员ID：" prop="CardNo" class="wd-700">
          {{ dialogFormData.CardNo }}
        </el-form-item>
        <el-form-item label="手机号：" prop="Mobile" class="wd-700">
          {{ dialogFormData.Mobile }}
        </el-form-item>
        <el-form-item label="星级评论：" prop="StarLevel" class="wd-700">
          {{ dialogFormData.StarLevel }}
        </el-form-item>
        <el-form-item label="标签：" prop="LabelName" class="wd-700">
          {{ dialogFormData.LabelName }}
        </el-form-item>
        <el-form-item label="反馈内容：" prop="Content" class="wd-700">
          {{ dialogFormData.Content }}
        </el-form-item>
           <el-form-item label="反馈时间：" prop="CreateTime" class="wd-700">
          {{ dialogFormData.CreateTime }}
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowEditDialog = false">取 消</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { getAppCommentList } from "@/api/hj-api";
import { mapGetters } from "vuex";
import customDateTime from "@/components/customDateTimeV2";
export default {
  components: { Pagination, customDateTime },
  data() {
    return {
      searchData: {
        StarLevel: "",
        LabelName: "",
        TimeStart: "",
        TimeEnd: "",
        pageIndex: 1,
        pageSize: 10
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      isShowEditDialog: false,
      dialogFormData: {
        Name: "",
        Id: "",
        Rank: "",
        IsModifyRank: false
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
    show(row) {
      this.dialogFormData = row;
      debugger
      this.isShowEditDialog = true;
    },
    exportRecord() {
      let data = { ...this.searchData };
      data.mallId = this.mallId;
      let dataList = Object.entries(data);
      let _resResult = dataList.map(item => {
        if (item[1]) {
          return item[0] + "=" + item[1];
        } else {
          return "";
        }
      });
      _resResult = _resResult.filter(item => item);
      let parm = _resResult.join("&");
      window.open(
        `${process.env.VUE_APP_LOCAL}api/customv3/HJ/AppComment/ExportCommentRecordList?${parm}`
      );
    },
    reset() {
      this.searchData.pageIndex = 1;
      this.searchData.pageSize = 10;
    },
    async getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      getAppCommentList(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d.data.data;
          this.table.total = response.d.data.totalCount;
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
    },
    showLabel(){
       window.open(
        `AppCommentLabelList?mallid=${this.mallId}`
       )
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
</style>
