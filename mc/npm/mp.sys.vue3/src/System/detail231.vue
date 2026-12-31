<template>
  <div>
    <div class="dialog-search-box">
      <el-form ref="form" size="large" class="mg-b-20 set_form">
        <el-row :gutter="24" class="mg-b-10">
          <el-col :span="8">
            <el-form-item label="客服名称" label-width="90px">
              <el-input
                v-model="searchData.kfName"
                placeholder="请输入"
                clearable
              ></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="商户" label-width="90px">
              <el-select
                v-model="searchData.shopId"
                filterable
                clearable
                placeholder="请选择"
                style="width: 100%"
              >
                <el-option
                  v-for="item in shopsData"
                  :key="item.ID"
                  :value="item.ID"
                  :label="`[${item.ID}]${item.ShopName}`"
                >
                </el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="客服属性" label-width="90px">
              <el-select
                v-model="searchData.kfAttribute"
                clearable
                placeholder="请选择"
                style="width: 100%"
              >
                <el-option
                  v-for="item in kfAttributeOptions"
                  :key="item.value"
                  :value="item.value"
                  :label="item.label"
                >
                </el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24" class="mg-b-10">
          <el-col :span="8">
            <el-form-item label="客服类型" label-width="90px">
              <el-select
                v-model="searchData.kfType"
                clearable
                placeholder="请选择"
                style="width: 100%"
              >
                <el-option
                  v-for="item in kfTypeOptions"
                  :key="item.value"
                  :value="item.value"
                  :label="item.label"
                >
                </el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="应用场景" label-width="90px">
              <el-select
                v-model="searchData.scene"
                clearable
                placeholder="请选择"
                style="width: 100%"
              >
                <el-option
                  v-for="item in sceneOptions"
                  :key="item.value"
                  :value="item.value"
                  :label="item.label"
                >
                </el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="客服ID" label-width="90px">
              <el-input
                v-model="searchData.id"
                placeholder="请输入"
                clearable
              ></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label-width="90px">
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
        <el-table-column prop="id" label="客服ID"></el-table-column>
        <el-table-column prop="name" label="客服名称"></el-table-column>
        <el-table-column prop="scene" label="应用场景">
          <template v-slot="scope">
            <span>{{
              scope.row.scene && scope.row.scene.length
                ? scope.row.scene.map(m => sceneMap[m]).join(",")
                : ""
            }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="kfAttribute" label="客服属性">
          <template v-slot="scope">
            <span>{{ kfAttributeMap[scope.row.kfAttribute] }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="kfType" label="客服类型">
          <template v-slot="scope">
            <span>{{ kfTypeMap[scope.row.kfType] }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="shopName" label="所属商户"></el-table-column>
        <el-table-column prop="remark" label="备注"></el-table-column>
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
        :limit.sync="page.pageSize"
        layout="total, prev, pager, next,jumper"
        @pagination="paginationFunc"
      />
    </div>
  </div>
</template>
<script>
import Pagination from "./components/Pagination/index.vue";
import { getShops, getChannels, getModuleList } from "./api";
export default {
  //企微客服详情
  name: "KfDetail",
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
      searchData: {
        id: "",
        shopId: "",
        kfAttribute: "",
        kfName: "",
        kfType: "",
        scene: "",
      },
      shopsData: [],
      channelData: [],
      table: {
        loading: true,
        data: [],
        total: 0,
      },
      page: {
        pageIndex: 1,
        pageSize: 10,
      },
      kfTypeOptions: [
        { label: "商场客服", value: "1" },
        { label: "商户客服", value: "2" },
      ],
      kfAttributeOptions: [
        { label: "商场企微客服", value: "2" },
        { label: "第三方企微客服", value: "3" },
      ],
      sceneOptions: [
        { label: "商场小程序客服", value: "1" },
        { label: "电商客服", value: "2" },
      ],
    };
  },
  computed: {
    kfTypeMap() {
      return this.handleOptionData(this.kfTypeOptions);
    },
    kfAttributeMap() {
      return this.handleOptionData(this.kfAttributeOptions);
    },
    sceneMap() {
      return this.handleOptionData(this.sceneOptions);
    },
  },
  mounted() {
    this.getShops();
    this.getChannels();
    this.getDetail();
  },
  methods: {
    handleOptionData(list) {
      return list.reduce((acc, cur) => {
        acc[cur.value] = cur.label;
        return acc;
      }, {});
    },
    searchHandle() {
      this.page.pageIndex = 1;
      this.getDetail();
    },
    getDetail() {
      let { mallId } = this;
      let data = { ...this.searchData, ...this.page, mallId };

      this.table.loading = true;
      getModuleList(data).then((res) => {
        let data = res.d?.data?.data || [];
        this.table.total = res.d?.data?.totalCount || 0;
        this.table.data = data || [];
        this.table.loading = false;
      });
    },
    paginationFunc(data) {
      let { page } = data;
      this.page.pageIndex = page;
      this.getDetail();
    },
    getShops() {
      let { mallId, iscross } = this;
      getShops({ mallId, iscross }).then((res) => {
        this.shopsData = res?.d || [];
      });
    },
    getChannels() {
      let { iscross } = this;
      getChannels({ iscross }).then((res) => {
        this.channelData = res?.d || [];
      });
    },
    spanMethod({ columnIndex }) {
      if ([4].includes(columnIndex)) {
        return {
          rowspan: 1,
          colspan: 3,
        };
      } else if ([5, 6].includes(columnIndex)) {
        return {
          rowspan: 0,
          colspan: 0,
        };
      }
    },
    optionCategoryHandle() {},
    selectHandle(row) {
      this.$emit("selectDetailHandle", row, this.detailType);
    },
  },
};
</script>
<style scoped lang="scss">
:deep(.product-span) {
  display: inline-block;
}
.set_form {
  :deep(.el-form-item) {
    margin-bottom: 0px;
  }
}
</style>