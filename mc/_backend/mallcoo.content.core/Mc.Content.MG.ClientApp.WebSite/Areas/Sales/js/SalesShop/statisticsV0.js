var statistics = function () {
    var option1 = {
        graphic: {
            elements: [
              {
                  type: 'text',
                  left: 'center',
                  top: '43%',
                  z: 2,
                  zlevel: 100,
                  style: {
                      font: 'normal 1.5em "Microsoft YaHei", sans-serif',
                      text: '昨日收入',
                      textAlign: 'center',
                      fill: '#000',
                  }
                  , onclick: function () {
                      window.location.href = "/a/sale/Sales/salesShop/index?t=" + Yesterday;
                  }
              },
              {
                  type: 'text',
                  left: 'center',
                  top: '53%',
                  z: 2,
                  zlevel: 100,
                  style: {
                      font: 'normal 1em "Microsoft YaHei", sans-serif',
                      text: '待上报',
                      textAlign: 'center',
                      fill: '#666',
                  },

              }
            ]
        },
        series: [{
            type: 'pie',
            radius: ['35%', '56%'],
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
    var option2 = {
        graphic: {
            elements: [
              {
                  type: 'text',
                  left: 'center',
                  top: '43%',
                  z: 2,
                  zlevel: 100,
                  style: {
                      font: 'normal 1.5em "Microsoft YaHei", sans-serif',
                      text: '',
                      textAlign: 'center',
                      fill: '#000',
                  },
                  onclick: function () { }
              },
              {
                  type: 'text',
                  left: 'center',
                  top: '53%',
                  z: 2,
                  zlevel: 100,
                  style: {
                      font: 'normal 1em "Microsoft YaHei", sans-serif',
                      text: '',
                      textAlign: 'center',
                      fill: '#666',
                  }
              }
            ]
        },
        series: [{
            type: 'pie',
            radius: ['35%', '56%'],
            hoverAnimation: false,
            silent: true,
            label: {
                padding: [0, -90],
                color: '#999',
                formatter: '{b|{b}}\n{c|¥{c}}',
                rich: {
                    b: {
                        color: '#999',
                        lineHeight: 20,
                        align: 'center'
                    },
                    c: {
                        color: '#999',
                        lineHeight: 20,
                        align: 'center'
                    }
                }
            },
            labelLine: {
                lineStyle: {
                    color: '#999',
                    width: 1,
                },
                length2: 90
            },
            data: null
        }],
        color: ['#8FD6FD', '#B6CA86', '#FECA96', 'aqua']
        //   color: ['red', 'green', 'pink','aqua']
    };


    var init = function () {

        Getdata();

        $("#btnUploadData").click(function () {
            window.location.href = "/a/sale/Sales/salesShop/index";
        });


    };
    var Getdata = function () {

        var arrColor = ['#8FD6FD', '#B6CA86', '#FECA96', "#b2d235", "#843900", "#6950a1", "#45b97c", "#ea66a6", "#64492b", "#ffd400", "#228fbd", "#1d1626", "#f58f98", "#006c54"];

        var myCharts = echarts.init(document.getElementById('pieDraw'));
        var colors = [];
        var d = [];
        if (CashTypeData != null) {
            //如果支付类型超出14中可能有问题，可以向上面的数据中继续加一些颜色
            for (var i = 0; i < CashTypeData.length; i++) {
                d.push({ value: CashTypeData[i].IncomeAmount, name: CashTypeData[i].CashType });
                colors.push(arrColor[i]);
            }
            option2.series[0].data = d;
            option2.graphic.elements[0].style.text = "昨日收入";
            option2.graphic.elements[0].onclick = function () {
                window.location.href = "/a/sale/Sales/salesShop/index?t=" + Yesterday;
            }
            option2.graphic.elements[1].style.text = Yesterday;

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
        window.location.href = "/a/sale/Sales/salesShop/index?t=" + t;
    }

    return {
        init: init,
        jump: jump
    };

}();