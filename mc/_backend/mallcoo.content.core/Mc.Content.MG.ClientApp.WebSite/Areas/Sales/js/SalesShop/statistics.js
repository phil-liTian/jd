var statistics = function () {
    // 昨日待上报状态
    option1 = {
        graphic: {
            elements: [
               {
                   type: 'group',
                   left: 'center',
                   top: 'middle',
                   z: 2,
                   children: [
                     {
                         type: 'text',
                         zlevel: 100,
                         style: {
                             font: 'normal 16px "Microsoft YaHei", sans-serif',
                             text: '昨日收入',
                             textAlign: 'center',
                             fill: '#000',
                         },
                         //onclick: function () {
                         //    window.location.href = "/Sales/salesShop/index?t=" + Yesterday;
                         //}
                     },
                     {
                         type: 'text',
                         style: {
                             font: 'normal 12px "Microsoft YaHei", sans-serif',
                             text: '待上报',
                             textAlign: 'center',
                             fill: '#666',
                             y: 25
                         },
                         onclick: function () {
                             window.location.href = "/a/sale/Sales/salesShop/index?t=" + Yesterday + '&_platform=' + util.getQueryString('_platform');
                         }
                     }
                   ]
                   , onclick: function () {
                       window.location.href = "/a/sale/Sales/salesShop/index?t=" + Yesterday + '&_platform=' + util.getQueryString('_platform');
                   }
               },
            ]
        },
        series: [{
            type: 'pie',
            radius: ['35%', '50%'],
            center: ['50%', '50%'],
            hoverAnimation: false,
            silent: true,
            label: {
                show: false
            },
            labelLine: {
                show: false
            },
            data: [
              {
                  value: '1',
                  name: ''
              }
            ]
        }],
        color: ['#ddd']
    };

    // 昨日已上报状态
    option2 = {
        graphic: {
            elements: [
               {
                   type: 'group',
                   left: '89',
                   top: 'middle',
                   z: 2,
                   children: [
                     {
                         type: 'text',
                         zlevel: 100,
                         style: {
                             font: 'normal 16px "Microsoft YaHei", sans-serif',
                             text: '昨日收入',
                             textAlign: 'center',
                             fill: '#000'
                         },
                       
                     },
                     {
                         type: 'text',
                         style: {
                             font: 'normal 12px "Microsoft YaHei", sans-serif',
                             text: '2018-01-05',
                             textAlign: 'center',
                             fill: '#666',
                             y: 25
                         },
                        
                     }
                   ],
                   onclick: function () {
                       window.location.href = "/a/sale/Sales/salesShop/index?t=" + Yesterday + '&_platform=' + util.getQueryString('_platform');
                   }
               },

            ]
        },
        legend: {
            type: 'scroll',
            orient: 'vertical',
            selectedMode: false,
            right: 0,
            top: 5,
            bottom: 5,
            width: '100',
            textStyle: {
                color: '#999'
            },
            itemWidth: 4,
            itemHeight: 4,
            pageIconSize: [13, 13],
            pageIconColor: '#ddd',
            pageIconInactiveColor: '#aaa'
        },
        series: [{
            type: 'pie',
            hoverAnimation: false,
            silent: true,
            radius: ['35%', '50%'],
            center: ['120', '50%'],
            label: {
                show: false
            },
            labelLine: {
                show: false
            },
            data: null
        }],
        color: null, // ['#8FD6FD', '#B6CA86', '#FECA96']
    };




    var init = function () {

        Getdata();

        $("#btnUploadData").click(function () {
            window.location.href = "/a/sale/Sales/salesShop/index?_platform=" + util.getQueryString('_platform');
        });


    };
    var Getdata = function () {

        var arrColor = ['#8FD6FD', '#B6CA86', '#FECA96', "#843900", "#6950a1", "#45b97c", "#ea66a6", "#64492b", "#ffd400", "#228fbd", "#1d1626", "#f58f98", "#006c54"];

        var myCharts = echarts.init(document.getElementById('pieDraw'));
        var colors = [];
        var d = [];
        if (CashTypeData != null) {
            //如果支付类型超出14中可能有问题，可以向上面的数据中继续加一些颜色
            for (var i = 0; i < CashTypeData.length; i++) {

                d.push({ value: CashTypeData[i].IncomeAmount, name: CashTypeData[i].CashType + '\n' + '¥' + CashTypeData[i].IncomeAmount, icon: 'circle' });

                colors.push(arrColor[i]);
            }
            option2.series[0].data = d;
            option2.graphic.elements[0].children[0].style.text = "昨日收入";
            //option2.graphic.elements[0].onclick = function () {
            //    window.location.href = "/Sales/salesShop/index?t=" + Yesterday;
            //}
            option2.graphic.elements[0].children[1].style.text = Yesterday;

            option2.color = colors;
            myCharts.setOption(option2);
        }
        else {
            myCharts.setOption(option1);

        }

        setTimeout(function () {
            window.onresize = function () {
                myCharts.resize();
            }
        }, 200)

    }

    var jump = function (t) {
        window.location.href = "/a/sale/Sales/salesShop/index?t=" + t + '&_platform=' + util.getQueryString('_platform');
    }

    return {
        init: init,
        jump: jump
    };

}();