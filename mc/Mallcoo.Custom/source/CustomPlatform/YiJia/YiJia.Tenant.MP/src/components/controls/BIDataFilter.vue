<template>
  <el-form class="bifilter-form">
    <el-form-item>
      <el-date-picker
        v-model="filterData.Date"
        :type="datePicker"
        value-format="yyyy-MM-dd"
        start-placeholder="开始日期"
        end-placeholder="结束日期"
        :editable="editable"
        :clearable="clearable"
      ></el-date-picker>
    </el-form-item>
    <el-form-item v-show="!hideDateType">
      <el-select v-model="filterData.DateType" style="width:80px;">
        <el-option label="天" value="day"></el-option>
        <el-option label="周" value="week"></el-option>
        <el-option label="月" value="month"></el-option>
      </el-select>
    </el-form-item>
    <el-form-item>
      <el-button :type="allMallButton" @click="clearMalls">所有商场</el-button>
      <el-button :type="filterMallButton" @click="showAddMalls">筛选商场</el-button>
    </el-form-item>
    <AddMall
      v-show="isShowAddMalls"
      :all-malls="this.allMalls"
      :selected-malls="this.selectedMalls"
      @exportmall="exportdata"
    ></AddMall>
  </el-form>
</template>

<script>
import AddMall from '@/components/controls/AddMall'
import { wymalllist } from '@/api/park'
export default {
  name: "BIDataFilter",
  components: { AddMall },
  data() {
    return {
      allMallButton: "primary",
      filterMallButton: "",
      isShowAddMalls: false,
      allMalls: [],
      selectedMalls: [],
      isFirstLoad: true,
      editable: false,
      clearable: false,
      //绑定的对象
      filterData: {
        MallIDs: [],
        Date: [],
        DateType: "day",
      },
      datePicker: "",
      dateRange: [],
      dateType: "",
      hideDateType: false,
      dateRange: true,
    }
  },
  props: {
    invalue: Object, //接收的对象
    hidedatetype: Boolean,
    daterange: Boolean,
  },
  computed: {},
  model: {
    prop: "invalue", //接收的对象
    event: "input", //返回的方法
  },
  watch: {
    filterData: {
      handler(newValue, oldValue) {
        //处理选项
        switch (newValue.DateType) {
          case "day":
            this.datePicker = "date";
            break;
          case "week":
            //无周区间选择
            this.datePicker = "week";
            break;
          case "month":
            this.datePicker = "month";
            break;
        }
        if (this.dateRange === true) {
          if (newValue.DateType === "week") {
            this.datePicker = "date";
          }
          this.datePicker += "range";
        }
        // switch (newValue.DateType) {
        //   case "day":
        //     this.datePicker = "daterange";
        //     break;
        //   case "week":
        //     //无周区间选择
        //     this.datePicker = "daterange";
        //     break;
        //   case "month":
        //     this.datePicker = "monthrange";
        //     break;
        // }

        //获取父组件传入值时不触发返回更新
        if (!this.isFirstLoad) {

          //返回一个新的对象，触发父组件的watch，即可不使用深度watch
          var outValue = {};
          outValue.MallIDs = newValue.MallIDs;
          if (this.dateRange === true) {
            outValue.StartDate = this.$moment(newValue.Date[0]).format("YYYY-MM-DD");
            outValue.EndDate = this.$moment(newValue.Date[1]).format("YYYY-MM-DD");
          } else {
            outValue.StartDate = this.$moment(newValue.Date).format("YYYY-MM-DD");
            outValue.EndDate =this.$moment(newValue.Date).format("YYYY-MM-DD");
          }
          if (newValue.DateType === "month") {
            outValue.EndDate = this.$moment(this.$moment(outValue.EndDate).add(1, "month").format("YYYY-MM")+"-1").add(-1, "day").format("YYYY-MM-DD");
          }
          outValue.DateType = newValue.DateType;


          //告知父组件更新绑定值
          this.$emit('input', outValue);
        } else {
          this.isFirstLoad = false;
        }
      },
      //深度监测
      deep: true,
    },
    selectedMalls() {
      var _ids = [];
      this.selectedMalls.forEach(o => {
        _ids.push(o.id);
      });
      if (_ids.length > 0) {
        this.filterMallButton = "primary";
        this.allMallButton = "";
      } else {
        this.filterMallButton = "";
        this.allMallButton = "primary";
      }
      this.filterData.MallIDs = _ids;
    },
    // filter(val) {
    // }
  },
  methods: {
    async load() {
      let res = await wymalllist({})
      res.d.forEach(element => {
        this.allMalls.push({ id: element.MallID, name: element.MallName });
      });
    },
    showAddMalls() {
      this.isShowAddMalls = true;
    },
    clearMalls() {
      if (this.selectedMalls.length > 0) {
        this.selectedMalls = [];
      }
    },
    exportdata(selectedmalls) {
      if (selectedmalls) {
        this.selectedMalls = selectedmalls
      }
      this.isShowAddMalls = false;
    },
  },
  mounted() {
    var _invalue = this.invalue;
    this.filterData.MallIDs = _invalue.MallIDs;
    this.filterData.DateType = _invalue.DateType;
    if (this.hidedatetype === undefined) {
      this.hideDateType = false;
    } else {
      this.hideDateType = this.hidedatetype;
    }
    if (this.daterange === undefined) {
      this.dateRange = true;
    } else {
      this.dateRange = this.daterange;
    }
    if (this.dateRange === true) {
      this.filterData.Date = [_invalue.StartDate, _invalue.EndDate];
    } else {
      this.filterData.Date = new Date(_invalue.StartDate);
    }
    // if (_invalue.DateType === "month") {
    //   this.filterData.EndDate = this.$moment(new Date(this.$moment(this.filterData.StartDate).add(1, "month").format("YYYY-MM") + "-01")).add(-1,'day').format('YYYY-MM-DD')
      
    //   //this.filterData.EndDate = this.$moment(this.filterData.StartDate).add(1, "month").add(-1, "day").format("YYYY-MM-DD");
    // }
    this.load();
    //this.filterData.DatePicker = _invalue.DatePicker;
  }
}
</script>

