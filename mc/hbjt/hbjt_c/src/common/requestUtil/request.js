// export const HOSTURL = 'http://192.168.1.102:8080/wx/'
 export const HOSTURL = 'https://jtsy-uat.chudaoyi.com/app/wx/'
//export const HOSTURL = 'https://jtsy.chudaoyi.com/app/wx/'
// import store from '@/store/index'

export function request(obj) {
    return new Promise((resolve, reject) => {
        var method = obj.method || "POST";
        var url = HOSTURL + obj.url || "";
        var data = obj.data || {};
        var header = obj.header || {
            'content-type': 'application/json',
            'X-Litemall-Token': wx.getStorageSync('token'),
        };
        uni.request({
            url: url,
            data: data,
            method: method,
            header: header,
            success: ((res) => {
                if (res.statusCode === 200) {
                    if (res.data.errno === 0 || res.data.errno === 404 || res.data.errno === 701) {
                        resolve(res.data)
                    } else if (res.data.errno === 501) {
                        //登录过期
                        wx.removeStorageSync('userId');
                        wx.removeStorageSync('token');
                        store.commit('setLogin', false)

                        uni.login({
                            provider: 'weixin',
                            success: res => {
                                let data = {
                                    code: res.code
                                }

                                uni.request({
                                    url: HOSTURL + 'auth/login_by_weixin',
                                    data: data,
                                    method: 'POST',
                                    header: header,
                                    success: ((res) => {
                                        if (res.statusCode === 200) {
                                            if (res.data.errno === 0) {
                                                uni.setStorageSync('userId', res.data.data.userId);
                                                uni.setStorageSync('token', res.data.data.token);
                                                uni.setStorageSync('ifVip', res.data.data.user.userLevel == 1 ? true : false);
                                            } else if (res.data.errno === 404) {
                                                console.log('-------未注册-------')
                                                uni.showToast({
                                                    title: res.data.errmsg,
                                                    icon: "none"
                                                })
                                            } else {
                                                uni.showToast({
                                                    title: res.data.errmsg,
                                                    icon: "none"
                                                })
                                            }

                                        }
                                    }),
                                    fail: ((err) => {
                                    })
                                })


                            }
                        })


                    } else {
                        uni.showToast({
                            title: res.data.errmsg,
                            icon: "none"
                        })
                    }

                }
            }),
            fail: ((err) => {
                reject(err)
            })
        })
    })
}
