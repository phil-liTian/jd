<template>
  <div class="grid-head clearfix">
    <extDatetime class="alltime" :proptimeidx="-1" @timechange="getAlltime" />
    <el-select class="allslot themeSelect " popper-class="thmemBottomMenu" v-model="allslot" @change="allslotsearch">
      <el-option v-for="item in slotoptions" :key="item.value" :label="item.label" :value="item.value"> </el-option>
    </el-select>
    <!-- <el-button v-if="$commonJs._point('BI报表_仪盘表_批量修改时间') && !ismp" class="batchtime" plain @click="batchChange">批量修改时间</el-button>
    <div class="sences">
      <el-popover v-if="allMalls.legth > 1" popper-class="sences-popover thmemBottomMenu" placement="bottom" trigger="click" v-model="popperVisible">
        <el-input class="mallFilter" v-model="mallFilter" placeholder="搜索" size="mini"></el-input>
        <ul>
          <li v-for="item in allMalls" :key="item.value">
            <el-checkbox v-model="item.checked">{{ item.label }}</el-checkbox>
          </li>
        </ul>
        <div class="foot-btns">
          <el-button class="" @click="mallChange" type="primary" size="mini">确定</el-button>
        </div>
        <el-button slot="reference">全部商场</el-button>
      </el-popover>

      <el-select
        class="sences-cards "
        popper-class="thmemBottomMenu"
        v-model="selectedCard"
        v-if="dashboardDetail.sence != null && scenesCode != null"
        filterable
        placeholder="请选择"
        @change="allCardChange"
        :filter-method="filtermethod"
        :key="allCardkey"
      >
        <el-option v-for="item in allCards" :key="item.code" :label="item.text" :value="item.code"> </el-option>
      </el-select>
    </div> -->
  </div>
</template>

<script>
import { mapState } from 'vuex'
// import { loadEntites, getOptions, updataDashboardSetting } from '@/api/apiV1'
// import { getFilterOption } from '@/api/apiV2_dashboard'

// import { scenesData } from '@/datajs/static.js'

export default {
  props: ['ismp'],
  data() {
    return {
      alltime: '',
      allslot: 'day',
      slotoptions: [
        { value: 'hour', label: '按小时' },
        { value: 'day', label: '按天' },
        { value: 'week', label: '按周' },
        { value: 'month', label: '按月' },
        { value: 'quarter', label: '按季度' },
      ],

      allMalls: [],
      copyallMalls: [],
      mallFilter: '',
      popperVisible: false,

      curScene: null,
      allCards: [],
      copyallCards: [],
      allCardkey: 0,
      selectedCard: '',

      timer: 0,
    }
  },
  computed: {
    ...mapState({
      scenesCode: state => state.scenesCode,
      dashboardDetail: state => state.dashboardDetail,
    }),
  },
  watch: {
    scenesCode: function() {
      this.getOptionItem(this.scenesCode)
    },
    'dashboardDetail.sence': function() {
      this.selectedCard = this.dashboardDetail.selectedValue
      this.getOptionItem(this.dashboardDetail.sence)
    },
  },
  methods: {
    // 批量查询 点击修改时 先循环一下书签 确定是否满足条件 然后修改查询条件 清空当前数据 请求接口赋值数据
    getAlltime(item) {
      this.$emit('changealltime', item)
    },
    allslotsearch(item) {
      this.$parent.allslotSearch(item)
    },
    batchChange() {
      this.$parent.batchChange()
    },
    getMalls() {
      let param = {
        projectID: this.$route.params.projectID,
      }
      loadEntites(param, {}).then(v => {
        this.allMalls = v.entites.map(x => {
          return {
            value: x.entityID,
            label: x.name,
            checked: true,
          }
        })
      })
    },
    filtermethod(item) {
      const _this = this
      if (item) {
        let param = {
          DataType: 'String',
          Code: this.curScene.value,
          Fuzzy: item,
          Category: this.curScene.defines[0].target,
        }

        clearTimeout(_this.timer)
        _this.timer = setTimeout(async () => {
          let filterOption = await getFilterOption(param)
          this.allCards = filterOption.data
          this.allCards.splice(0, 0, this.getdefaultCondition())
        }, 1000)
      }
    },
    allCardChange(item) {
      let param = {
        projectID: this.$route.params.projectID,
        dashboardID: this.dashboardDetail.id,
        Name: this.dashboardDetail.name,
        nameEN: this.dashboardDetail.nameEN,
        pageHref: this.dashboardDetail.pageHref,
        pageType: this.dashboardDetail.pageType,
        Sence: this.dashboardDetail.sence,
        selectedValue: this.selectedCard,
      }
      updataDashboardSetting(param, name).then(v => {})

      // let curScene = scenesData.filter(x => {
      //   return x.value === this.dashboardDetail.sence
      // })[0]
      let itemList = {
        code: this.curScene.defines[0].code,
        operator: 'equals',
        values: [this.selectedCard],
      }

      this.$emit('mallchange', itemList)
    },
    //获取场景内容
    getOptionItem(sence) {
      this.curScene = scenesData.filter(x => {
        return x.value === sence
      })[0]

      let option_param = {
        projectID: this.$route.params.projectID,
      }
      if (sence) {
        let p = {
          keyword: null,
          defines: this.curScene.defines,
          disableLoading: true,
        }
        getOptions(option_param, p).then(v => {
          this.allCards = v
          this.allCards.splice(0, 0, this.getdefaultCondition())
          this.copyallCards = JSON.parse(JSON.stringify(this.allCards))
        })
      }
    },
    getdefaultCondition() {
      return { code: 'all', text: '全部' + this.curScene.name }
    },
    mallChange() {
      this.popperVisible = false
      let idValues = []
      this.allMalls.forEach(x => {
        if (x.checked) {
          idValues.push(x.value)
        }
      })

      let mallList = {
        code: 'mallid',
        operator: 'in',
        values: idValues,
      }

      this.$emit('mallchange', mallList)
    },
  },
  created() {
    if (!this.ismp) {
      // this.getMalls()
    }
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.grid-head {
  text-align: left;
  margin: 0 15px;
  border-radius: 6px;
  padding: 10px 15px;
  background: #fff;
  .alltime {
    float: left;
    min-width: 250px;
    margin-right: 10px;
    .all-time-btn {
    }
  }
  .allslot {
    float: left;
    width: 100px;
    margin-right: 10px;
  }
  .batchtime {
    float: left;
    width: 124px;
  }
  .sences {
    float: right;
    .sences-cards {
      width: 200px;
      margin-left: 10px;
    }
  }
}
</style>

<style lang="scss">
.sences {
  .sences-cards {
    .el-input {
      input {
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
        padding-right: 25px;
      }
      .el-input__suffix {
        right: 0;
      }
    }
  }
}
.el-popover.sences-popover {
  .mallFilter {
    width: 100%;
    margin-bottom: 10px;
  }
  ul {
    li {
    }
  }
  .foot-btns {
    margin-top: 10px;
    text-align: right;
    .el-button {
    }
  }
}
</style>
