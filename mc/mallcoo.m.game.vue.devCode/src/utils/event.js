import axios from './axios.js'

class McEvent {

    static eventList = []

    constructor(obj) {
        this.url = obj.url
    }

    addEvent(obj) {

        McEvent.eventList.push(obj)
        //派发上报事件
        this.dispathEvent()

    }

    dispathEvent() {
        Promise.resolve().then(() => {

            let http = axios({
                url: this.url,
                data: McEvent.eventList
            })

            McEvent.eventList.length = 0

            return http

        }).then(res => {
            console.log('上报成功！')
        })
    }
    
}

export default McEvent