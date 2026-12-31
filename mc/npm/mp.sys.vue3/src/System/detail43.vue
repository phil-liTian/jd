<template>
  <div>
    <div class="dialog-search-box">
      <el-form ref="form" size="large" class="mg-b-20">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="">
              <el-input
                v-model.trim="searchData.keyword"
                placeholder="请输入"
                clearable
              ></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item>
              <el-button
                size="middle"
                type="primary"
                round
                @click="searchHandle"
                >搜索</el-button
              >
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
    </div>
    <div class="dialog-result-box">
      <el-table
        v-loading="table.loading"
        :data="table.data"
        ref="multipleTable"
        stripe
        class="el-msg-table"
      >
        <el-table-column prop="ID" label="编号" width="180"></el-table-column>
        <el-table-column
          prop="Name"
          label="活动名称"
          width="180"
        ></el-table-column>
        <el-table-column label="活动时间" width="180">
          <template v-slot="scope">
            <p>{{ scope.row.StartTime }}</p>
            <p>{{ scope.row.EndTime }}</p>
          </template>
        </el-table-column>
        <el-table-column prop="Status" label="展示时间" width="180">
          <template v-slot="scope">
            <p>{{ scope.row.ShowStartTime }}</p>
            <p>{{ scope.row.ShowEndTime }}</p>
          </template>
        </el-table-column>
        <el-table-column prop="" label="需报名" width="180">
          <template v-slot="scope">
            <span>{{ scope.row.IsNeedSign ? "是" : "否" }}</span>
          </template>
        </el-table-column>
        <el-table-column label="最后修改" width="180">
          <template v-slot="scope">
            <span>{{ scope.row.UpdateTime }}</span
            ><span v-if="scope.row.Updator">,{{ scope.row.Updator }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="Status" label="状态" width="180">
          <template v-slot="scope">
            <span :class="StatusClass[scope.row.Status]">{{
              Status[scope.row.Status]
            }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="Operation" label="操作" fixed="right">
          <template v-slot="scope">
            <el-button
              type="text"
              size="small"
              @click="selectHandle(scope.row)"
              icon="el-icon-edit"
              >选择</el-button
            >
          </template>
        </el-table-column>
      </el-table>
    </div>
    <div class="dialog-pagination-box">
      <pagination
        v-show="table.total > 0"
        :total="table.total"
        :page.sync="page.pageIndex"
        layout="total, prev, pager, next,jumper"
        :limit.sync="page.pageSize"
        @pagination="paginationFunc"
      />
    </div>
  </div>
</template>
<script>
import { Status, StatusClass } from "./utils/common";
import Pagination from "./components/Pagination/index.vue";
import { getDetail } from "./api";
export default {
  //活动详情
  name: "ActivityDetail",
  components: { Pagination },
  props: {
    iscross: {
      type: Boolean,
      default: false,
    },
    detailType: {
      type: Number,
      default: 0,
    },
    mallId: {
      type: [Number, String],
      default: "",
    },
  },
  data() {
    return {
      searchData: { keyword: "" },
      table: {
        loading: true,
        data: [],
        total: 0,
      },
      page: {
        pageIndex: 1,
        pageSize: 10,
      },
      Status,
      StatusClass,
    };
  },
  mounted() {
    this.getDetail();
  },
  methods: {
    searchHandle() {
      this.page.pageIndex = 1;
      this.getDetail();
    },
    getDetail() {
      let { detailType: type, mallId, iscross } = this;
      let data = { ...this.searchData, ...this.page, type, mallId, iscross };

      this.table.loading = true;
      getDetail(data).then((res) => {
        let data = res.d?.DataList || [];
        this.table.total = res.d?.TotalCount || 0;
        this.table.data = data || [];
        this.table.loading = false;
      });
    },
    paginationFunc(data) {
      let { page } = data;
      this.page.pageIndex = page;
      this.getDetail();
    },
    selectHandle(row) {
      this.$emit("selectDetailHandle", row);
    },
  },
};
</script>