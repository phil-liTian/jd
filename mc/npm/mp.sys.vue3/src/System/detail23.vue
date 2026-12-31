<template>
  <div>
    <div class="dialog-search-box">
      <el-form ref="form" size="large" class="mg-b-20" label-width="100px">
        <el-row :gutter="24" class="mg-b-10">
          <el-col :span="8">
            <el-form-item label="团购名称">
              <el-input
                v-model.trim="searchData.keyword"
                placeholder="请输入"
                clearable
              ></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="分类">
              <el-select
                v-model="searchData.categoryId"
                filterable
                clearable
                placeholder="请选择"
                class="mg-l-10"
              >
                <el-option
                  v-for="item in cateGoryData"
                  :key="item.ID"
                  :label="item.Name"
                  :value="item.ID"
                  :class="
                    item.Level == 1 ? 'select-c-title' : 'select-c-context'
                  "
                >
                </el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="团购类型">
              <el-select
                v-model="searchData.dataType"
                filterable
                clearable
                placeholder="请选择"
                class="mg-l-10"
              >
                <el-option label="团购" :value="1"> </el-option>
                <el-option label="秒杀" :value="3"> </el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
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
          label="团购名称"
          width="180"
        ></el-table-column>
        <el-table-column
          prop="CategoryName"
          label="团购分类"
          width="180"
        ></el-table-column>
        <el-table-column
          prop="Type"
          label="团购类型"
          width="180"
        ></el-table-column>
        <el-table-column
          prop="Price"
          label="团购价"
          width="180"
        ></el-table-column>
        <el-table-column
          prop="Stock"
          label="当前库存"
          width="180"
        ></el-table-column>
        <el-table-column label="团购时间" width="180">
          <template v-slot="scope">
            <p>{{ scope.row.StartTime }}</p>
            <p>{{ scope.row.EndTime }}</p>
          </template>
        </el-table-column>
        <el-table-column prop="UpdateTime" label="最后修改" width="180">
          <template v-slot="scope">
            <span>{{ scope.row.UpdateTime }}</span>
            <span v-if="scope.row.Updator">,{{ scope.row.Updator }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="Name" label="状态" width="180">
          <template v-slot="scope">
            <span :class="StatusClass[scope.row.Status]">{{
              Status[scope.row.Status]
            }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="Name" label="上下架" width="180">
          <template v-slot="scope">
            {{ ShelfStatus[scope.row.ShelfStatus] }}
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
import { Status, StatusClass, ShelfStatus, mSysfunction } from "./utils/common";
import Pagination from "./components/Pagination/index.vue";
import { getCategory, getDetail } from "./api";
import { sortCateGory } from "./utils";
export default {
  //团购详情
  name: "TuanDetail",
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
      searchData: { keyword: "", categoryId: "", dataType: "" },
      cateGoryData: [],
      table: {
        loading: true,
        data: [],
        total: 0,
      },
      page: {
        pageIndex: 1,
        pageSize: 6,
      },
      Status,
      StatusClass,
      ShelfStatus,
    };
  },
  mounted() {
    this.loadCateGory();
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
        this.table.total = res.d?.TotalCount || 6;
        this.table.data = data || [];
        this.table.loading = false;
      });
    },
    loadCateGory() {
      let { mallId, iscross } = this;
      getCategory({
        mallID: Number(mallId),
        mSysfunction: mSysfunction.MallGrouponCategory,
        iscross,
      }).then((res) => {
        let data = res?.d || [];
        let cateGoryData = sortCateGory(data);
        this.cateGoryData = cateGoryData;
      });
    },
    optionCategoryHandle() {},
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