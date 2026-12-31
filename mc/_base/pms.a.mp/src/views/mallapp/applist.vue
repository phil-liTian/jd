<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
        <el-button
          type="primary"
          round
          class="app-btn mg-t-10 mg-b-10 mg-r-50"
          @click="gotoMallApp()"
          >应用市场
        </el-button>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="应用名称 " prop="prodName">
                  <el-input
                    v-model="searchData.prodName"
                    placeholder="请输入应用名称"
                    clearable
                    autocomplete="off"
                    style="width: 100%"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="应用状态 ">
                  <el-select
                    v-model="searchData.prodStatus"
                    style="width: 100%"
                    clearable
                    placeholder="请选择应用状态"
                    filterable
                  >
                    <el-option label="全部" value="" />
                    <el-option label="未开始" :value="0" />
                    <el-option label="已启用" :value="1" />
                    <el-option label="已过期" :value="2" />
                    <el-option label="已停用" :value="3" />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchHandle">
                查询
              </el-button>
              <el-button size="small" icon="el-icon-refresh-left" round @click="reset">
                重置
              </el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box"></div>
        <div class="mg-result-box mp-newapplist">
          <div v-for="(item, index) in this.table.pageData" :key="index" class="appline-item">
            <div class="appline-title mg-b-20">
              <span class="line-title">{{ item.categoryName }}</span
              ><span class="line-tip mg-l-5">{{ item.description }}</span>
            </div>
            <div class="appline-con">
              <div
                class="app-item mg-b-30"
                v-for="(childItem, childIndex) in item.appList"
                :key="childIndex"
              >
                <el-row>
                  <el-col :span="4">
                    <img
                      v-if="childItem.photoUrl"
                      class="app-img"
                      :src="loadPhoto(childItem.photoUrl)"
                    />
                    <img v-else class="app-img" :src="imgsrc" />
                  </el-col>
                  <el-col :span="20">
                    <div class="app-con pd-l-10">
                      <h3 :title="childItem.prodName" class="app-title mg-b-10">
                        {{ childItem.prodName }}
                        <el-link
                          type="primary"
                          @click="goto(childItem.docUrl)"
                          v-if="childItem.docUrl"
                          ><i class="el-icon-notebook-2"></i>查看操作手册</el-link
                        >
                      </h3>
                      <div class="app-middle mg-b-15">
                        <span class="app-time"
                          >{{ childItem.startTime }} 至 {{ childItem.endTime }}</span
                        >
                        <el-link
                          type="primary"
                          @click="goto(childItem.backUrl)"
                          v-if="childItem.backUrl && childItem.prodStatus == 1"
                          >去使用<i class="el-icon-arrow-right"></i
                        ></el-link>
                      </div>

                      <p class="mg-t-10">
                        <span v-if="childItem.prodStatus != 2" class="status-green status-text">
                          {{ prodStatusEnum[childItem.prodStatus] }}
                        </span>
                        <span v-else class="status-red status-text">
                          {{ prodStatusEnum[childItem.prodStatus] }}
                        </span>
                      </p>
                    </div>
                  </el-col>
                </el-row>
              </div>
            </div>
          </div>
        </div>
        <EmptyArea v-show="!this.table.listLoading && !this.table.pageData.length" />
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import EmptyArea from "@/components/MP/empty";
import { getMallAppList } from "@/api/mallapp";
import { parseFilePath } from "@/utils/img";
import imgsrc from "@/assets/images/app.png";
import config from "@/utils/config";
export default {
  components: { Pagination, EmptyArea },
  data() {
    return {
      imgsrc,
      prodStatusEnum: {
        0: "未开始",
        1: "已启用",
        2: "已过期",
        3: "已停用"
      },
      searchData: {},
      table: {
        pageData: [],
        listLoading: false
      }
    };
  },
  mounted() {
    this.searchHandle();
  },
  methods: {
    reset() {
      this.searchData = {};
      this.searchHandle();
    },
    searchHandle() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.table.pageData = [];
      this.getList();
    },
    // 调用后台列表查询接口
    async getList() {
      let submitdata = { ...this.searchData, ...this.table };
      let res = await getMallAppList(submitdata);
      let result = res.d || {};
      let data = result.data || {};
      this.table.listLoading = false;
      this.table.pageData = data;
    },
    // 跳转页面
    goto(url) {
      window.open(url, "_blank");
    },
    // 还原图片路径
    loadPhoto(photoUrl) {
      if (photoUrl) {
        let file = parseFilePath(photoUrl);
        photoUrl = `${file.prev}`;
        return photoUrl;
      }
      return;
    },
    // 跳转应用市场
    gotoMallApp() {
      window.open(`${config.pluginUrl}`, "_blank");
    }
  }
};
</script>
<style lang="scss" scoped>
@import "../../styles/applist.scss";
</style>