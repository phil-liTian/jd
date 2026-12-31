<template>
  <div v-if="project">
    <el-select v-model="currentYear" size="large" placeholder="请选择" @change="getFestivals()">
      <el-option v-for="year in yearOptions" :key="year" :label="year + '年'" :value="year" />
    </el-select>
    <div v-for="(festival, index) in festivals" :key="index" class="festival">
      <el-input v-model="festival.name" class="name" size="large" :disabled="!festival.status" />
      <div class="start">
        <div>本年</div>
        <el-select v-model="festival.startMonth" :disabled="!festival.status" size="large" placeholder="请选择">
          <el-option v-for="month in monthOptions" :key="month" :label="month + '月'" :value="month" />
        </el-select>
        <el-select v-model="festival.startDay" :disabled="!festival.status" size="large" placeholder="请选择">
          <el-option v-for="day in dayOptions(festival.startYear, festival.startMonth)" :key="day" :label="day + '日'" :value="day" />
        </el-select>
      </div>
      <span>至</span>
      <div class="end">
        <el-select v-model="festival.endYear" :disabled="!festival.status" size="large" placeholder="请选择">
          <el-option label="本年" :value="currentYear" />
          <el-option label="明年" :value="currentYear + 1" />
        </el-select>
        <el-select v-model="festival.endMonth" :disabled="!festival.status" size="large" placeholder="请选择">
          <el-option v-for="month in monthOptions" :key="month" :label="month + '月'" :value="month" />
        </el-select>
        <el-select v-model="festival.endDay" :disabled="!festival.status" size="large" placeholder="请选择">
          <el-option v-for="day in dayOptions(festival.endYear, festival.endMonth)" :key="day" :label="day + '日'" :value="day" />
        </el-select>
      </div>
      <div v-if="festival.status">
        <el-button type="text" @click="postFestival(festival.id)">保存</el-button>
        <el-button type="text" @click="cancelFestival(festival.id)">取消</el-button>
      </div>
      <div v-else>
        <el-button type="text" @click="editFestival(festival.id)">编辑</el-button>
        <el-button type="text" @click="deleteFestival(festival.id)">删除</el-button>
      </div>
    </div>
    <el-button class="addBtn" type="primary" size="large" :disabled="festivals.some(x => x.status)" @click="addFestival()">+新增</el-button>
  </div>
</template>
<script>
import { addFestival, editFestival, deleteFestival, getFestivals } from '@/api/api'
import moment from 'moment'
export default {
  name: 'Festival',
  props: {
    project: {
      type: Object,
      default: function() {
        return null
      },
    },
  },
  data() {
    return {
      currentYear: moment().year(),
      get yearOptions() {
        var year = moment().year() - 2
        let arr = []
        for (var i = 0; i <= 12; i++) {
          arr.push(year + i)
        }
        return arr
      },
      get monthOptions() {
        let arr = []
        for (var i = 1; i <= 12; i++) {
          arr.push(i)
        }
        return arr
      },
      festivals: [],
    }
  },
  created() {
    this.getFestivals()
  },
  methods: {
    async getFestivals() {
      let self = this
      let res = await getFestivals(self.project.projectID, self.currentYear)
      res.data.forEach(x => {
        var startDate = moment(x.startDate)
        x.startYear = startDate.year()
        x.startMonth = startDate.month() + 1
        x.startDay = startDate.date()
        var endDate = moment(x.endDate)
        x.endYear = endDate.year()
        x.endMonth = endDate.month() + 1
        x.endDay = endDate.date()
      })
      self.festivals = res.data
    },

    async deleteFestival(id) {
      let self = this
      self
        .$confirm('确定要删除此节假日吗?', '确认', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning',
        })
        .then(async () => {
          await deleteFestival(id)
          await this.getFestivals()
          self.$message({
            type: 'success',
            message: '删除成功!',
          })
        })
        .catch(() => {})
    },

    editFestival(id) {
      var festivals = JSON.parse(JSON.stringify(this.festivals))
      var festival = festivals.find(x => x.id == id)
      festival.status = 'edit'
      this.festivals = festivals
    },

    cancelFestival(id) {
      if (id) {
        var festivals = JSON.parse(JSON.stringify(this.festivals))
        var festival = festivals.find(x => x.id == id)
        festival.status = ''
        this.festivals = festivals
      } else {
        this.festivals.pop()
      }
    },

    addFestival() {
      this.festivals.push({
        name: '',
        projectID: this.project.projectID,
        startDate: '',
        endDate: '',
        totalDay: 0,
        startYear: this.currentYear,
        startMonth: 1,
        startDay: 1,
        endYear: this.currentYear,
        endMonth: 1,
        endDay: 1,
        status: 'add',
      })
    },

    async postFestival(id) {
      let festival
      if (id) {
        festival = this.festivals.find(x => x.id == id)
      } else {
        let len = this.festivals.length
        festival = this.festivals[len - 1]
      }
      if (!festival.name) {
        this.$message.error('请输入节假日名称')
        return
      }
      festival.startDate = moment().set({ year: festival.startYear, month: festival.startMonth - 1, date: festival.startDay })
      festival.endDate = moment().set({ year: festival.endYear, month: festival.endMonth - 1, date: festival.endDay })
      if (festival.endDate < festival.startDate) {
        this.$message.error('节假日开始结束日期设置无效')
        return
      }
      if (id) {
        await editFestival(festival)
      } else {
        await addFestival(festival)
      }
      this.$message.success('保存成功')
      await this.getFestivals()
    },

    dayOptions(year, month) {
      var maxDay = moment()
        .year(year)
        .month(month)
        .date(1)
        .add(-1, 'd')
        .date()
      let arr = []
      for (var i = 1; i <= maxDay; i++) {
        arr.push(i)
      }
      return arr
    },
  },
}
</script>
<style lang="scss">
.festival {
  display: flex;
  margin: 10px 0;
  align-items: center;
  .name {
    width: 180px;
  }
  .start,
  .end {
    margin: 0 16px;
    display: flex;
    align-items: center;
    .el-select {
      margin-right: 5px;
      width: 100px;
    }
  }
  .start > div {
    &:nth-child(1) {
      line-height: 26px;
      margin-right: 7px;
      width: 100px;
      text-align: center;
      border: 1px solid #ddd;
      border-radius: 3px;
    }
  }
}
.addBtn {
  display: block;
  margin-top: 20px;
}
</style>
