<template>
    <div class="ul">
        <div class="li" @click="gotoDetails" v-if="status == 1">
            <div class="banner">
                <img :src="img(obj.Photo)" alt="">
                <div class="tip" v-if="!IsEnd">
                    {{time.day}}天 <span>{{time.hour}}</span>:<span>{{time.minite}}</span>:<span>{{time.second}}</span> {{obj.IsStart ?  '后开始' : '后截止'}}
                </div>
                <div class="tip tip2" v-if="IsEnd">
                    活动已下架
                </div>
            </div>
            <div class="bottom">
                <div class="line-one">
                    <div class="font1">{{obj.Name}}</div>
                    <div class="btn1" @click.stop="gotoDetails" v-if="!obj.IsJoin">{{obj.IsStart ? '立即查看' : obj.IsFree ? '免费参加' :  '立即参加'}}</div>
                    <div class="btn1 btn2" v-if="obj.IsJoin">已参与</div>
                    <div class="btn1 btn3" v-if="false">已中奖</div>
                    <div class="btn1 btn4" v-if="false">未中奖</div>
                </div>
                <div class="line-two">
                    <div class="left">
                        <span class="f1" v-if="!obj.IsFree">{{obj.Bonus}}</span>
                        <span class="f2" v-if="!obj.IsFree">积分</span>
                        <span class="f3" v-if="obj.Price && !obj.IsFree">￥{{obj.Price}}</span>
                    </div>
                    <div class="right">共<span>{{obj.JoinCount}}</span>人参与</div>
                </div>
            </div>
        </div>
        <div class="li" @click="gotoDetails" v-if="status != 1">
            <div class="banner">
                <img :src="img(obj.Photo)" alt="">
                <div class="tip" v-if="!IsEnd && obj.Status == 1">
                    {{time.day}}天 <span>{{time.hour}}</span>:<span>{{time.minite}}</span>:<span>{{time.second}}</span> {{ isPrize ? '后开奖' : '后截止' }}
                </div>
                <div class="tip tip2" v-if="obj.Status == 2 || obj.Status == 3">
                    {{obj.Status == 2 ?  '活动已下架' : "活动已结束，未达到开奖门槛"}}
                </div>
            </div>
            <div class="bottom">
                <div class="line-one">
                    <div class="font1">{{obj.Name}}</div>
                    <div class="btn1" @click.stop="gotoDetails" v-if="!obj.IsJoin">{{obj.IsFree ? '免费参加' : '立即参加'}}</div>
                    <div class="btn1 btn2" v-if="obj.IsJoin && obj.Status != 4">已参与</div>
                    <div class="btn1 btn3" v-if="obj.Status == 4 && obj.IsWin == 1">已中奖</div>
                    <div class="btn1 btn4" v-if="obj.Status == 4 && obj.IsWin != 1">未中奖</div>
                </div>
                <div class="line-two">
                    <div class="left">
                        <span class="f1">{{obj.Bonus}}</span>
                        <span class="f2">积分</span>
                        <span class="f3" v-if="obj.Price">￥{{obj.Price}}</span>
                    </div>
                    <div class="right">共<span>{{obj.JoinCount}}</span>人参与</div>
                </div>
            </div>
        </div>
    </div>
</template>

<script>
// import mcRule from '@/components/mc-rule/index.vue'
import scroll from '@/utils/scroll.js'

const wx = require('weixin-js-sdk')

export default {
    props: {
        obj: {
            type: Object,
            default() {
                return {}
            }
        },
        status: {
            type: Number,
            default: 1
        },
        type: {
            type: Number,
            default: 1
        },
        isPrize: {
            type: Boolean,
            default: false
        }
    },
    data() {
        return {
            PageIndex: 0,
            time: {
                day: 0,
                hour: 0,
                minite: 0,
                second: 0
            },
            IsEnd: false
        }
    },
    computed: {
      
    },
    components: {
        // mcRule,
    },

    created() {
        this.getList()
        this.updateEndTime(this.obj)
    },
    mounted() {
        // scroll.apply(this)
        // document.title = '活动列表'
    },

    methods: {
        getList() {

        },
        updateEndTime(obj) {

            var date = new Date().getTime();
            let end_time = (new Date(obj.EndTime.replace(/\-/g, '/')).getTime());

            if(end_time < date ){
                this.IsEnd = true
                return
            }

        　　var time = (date/1000); 
            end_time = end_time/1000
        　　//计算时间差并换算
        　　var lag = end_time - time;
        　　var second = Math.floor(lag % 60) < 10 ? '0' + Math.floor(lag % 60) : Math.floor(lag % 60);
        　　var minite = Math.floor((lag / 60) % 60) < 10? '0' + Math.floor((lag / 60) % 60) : Math.floor((lag / 60) % 60);
        　　var hour = Math.floor((lag / 3600) % 24) < 10? '0' + Math.floor((lag / 3600) % 24) : Math.floor((lag / 3600) % 24);
        　　var day = Math.floor((lag / 3600) / 24);

        　　//页面显示
        　　this.time = { day, hour, minite, second };

        　　//定时器
        　　this.timer = setTimeout(this.updateEndTime, 1000, obj);
        },
        gotoDetails() {
            this.routerObj = this.$route.query
            this.routerObj.id = this.obj.LotteryID
            if(this.type == 1) {
                this.routerObj.gameName = 'taskdetails'
                this.$mcv.trackEvent({ name: 'appstorerwcjhdlbclickcy', $self: this })
                this.$router.push({
                    path: '/taskdetails',
                    query: this.routerObj
                })
            }else if(this.type == 2) {
                this.routerObj.gameName = 'guessingdetails'
                this.$mcv.trackEvent({ name: 'appstorejccjhdlbclickcy', $self: this })
                this.$router.push({
                    path: '/guessingdetails',
                    query: this.routerObj
                })
            }
            
        },
        onReachBottom() {
            this.PageIndex++
            this.getList()
        }
    }
}
</script>

<style lang='scss'>
@import '@/assets/scss/task';
@import '@/assets/scss/index';
</style>