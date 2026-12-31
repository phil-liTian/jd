import common from '../common';
Component({
    behaviors: [],
    properties: {
        mGranularity: {
            type: Number,
            value: 15,
        },
        minAheadMins: {
            type: Number,
            value: 0,
        },
        maxAheadMins: {
            type: Number,
            value: 0,
        },
    },
    data: {
        hours: [],
        minutes: [],
        _isHidden: true,
        timeValue: [],
        day: '',
        startTime: 0,
        endTime: 0,
    },
    lifetimes: {
        created() {
        },
        attached() {
        },
        moved() {
        },
        detached() {
        },
    },
    methods: {
        _bindChange(e) {
            // let timeIs = e.detail.value
            // const date = `${this.data.day} ${this.data.hours[timeIs[0]]}:${this.data.minutes[timeIs[1]]}:00`
            // // 禁止选择小于当前时间
            // if(this.data.startTime > Date.parse(date) || Date.parse(date) > this.data.endTime) {
            //   this.setData({
            //     timeValue: this.data.timeValue,
            //   })
            //   return
            // }
            let timeIs = e.detail.value;
            const oM = this.data.minutes[this.data.timeValue[1]];
            if (timeIs[0] !== this.data.timeValue[0])
                this.setMinutes(this.data.hours[timeIs[0]]);
            const nM = this.data.minutes[timeIs[1]];
            if (oM !== nM && timeIs[0] !== this.data.timeValue[0])
                timeIs[1] = 0; // 如果小时改变，且分钟数据不相同，则重置分钟为第一条选中
            this.setData({
                timeValue: timeIs,
            });
        },
        showMultiDropDown(time) {
            this._initPicker(time);
        },
        //禁止页面滚动
        _stopPageScroll() {
            return;
        },
        //确认
        _confirmTap() {
            this.setData({
                _isHidden: true,
            });
            this.triggerEvent('multiDropdownPicker', `${this.data.day} ${this.data.hours[this.data.timeValue[0]]}:${this.data.minutes[this.data.timeValue[1]]}:00`);
        },
        //取消
        _cancelTap() {
            this.setData({
                _isHidden: true,
            });
        },
        /**
         * @description 根据范围设置小时
         */
        setHours() {
            const startH = (new Date(this.data.startTime)).getHours(), endH = (new Date(this.data.endTime)).getHours();
            let hours = [];
            console.log(startH, endH);
            for (let i = startH; i <= endH; i++) {
                if (this.setMinutes(this.completionTime(i), true))
                    hours.push(this.completionTime(i));
            }
            this.setData({
                hours,
            });
        },
        /**
         * @description 根据小时设置分钟
         * @param h
         */
        setMinutes(h, getLength = false) {
            if (!h)
                h = this.data.hours[0];
            let minutes = [];
            let ms = Array.from(Array(4), (v, k) => this.completionTime(k * this.properties.mGranularity));
            ms.forEach(m => {
                const date = `${this.data.day} ${h}:${m}:00`;
                if (this.data.startTime <= Date.parse(date) && Date.parse(date) <= this.data.endTime) {
                    minutes.push(m);
                }
            });
            console.log(h, minutes);
            if (getLength)
                return minutes.length;
            this.setData({
                minutes,
            });
        },
        setSETime() {
            const date = new Date();
            const day = common.dateFormat(date, 'yyyy/MM/dd');
            let startTime = +date, endTime = Date.parse(`${day} 23:45:00`);
            if (this.properties.minAheadMins) {
                startTime += this.properties.minAheadMins * 60 * 1000;
                // 起始时间大于当天可预约最后一个时间段
                console.log(new Date(startTime), new Date(endTime));
                if (startTime > endTime) {
                    common.showToast('当天无可预约时间');
                    return false;
                }
            }
            if (this.properties.maxAheadMins) {
                const eTime = +date + this.properties.maxAheadMins * 60 * 1000; // 构造后截至时间
                endTime = eTime > endTime ? endTime : eTime;
            }
            this.setData({
                startTime,
                endTime,
                day,
            });
            return true;
        },
        _initPicker(time = '') {
            if (!this.setSETime())
                return; // 设置可选时间段
            this.setHours(); // 设置可选小时
            if (!this.data.hours.length) {
                common.showToast('当天无可预约时间');
                return false;
            }
            let date;
            // 处理当前选中的时间
            if (time && Date.parse(time) > this.data.startTime && Date.parse(time) < this.data.endTime)
                date = new Date(Date.parse(time));
            else
                date = new Date(this.data.startTime);
            let m = date.getMinutes(), h = date.getHours();
            const cl = Math.ceil(m / this.properties.mGranularity);
            if (cl === 4) {
                h = h + 1;
                m = '00';
                // 超过23：45处理
                if (h === 24) {
                    h = 23;
                    m = '45';
                }
            }
            else {
                m = cl * this.properties.mGranularity;
            }
            // 处理小时分钟格式
            h = this.completionTime(h);
            m = this.completionTime(m);
            this.setMinutes(this.data.hours.includes(h) ? h : this.data.hours[0]); // 设置选中h的分钟
            this.setData({
                timeValue: [this.data.hours.indexOf(h) < 0 ? 0 : this.data.hours.indexOf(h), this.data.minutes.indexOf(m) < 0 ? 0 : this.data.minutes.indexOf(m)],
            });
            this.setData({
                _isHidden: false
            });
        },
        completionTime(v) {
            return v.toString().length === 1 ? `0${v}` : v.toString();
        },
    },
    ready() {
        this.setData({
            hours: Array.from(Array(24), (v, k) => this.completionTime(k)),
            minutes: Array.from(Array(4), (v, k) => this.completionTime(k * this.properties.mGranularity)),
        });
    },
});
