
import { getMemberCardLevel, getLevelLimitList, getLevelTimeList } from "@/api/memberpool";

export default {
  data() {
    return {
      optionsValue: {
        level: {},
        upTime: {},
        downTime: {},
        upLimit: {},
        downLimit: {},
        activeLevel: {},
        conditionType: { 1: "或", 2: "且" }
      },
      options: {
        level: [],
        upTime: [],
        downTime: [],
        upLimit: [],
        downLimit: [],
        activeLevel: [],
        conditionType: [{ label: "或", value: 1 }, { label: "且", value: 2 }]
      },
    };
  },
  created() {
    this.getOptions();
  },
  methods: {
    getOptions() {
      getMemberCardLevel({ businessPoolId: this.id }).then(res => {
        if (res && res.bizCode == 1 && res.data && res.data.length) {
          const obj = {};
          this.options.level = res.data.map(m => {
            obj[m.id] = m.title;
            return {
              label: m.title,
              value: m.id
            };
          });
          obj[-1] = "不限";
          this.optionsValue.level = obj;
        }
      }).catch(err => { });
      getMemberCardLevel({ businessPoolId: this.id, bizStatus: 1 }).then(res => {
        if (res && res.bizCode == 1 && res.data && res.data.length) {
          const obj = {};
          this.options.activeLevel = res.data.map(m => {
            obj[m.id] = m.title;
            return {
              label: m.title,
              value: m.id
            };
          });
          obj[-1] = "不限";
          this.optionsValue.activeLevel = obj;
        }
      }).catch(err => { });
      getLevelTimeList({ gradeChangeType: 1 }).then(res => {
        if (res && res.bizCode == 1 && res.data && res.data.length) {
          const obj = {};
          this.options.upTime = res.data.map(m => {
            obj[m.value] = m.name;
            return {
              label: m.name,
              value: m.value,
              children: m.children || []
            };
          });
          this.optionsValue.upTime = obj;
        }
      }).catch(err => { });
      getLevelTimeList({ gradeChangeType: 2 }).then(res => {
        if (res && res.bizCode == 1 && res.data && res.data.length) {
          const obj = {};
          this.options.downTime = res.data.map(m => {
            obj[m.value] = m.name;
            return {
              label: m.name,
              value: m.value,
              children: m.children || []
            };
          });
          this.optionsValue.downTime = obj;
        }
      }).catch(err => { });
      getLevelLimitList({ gradeChangeType: 1 }).then(res => {
        if (res && res.bizCode == 1 && res.data && res.data.length) {
          const obj = {};
          this.options.upLimit = res.data.map(m => {
            obj[m.value] = m.name;
            return {
              label: m.name,
              value: m.value
            };
          });
          this.optionsValue.upLimit = obj;
        }
      }).catch(err => { });
      getLevelLimitList({ gradeChangeType: 2 }).then(res => {
        if (res && res.bizCode == 1 && res.data && res.data.length) {
          const obj = {};
          this.options.downLimit = res.data.map(m => {
            obj[m.value] = m.name;
            return {
              label: m.name,
              value: m.value
            };
          });
          this.optionsValue.downLimit = obj;
        }
      }).catch(err => { });
    },
  },
};
