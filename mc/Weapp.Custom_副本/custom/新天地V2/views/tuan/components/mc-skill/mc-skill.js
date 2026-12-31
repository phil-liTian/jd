
let killinterval = 1000;
Component({
  options: {
    addGlobalClass: true,
  },
  properties: {
    btnclass: {
      type: String,
      value: ''
    },
    btntext: {
      type: String,
      value: '立即秒杀'
    },
    isshowbtn: {
      type: Boolean,
      value: true
    },
    finishedclass: {
      type: String,
      value: ''
    },
    //自定义标签，会根据倒计时间决定是否显示
    labeltxt: {
      type: String,
      value: '抢购中'
    },
    labelclass: {
      type: String,
      value: ''
    },
    //是否存在自定义标签
    isshowlabel: {
      type: Boolean,
      value: false
    },
    //是否显示倒计时
    isshowresult: {
      type: Boolean,
      value: false
    },
    //是否显示'据开始，据结束'
    isshowtitle: {
      type: Boolean,
      value: false
    },
    fromtitleclass: {
      type: String,
      value: ''
    },
    fromstarttitle: {
      type: String,
      value: '距开始'
    },
    fromendtitle: {
      type: String,
      value: '距结束'
    },
    //开始时间毫秒
    starttime: {
      type: Number,
      value: 0,
      observer: function (newVal, oldVal) {
        this.setData({
          starttime: newVal
        });
      }
    },
    //结束时间毫秒
    endtime: {
      type: Number,
      value: 0,
      observer: function (newVal, oldVal) {
        this.setData({
          endtime: newVal
        });
      }
    },
    //服务器返回现在的时间毫秒
    servertime: {
      type: Number,
      value: 0
    },
    resultclass: {
      type: String,
      value: ''
    },
    name: {
      type: String,
      value: ''
    }
  },
  data: function () {
    return {
      remaintime: 0,
      fromtitle: ''
    }
  },
  lifetimes: {
    attached: function () {

    },
    ready: function () {
      this.getTime();
    },
    detached: function () {
      clearTimeout(this.killtimer);
    }
  },
  methods: {
    getTime: function () {
      let { starttime, endtime, servertime, remaintime, fromstart, fromtitle, fromstarttitle, fromendtitle } = this.data;
      if (!endtime) {
        return;
      }
      let clienttime = new Date().getTime(),
        difftime = servertime - clienttime,
        nowtime = clienttime + difftime;

      if (starttime && nowtime < starttime) {
        remaintime = starttime - nowtime;
        fromtitle = fromstarttitle;

      } else if (endtime && nowtime < endtime) {
        remaintime = endtime - nowtime;
        fromtitle = fromendtitle;
      } else {
        remaintime = 0;
        fromtitle = "";
      }
      servertime += 1000;

      this.setData({
        servertime,
        remaintime,
        fromtitle,
        result: remaintime ? this.formatTime(remaintime) : ''
      }, () => {
        let { remaintime } = this.data;
        if (remaintime == 0) {
          clearTimeout(this.killtimer)
        }
        this.killtimer = setTimeout(() => {
          this.getTime();
        }, 1000)
      })

    },
    formatTime: function (ms) {
      let days = parseInt(ms / (1000 * 60 * 60 * 24)),
        hours = parseInt((ms % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60)),
        minutes = parseInt((ms % (1000 * 60 * 60)) / (1000 * 60)),
        seconds = parseInt((ms % (1000 * 60)) / 1000);
      days = days ? `${days}天` : '';
      if (days == 0) {
        return hours + ':' + this.handleTime(minutes) + ':' + this.handleTime(seconds)
      }
      return days;
    },
    handleTime: function (t) {
      return t < 10 ? '0' + t : t;
    }
  }
})