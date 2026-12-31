<template>
  <div class="iframe-customer">
    <el-form :model="searchForm" label-width="130px" size="large">
      <el-row :gutter="24">
        <el-col :span="8">
          <el-form-item label="客服ID：" prop="id">
            <el-input
              class="wd-320"
              style="max-width:100%;"
              v-model="searchForm.id"
              placeholder="请输入"
              clearable
            />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="客服属性：" prop="kfAttribute">
            <el-select
              class="wd-320"
              style="max-width:100%;"
              v-model="searchForm.kfAttribute"
              placeholder="请选择"
            >
              <el-option
                v-for="item in optionsAttribute"
                :key="item.id"
                :label="item.name"
                :value="item.id"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="客服类型：" prop="kfType">
            <el-select
              class="wd-320"
              style="max-width:100%;"
              v-model="searchForm.kfType"
              placeholder="请选择"
            >
              <el-option
                v-for="item in optionsType"
                :key="item.id"
                :label="item.name"
                :value="item.id"
              />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row :gutter="24">
        <el-col :span="8">
          <el-form-item label="应用场景：" prop="scene">
            <el-select
              class="wd-320"
              style="max-width:100%;"
              v-model="searchForm.scene"
              placeholder="请选择"
            >
              <el-option
                v-for="item in optionsScene"
                :key="item.id"
                :label="item.name"
                :value="item.id"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="所属商户：" prop="shopId">
            <el-select
              class="wd-320"
              style="max-width:100%;"
              v-model="searchForm.shopId"
              clearable
              filterable
              placeholder="请选择"
              @change="handleGetShopName"
            >
              <el-option
                v-for="item in optionsShop"
                :key="item.id"
                :label="item.name"
                :value="item.id"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="客服名称：" prop="kfName">
            <el-input
              class="wd-320"
              style="max-width:100%;"
              v-model="searchForm.kfName"
              placeholder="请输入"
              clearable
            />
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button
          size="default"
          plain
          type="primary"
          style="margin-right: 15px"
          @click="handleSearch"
          icon="el-icon-search"
          >查询</el-button
        >
      </el-form-item>
    </el-form>

    <div class="mg-result-box">
      <el-radio-group v-model="id" style="width: 100%">
        <el-table
          v-loading="tableData.loading"
          :data="tableData.data"
          stripe
          style="width: 100%;"
          @row-click="rowClick"
        >
          <el-table-column label="" width="100">
            <template v-slot="scope">
              <el-radio :label="scope.row.id">{{ "" }}</el-radio>
            </template>
          </el-table-column>
          <el-table-column prop="id" label="客服ID"> </el-table-column>
          <el-table-column prop="name" label="客服名称"></el-table-column>
          <el-table-column label="应用场景">
            <template v-slot="scope">
              {{ scope.row.sceneNames }}
            </template>
          </el-table-column>
          <el-table-column label="客服属性">
            <template v-slot="scope">
              <span v-if="scope.row.kfAttribute === 1">猫酷企微客服</span>
              <span v-if="scope.row.kfAttribute === 2">项目企微客服</span>
              <span v-if="scope.row.kfAttribute === 3">第三方企微客服</span>
            </template>
          </el-table-column>
          <el-table-column label="客服类型">
            <template v-slot="scope">
              <span v-if="scope.row.kfType === 1">项目客服</span>
              <span v-if="scope.row.kfType === 2">商户客服</span>
            </template>
          </el-table-column>
          <el-table-column prop="shopName" label="所属商户"></el-table-column>
          <el-table-column prop="remark" label="备注"></el-table-column>
        </el-table>
      </el-radio-group>

      <div class="mg-pagination-box">
        <pagination
          v-show="tableData.totalCount > 0"
          :total="tableData.totalCount"
          :page.sync="tableData.pageIndex"
          :limit.sync="tableData.pageSize"
          @pagination="paginationFunc"
        />
      </div>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination";
import { getShopDownListApi, getKfModuleListApi } from "@/api/wecom";

export default {
  components: { Pagination },
  data() {
    return {
      id: 0,
      name: "",
      type: 4,
      searchForm: {
        mallId: 0,
        id: "",
        kfAttribute: 0,
        kfType: 0,
        scene: 0,
        shopId: "",
        shopName: "",
        kfName: ""
      },
      tableData: {
        data: [],
        pageIndex: 1,
        pageSize: 10,
        loading: true,
        totalCount: 0
      },
      isSaving: false,
      optionsAttribute: [
        {
          id: 0,
          name: "全部"
        },
        // {
        //   id: 1,
        //   name: "猫酷企微客服"
        // },
        {
          id: 2,
          name: "项目企微客服"
        },
        {
          id: 3,
          name: "第三方企微客服"
        }
      ],
      optionsType: [
        {
          id: 0,
          name: "全部"
        },
        {
          id: 1,
          name: "项目客服"
        },
        {
          id: 2,
          name: "商户客服"
        }
      ],
      optionsScene: [
        {
          id: 0,
          name: "全部"
        },
        {
          id: 1,
          name: "项目小程序客服"
        },
        {
          id: 2,
          name: "电商客服"
        }
      ],
      optionsShop: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getMessage();
  },
  methods: {
    getMessage() {
      window.addEventListener("message", e => {
        const { type, data } = e.data;
        if (type === `mp-wecom-${this.type}-open-message`) {
          let { id = 0, shopId = 0 } = data;
          if (!this.searchForm.mallId) {
            this.searchForm.mallId = this.mallId;
          }

          if (id && id != 0) {
            this.id = +id;
            this.searchForm.id = +id;
          } else {
            this.id = "";
            this.name = "";
            this.searchForm.id = "";
          }

          if (shopId && shopId != 0) {
            this.searchForm.shopId = shopId;
            this.getShopList(() => {
              this.getList();
            });
          } else {
            this.searchForm.shopId = "";
            this.searchForm.shopName = "";
            this.getShopList();
            this.getList();
          }
        } else if (type === `mp-wecom-${this.type}-confirm-message`) {
          if (!this.tableData.data.length) {
            this.$message({
              message: "筛选数据不能为空",
              type: "error"
            });
            return;
          }
          if (this.id && this.id != 0) {
            this.saveData();
          } else {
            this.$message({
              message: "请选择客服",
              type: "error"
            });
          }
        }
      });
    },
    async getList(isFirst = true) {
      if (isFirst) {
        this.tableData = {
          data: [],
          pageIndex: 1,
          pageSize: 10,
          loading: true,
          totalCount: 0
        };
      }

      const params = {
        mallId: this.mallId,
        pageIndex: this.tableData.pageIndex,
        pageSize: this.tableData.pageSize,
        ...this.searchForm
      };

      try {
        const res = await getKfModuleListApi(params);
        if (res.m === 1 && res.d?.bizCode === 1) {
          const result = res.d?.data?.data ? res.d.data.data : [];
          const totalCount = res.d?.data?.totalCount ? res.d.data.totalCount : 0;

          result.forEach(item => {
            item.sceneNames = this.optionsScene
              .filter(item2 => item.scene && item.scene.includes(item2.id))
              .map(item => item.name)
              .join(";");
          });

          // 如果搜索结果不包含已选中数据，清除已选中数据
          if (this.id && this.id != 0) {
            const targetData = result.find(item => item.id == this.id);
            if (targetData) {
              this.name = targetData.name;
            } else {
              this.id = 0;
              this.name = "";
            }
          }

          this.tableData.data = result;
          this.tableData.totalCount = totalCount;
        } else {
          this.tableData.data = [];
          this.tableData.totalCount = 0;
        }
      } catch (e) {}

      this.tableData.loading = false;
    },
    async saveData() {
      if (this.isSaving) return;
      this.isSaving = true;
      window.parent.postMessage(
        {
          type: `mp-wecom-${this.type}-close-message`,
          data: {
            id: this.id,
            name: this.name
          }
        },
        "*"
      );
      this.isSaving = false;
    },
    handleSearch() {
      this.getList();
    },
    paginationFunc(e) {
      this.tableData.pageIndex = e.page;
      this.tableData.pageSize = e.limit;
      this.getList(false);
    },
    async getShopList(cb) {
      try {
        const res = await getShopDownListApi({
          mallId: this.mallId
        });
        if (res.m === 1 && res.d?.bizCode === 1) {
          const result = res.d.data || [];
          this.optionsShop = result.map(item => {
            return {
              id: item.shopId,
              name: item.shopName
            };
          });

          // 切换搜索商户名
          cb && this.handleGetShopName(this.searchForm.shopId);
        }
      } catch (e) {}
      cb && cb();
    },
    handleGetShopName(val) {
      if (val) {
        const item = this.optionsShop.find(item => item.id == val);
        if (item) {
          this.searchForm.shopName = item.name;
        }
      } else {
        this.searchForm.shopName = "";
      }
    },
    rowClick(row) {
      this.id = row.id;
      this.name = row.name;
    }
  }
};
</script>

<style scoped lang="scss">
.iframe-customer {
  min-height: 500px;
}
</style>
