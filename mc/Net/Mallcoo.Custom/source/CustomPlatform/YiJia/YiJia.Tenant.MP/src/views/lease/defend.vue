<template>
  <div>
    <div v-if="permissions.IngkaCentresTenant" class="app-container">
      <el-form class="filter-form" label-width="110px">
        <el-row :gutter="24">
          <el-col :span="6">
            <el-form-item label="购物中心">
              <SelectMall v-model="mallFilters" @change="changeMall"></SelectMall>
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="选择楼层">
              <SelectFloor v-model="FloorFilters"></SelectFloor>
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="到期时间">
              <el-date-picker
                v-model="exFilters.SelectTime"
                type="daterange"
                start-placeholder="开始日期"
                value-format="yyyy-MM-dd"
                end-placeholder="结束日期"
                :default-time="['00:00:00', '23:59:59']"
              ></el-date-picker>
            </el-form-item>
          </el-col>
          <el-col :span="4">
            <el-form-item label="店铺名称">
              <el-input v-model="exFilters.ShopName" placeholder="店铺名称"></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="12">
            <el-form-item label="店铺业态">
              <SelectCategory v-model="commFilters"></SelectCategory>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="12">
            <el-form-item label>
              <el-button
                icon="el-icon-search"
                type="primary"
                style="margin-left: 0px;"
                @click="submitFilter()"
              >查询</el-button>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
    </div>
    <br />

    <div class="app-container">
      <div class="table-title">
        <el-row :gutter="24">
          <el-col :span="2">
            <span style="line-height: 2;">租约店铺列表</span>
          </el-col>
          <el-col :span="2" style="padding-right: 0px;padding-left: 0px;">
            <el-button type="primary" plain icon="el-icon-refresh" @click="SyncShop">同步BI店铺</el-button>
          </el-col>
          <el-col :span="2"  style="padding-right: 0px;padding-left: 0px;">
            <el-button type="primary" plain icon="el-icon-download" @click="download">Excel导出店铺</el-button>
          </el-col>
          <el-col :span="5" style="padding-left: 18px;">
            <el-upload class="uploadFile" 
            :headers="uploadHeaders"
            :on-success="uploadSuccess"
            accept="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet,application/vnd.ms-excel"
            :action="uploadShopUrl">
              <el-button size="small" plain icon="el-icon-upload2" type="primary">Excel导入店铺</el-button>
            </el-upload>
          </el-col>
        </el-row>
      </div>
      <el-table border :data="pagedatas">
        <el-table-column sortable prop="MallName" label="购物中心"></el-table-column>
        <el-table-column sortable prop="FloorName" label="楼层"></el-table-column>
        <el-table-column sortable prop="DoorNo" label="铺位号"></el-table-column>
        <el-table-column sortable prop="ShopName" label="店铺名称"></el-table-column>
        <el-table-column sortable prop="HouseNo" label="单元号"></el-table-column>
        <el-table-column sortable prop="FirstCategory" label="一级业态"></el-table-column>
        <el-table-column sortable prop="SecondCategory" label="二级业态"></el-table-column>
        <el-table-column sortable prop="ThirdCategory" label="三级业态"></el-table-column>

        <el-table-column sortable label="起租日">
          <template slot-scope="scope">
            <span v-if="scope.row.isEdit">
              <el-date-picker
                v-model="scope.row.EfftiveDate"
                style="width:130px;"
                value-format="yyyy-MM-dd"
                type="date"
                placeholder="起租日"
              ></el-date-picker>
            </span>
            <span v-else>{{scope.row.EfftiveDate==''?'未知':scope.row.EfftiveDate}}</span>
          </template>
        </el-table-column>
        <el-table-column sortable label="到期日">
          <template slot-scope="scope">
            <span v-if="scope.row.isEdit">
              <el-date-picker
                v-model="scope.row.ExpiredDate"
                style="width:130px;"
                value-format="yyyy-MM-dd"
                type="date"
                placeholder="到期日"
              ></el-date-picker>
            </span>
            <span v-else>{{scope.row.ExpiredDate==''?'未知':scope.row.ExpiredDate}}</span>
          </template>
        </el-table-column>
        <el-table-column fixed="right" label="操作" width="120">
          <template slot-scope="scope">
            <el-button
              v-if="scope.row.isEdit"
              @click="saveClick(scope.row,scope.$index)"
              icon="el-icon-edit"
              type="text"
              size="small"
            >保存</el-button>
            <el-button
              v-else
              @click="editClick(scope.row,scope.$index)"
              icon="el-icon-edit"
              type="text"
              size="small"
            >编辑</el-button>

            <el-button
              type="text"
              size="small"
              icon="el-icon-delete"
              @click="deleteClick(scope.row)"
            >删除</el-button>
          </template>
        </el-table-column>
      </el-table>
      <el-pagination
        layout="total, sizes, prev, pager, next, jumper"
        :total="total"
        :page-sizes="[5, 10, 15, 20]"
        :page-size="pageSize"
        :current-page="pageIndex"
        @current-change="changePage($event)"
        @size-change="changePageSize($event)"
      ></el-pagination>
    </div>
  </div>
</template>


<script>
import SelectMall from '@/components/controls/SelectMall'
import SelectFloor from '@/components/controls/SelectFloor'
import SelectCategory from '@/components/controls/SelectCategory'

import { mallshoplist, defendList, syncBIShop, updateshop, deleteshop, shopdownload } from '@/api/bi'
import { formatMoney } from '@/utils/index'
import { checkpermissions } from '@/api/permission'
import { getToken } from '@/utils/auth'
export default {
  components: { SelectMall, SelectFloor, SelectCategory },
  data() {
    return {
      permissions: {},
      mallFilters: {
        MallID: null,
      },
      FloorFilters: {
        FloorName: null,
        Floors: [],
      },
      exFilters: {
        SelectTime: null,
        ShopName: '',
      },
      commFilters: {
        FirstCommercial: '',
        SecondCommercial: '',
        ThirdCommercial: null,
      },
      datas: [],
      pagedatas: [],
      total: 0,
      pageIndex: 1,
      pageSize: 10,
      uploadShopUrl:'',
      uploadHeaders:{'mp-session':getToken()}
    }
  },
  mounted() {
    this.checkPermissions(this.load)
    console.log('mounted')
    this.uploadShopUrl= process.env.VUE_APP_BASE_API+"ShopLeaseAnalysis/ImportShops"
  },
  watch: {},
  methods: {
    async uploadSuccess(e){
      console.log('upload',e)
      if(e.m==0)
        this.$message({ message: e.e, type: 'error' })
      else
         this.$message({ message: '导入成功', type: 'success' })
    },
    editClick(row, ri) {
      this.pagedatas[ri].isEdit = true
      this.$set(this.pagedatas, ri, this.pagedatas[ri])
      console.log(this.pagedatas)
    },
    async saveClick(row, ri) {
      await updateshop({ ID: row.ID, EfftiveDate: row.EfftiveDate, ExpiredDate: row.ExpiredDate })
      this.$message({ message: '保存成功', type: 'success' })
      this.pagedatas[ri].isEdit = false
      this.$set(this.pagedatas, ri, this.pagedatas[ri])
    },
    async deleteClick(row) {
      await deleteshop({ ID: row.ID })
      this.$message({ message: '删除成功', type: 'success' })
      this.submitFilter()
    },
    async changeMall(e) {
      // 商户切换查询对应的商户信息(从BI读取)
      console.log(e.MallID)
      let res = await mallshoplist({ MallID: e.MallID, Loading: false })
      // 楼层
      this.FloorFilters = { MallID: e.MallID, FloorName: null, Floors: res.d.Floors }
      // 业态
      this.commFilters = { MallID: e.MallID, Commercials: res.d.Commercials, FirstCommercial: '', SecondCommercial: '', ThirdCommercial: null }
    },
    async SyncShop() {
      var param = this.createParam()
      await syncBIShop(param)
      this.$message({ message: '店铺同步中,请稍后刷新', type: 'success' })
    },
    async load() {
      var param = this.createParam()
      param.pageIndex = this.pageIndex
      param.pageSize = this.pageSize
      console.log('param', param)
      let res = await defendList(param)
      this.pagedatas = res.d.Items
      this.total = res.d.Count
    },
    formatCompare(row, column) {
      return formatMoney(row.FiscalEfficiency, 2) + '/' + formatMoney(row.ThirdFiscalEfficiency, 2)
    },
    formateNum(row, column, cellValue, index) {
      return formatMoney(cellValue, 2)
    },
    createParam() {
      var param = {
        MallID: this.mallFilters.MallID,
        FloorName: this.FloorFilters.FloorName,
        FirstCategory: this.commFilters.FirstCommercial,
        SecondCategory: this.commFilters.SecondCommercial,
        ThirdCategorys: this.commFilters.ThirdCommercial,
        ShopName: this.exFilters.ShopName,
      }
      if (this.exFilters.SelectTime) {
        param.ExpireStartTime = this.exFilters.SelectTime[0] + ' 00:00:00'
        param.ExpireEndTime = this.exFilters.SelectTime[1] + ' 23:59:59'
      }

      return param
    },
    submitFilter() {
      this.pageIndex = 1
      this.load()
    },
    changePage(page) {
      this.pageIndex = page
      this.load()
    },
    changePageSize(pageSize) {
      this.pageSize = pageSize
      this.changePage(1)
    },
    async download() {
      var param = this.createParam()
      let res = await shopdownload(param)
      switch (res.m) {
        case 1:
          this.$alert('下载任务创建成功，稍后请在下载中心查看', '提示', {
            confirmButtonText: '下载中心',
            callback: action => {
              if (action == 'confirm') {
                this.$router.push('/baseset/downloadcenter/')
              }
            },
          })
          break
        case 2:
          this.$alert('30分钟内已导出过，请在下载中心查看', '提示', {
            confirmButtonText: '下载中心',
            callback: action => {
              if (action == 'confirm') {
                this.$router.push('/baseset/downloadcenter/')
              }
            },
          })
          break
        default:
          this.$message({ message: '导出失败', type: 'error' })
          break
      }
    },
    async checkPermissions(callback) {
      let res = await checkpermissions({
        Permissions: ['IngkaCentresTenant'],
      })
      this.permissions = res.d
      var ispass = false
      Object.keys(this.permissions).forEach(element => {
        if (this.permissions[element] === true) {
          callback()
          ispass = true
          return
        }
      })
      if (ispass === false) {
        this.$message({ message: '没有权限', type: 'error' })
      }
    },
  },
}
</script>

<style lang="scss" scoped>
  .el-upload-list{
    display: none !important;
  }
</style>