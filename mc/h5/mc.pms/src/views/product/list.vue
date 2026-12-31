<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="产品">
                  <el-input
                    v-model="searchData.product"
                    placeholder="请输入产品ID或产品名称"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="产品属性">
                  <el-select
                    v-model="searchData.prodType"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="系统"></el-option>
                    <el-option :value="2" label="应用"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="产品类型">
                  <el-select
                    v-model="searchData.prodLabel"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="项目层产品"></el-option>
                    <el-option :value="2" label="集团层产品"></el-option>
                    <el-option :value="3" label="BI项目组产品"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="开发者">
                  <el-select
                    v-model="searchData.developer"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="猫酷"></el-option>
                    <el-option :value="2" label="第三方"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="一级分类">
                  <el-select
                    v-model="searchData.categoryId"
                    style="width: 100%"
                    clearable
                    filterable
                    @change="getCategorySecondList"
                  >
                    <el-option
                      v-for="item in categoryList"
                      :key="item.id"
                      :value="item.id"
                      value-key="id"
                      :label="'[' + item.id + ']' + item.catName"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="二级分类">
                  <el-select
                    v-model="searchData.categorySecondId"
                    style="width: 100%"
                    clearable
                    filterable
                    @change="categorySecondChange"
                  >
                    <el-option
                      v-for="item in categorySecondList"
                      :key="item.id"
                      :value="item.id"
                      value-key="id"
                      :label="'[' + item.id + ']' + item.catName"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="功能状态">
                  <el-select
                    v-model="searchData.prodStatus"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="0" label="待发布"></el-option>
                    <el-option :value="1" label="已启用"></el-option>
                    <el-option :value="2" label="已禁用"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="上架状态">
                  <el-select
                    v-model="searchData.shelfStatus"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="0" label="下架"></el-option>
                    <el-option :value="1" label="上架"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchHandle"
                >搜索</el-button
              >
              <el-button type="text" round @click="resetSearch">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button
            v-if="checkPermission('QueryCategoryList')"
            type="primary"
            plain
            @click="prodCategory"
            >产品分类管理</el-button
          >
          <el-button v-if="checkPermission('AddProduct')" type="primary" plain @click="addProduct"
            >新增</el-button
          >
          <el-button
            v-if="checkPermission('EnableProduct')"
            type="primary"
            plain
            @click="batchOption(1)"
            >启用</el-button
          >
          <el-button
            v-if="checkPermission('DisableProduct')"
            type="primary"
            plain
            @click="batchOption(2)"
            >禁用</el-button
          >
          <el-button
            v-if="checkPermission('ShelfProduct')"
            type="primary"
            plain
            @click="batchOption(3)"
            >上架</el-button
          >
          <el-button
            v-if="checkPermission('OffShelfProduct')"
            type="primary"
            plain
            @click="batchOption(4)"
            >下架</el-button
          >
          <el-button
            v-if="checkPermission('DeleteProduct')"
            type="primary"
            plain
            @click="batchOption(5)"
            >删除</el-button
          >
        </div>

        <div class="hasloading">
          <LoadingArea v-show="this.table.listLoading" />
          <el-table v-if="table.pageData.length" :data="table.pageData" ref="multipleTable" stripe>
            <el-table-column label="产品基础属性" align="center" label-class-name="first-col">
              <el-table-column type="selection" width="55"></el-table-column>
              <el-table-column prop="id" label="产品ID" width="100"></el-table-column>
              <el-table-column prop="prodName" label="产品名称" width="200"></el-table-column>
              <!-- <el-table-column prop="prodCode" label="产品编号" width="200"></el-table-column> -->
              <el-table-column prop="prodType" label="产品属性" width="150">
                <template slot-scope="scope">
                  <p>{{ showEnumData.prodType[scope.row.prodType] }}</p>
                </template>
              </el-table-column>
              <el-table-column prop="prodLabel" label="产品类型" width="150">
                <template slot-scope="scope">
                  <p>{{ showEnumData.prodLabel[scope.row.prodLabel] }}</p>
                </template>
              </el-table-column>
              <el-table-column prop="developerId" label="开发者ID" width="120"></el-table-column>
              <el-table-column prop="developer" label="开发者" width="200">
                <template slot-scope="scope">
                  <p>{{ showEnumData.developType[scope.row.developerId] }}</p>
                </template>
              </el-table-column>
              <el-table-column prop="prodStatus" label="功能状态" width="150">
                <template slot-scope="scope">
                  <p>{{ showEnumData.prodStatus[scope.row.prodStatus] }}</p>
                </template>
              </el-table-column>
              <el-table-column prop="creater" label="创建者" min-width="150"></el-table-column>
              <el-table-column prop="updateTime" label="发布时间" min-width="200"></el-table-column
            ></el-table-column>
            <el-table-column label="产品售卖属性" align="center" label-class-name="second-col">
              <el-table-column prop="categoryId" label="一级分类" width="150">
                <template slot-scope="scope">
                  <p>{{ getCategoryLevel1Name(scope.row.categoryId) }}</p>
                </template>
              </el-table-column>
              <el-table-column prop="categorySecondId" label="二级分类" width="150">
                <template slot-scope="scope">
                  <p>{{ getCategoryLevel2Name(scope.row.categorySecondId) }}</p>
                </template>
              </el-table-column>
              <el-table-column prop="pricingModel" label="定价模式" width="150">
                <template slot-scope="scope">
                  <p>{{ showEnumData.pricingModel[scope.row.pricingModel] }}</p>
                </template>
              </el-table-column>
              <el-table-column prop="ranks" label="权重" width="120"></el-table-column>
              <el-table-column prop="shelfStatus" label="上下架状态" width="120">
                <template slot-scope="scope">
                  <p>{{ showEnumData.shelfStatus[scope.row.shelfStatus] }}</p>
                </template>
              </el-table-column>
            </el-table-column>

            <el-table-column label="其他" fixed="right" width="100" label-class-name="third-col">
              <el-table-column label="操作" width="100">
                <template slot-scope="scope">
                  <el-button
                    v-if="checkPermission('UpdateProduct')"
                    type="text"
                    size="small"
                    @click="editProduct(scope.row)"
                    >编辑</el-button
                  >
                </template>
              </el-table-column>
            </el-table-column>
          </el-table>
        </div>
        <EmptyArea v-show="!this.table.listLoading && !this.table.pageData.length" />

        <div class="mg-pagination-box">
          <Pagination
            v-show="table.total > 0"
            :total="table.total"
            :autoScroll="false"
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
import { getCategoryList } from "@/api/prodcategory";
import { getProductList, updateEnable, updateShelf, deleteProduct } from "@/api/product";
import enumData from "@/utils/enum";
import EmptyArea from "@/components/MP/empty";
import LoadingArea from "@/components/MP/loading";
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
export default {
  name: "productList",
  components: {
    Pagination,
    EmptyArea,
    LoadingArea
  },
  data() {
    return {
      searchData: {
        product: "",
        categorySecondId: null
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 1,
        pageData: [],
        listLoading: false
      },
      categoryList: [],
      categoryList2: [],
      categorySecondList: [],
      showEnumData: ""
    };
  },
  created() {
    this.showEnumData = enumData;
  },
  async mounted() {
    await this.getCategoryList();
    await this.searchHandle();
  },
  methods: {
    async searchHandle() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.table.pageData = [];
      this.getProductList();
    },
    async resetSearch() {
      this.searchData = {};
      this.searchHandle();
      this.getCategoryList();
    },
    async getCategoryList() {
      let submitdata = { type: 1 };
      let res = await getCategoryList({ type: 1 });
      this.categoryList = res.d.data || [];
      var res2 = await getCategoryList({ type: 2 });
      this.categoryList2 = res2.d.data || [];
      this.categorySecondList = res2.d.data || [];
    },
    async getCategorySecondList(parentId) {
      var res2 = await getCategoryList({ type: 2, parentId: parentId });
      this.categorySecondList = res2.d.data || [];
      this.searchData.categorySecondId = null;
    },
    getCategoryLevel2Name(categoryId) {
      var c = this.categoryList2.filter(obj => {
        return obj.id == categoryId;
      });
      return c.length > 0 ? c[0].catName : "";
    },
    getCategoryLevel1Name(categoryId) {
      var c = this.categoryList.filter(obj => {
        return obj.id == categoryId;
      });
      if (c.length > 0) {
        return c[0].catName;
      }
    },
    async getProductList() {
      let submitdata = { ...this.searchData, ...this.table };
      let res = await getProductList(submitdata);
      let { bizCode, data, msg, totalCount } = res.d.data || {};
      this.table.listLoading = false;
      this.table.pageData = data;
      this.table.total = totalCount;
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getProductList();
    },
    //批量操作：启用、禁用；上架、下架；删除
    batchOption(actionType) {
      let selectRows = this.$refs.multipleTable.selection;
      if (selectRows == null || selectRows.length == 0) {
        this.$message.error("请选择要操作的行");
        return false;
      }

      if (actionType == 1) {
        debugger;
        //启用
        let enabledRows = selectRows.filter(function(x) {
          return x.prodStatus == 1;
        });
        if (enabledRows != null && enabledRows.length > 0) {
          this.$message.error("选项中包含已启用的项目，请重新选择");
          return false;
        }
        let disabledIds = selectRows
          .filter(function(x) {
            return x.prodStatus == 2 || x.prodStatus == 0;
          })
          .map(function(x) {
            return x.id;
          });

        this.updateEnable(disabledIds, 1);
      } else if (actionType == 2) {
        //禁用
        let disabledRows = selectRows.filter(function(x) {
          return x.prodStatus == 2 || x.prodStatus == 0;
        });
        if (disabledRows != null && disabledRows.length > 0) {
          this.$message.error("选项中包含已禁用或待发布的项目，请重新选择");
          return false;
        }
        let enabledIds = selectRows
          .filter(function(x) {
            return x.prodStatus == 1;
          })
          .map(function(x) {
            return x.id;
          });

        this.updateEnable(enabledIds, 2);
      } else if (actionType == 3) {
        //上架
        let shelfedRows = selectRows.filter(function(x) {
          return x.shelfStatus == 1;
        });
        if (shelfedRows != null && shelfedRows.length > 0) {
          this.$message.error("选项中包含已上架的项目，请重新选择");
          return false;
        }
        let offShelfedIds = selectRows
          .filter(function(x) {
            return x.shelfStatus == 0;
          })
          .map(function(x) {
            return x.id;
          });

        this.updateShelf(offShelfedIds, 1);
      } else if (actionType == 4) {
        //下架
        let offShelfedRows = selectRows.filter(function(x) {
          return x.shelfStatus == 0;
        });
        if (offShelfedRows != null && offShelfedRows.length > 0) {
          this.$message.error("选项中包含已下架的项目，请重新选择");
          return false;
        }
        let shelfedIds = selectRows
          .filter(function(x) {
            return x.shelfStatus == 1;
          })
          .map(function(x) {
            return x.id;
          });

        this.updateShelf(shelfedIds, 0);
      } else if (actionType == 5) {
        let selectIds = selectRows.map(function(x) {
          return x.id;
        });

        this.deleteConfirm(selectIds);
      }
    },
    resultCallback(res, info) {
      let { bizCode, msg } = res.d || {};
      if (bizCode == 1) {
        this.$message.success(info == null ? "操作成功" : info);
        this.getProductList();
      } else {
        this.$message.error(msg);
      }
    },
    //产品分类管理
    prodCategory() {
      this.$router.push({
        name: "categoryList"
      });
    },
    //创建产品分类
    addProduct() {
      this.$router.push({
        name: "productAdd"
      });
    },
    //编辑产品分类
    editProduct(row) {
      this.$router.push({
        name: "productEdit",
        query: { id: row.id }
      });
    },
    //启用、禁用
    async updateEnable(ids, status) {
      let data = { ids: ids, status: status };
      let res = await updateEnable(data);
      this.resultCallback(res);
    },
    //上架、下架
    async updateShelf(ids, status) {
      let data = { ids: ids, status: status };
      let res = await updateShelf(data);
      this.resultCallback(res);
    },
    deleteConfirm(ids) {
      this.$confirm("确认要删除所选项目?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        this.deleteProduct(ids);
      });
    },
    //删除产品
    async deleteProduct(ids) {
      let data = { ids: ids };
      let res = await deleteProduct(data);
      this.resultCallback(res, "删除成功");
    },
    categorySecondChange(val) {
      this.$set(this.searchData, "categorySecondId", val);
    }
  }
};
</script>
<style lang="scss" scoped>
::v-deep .el-table {
  thead.is-group {
    .first-col {
      background: #8ccdfb;
    }
    .second-col {
      background: #95de64;
    }
    .third-col {
      background: #d7d7d7;
    }
  }
}
</style>
