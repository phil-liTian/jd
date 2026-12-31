import * as echarts from '../components/ec-canvas/echarts'
export function baseEcFn (list = []) {
  const [xArr, dataArr] = list.reduce((res, n) => {
    res[0].push(n.time)
    res[1].push(n.value)
    return res
  }, [[],[]])
  return function (canvas, width, height, dpr) {
    const chart = echarts.init(canvas, null, {
      width: width,
      height: height,
      devicePixelRatio: dpr, // 像素
    })
    canvas.setChart(chart)
    const option = {
      color: '#F1324C',
      grid: {
        top: 30,
        bottom: 40,
        left: 40,
        right: 20,
      },
      xAxis: [
        {
          type: 'category',
          axisTick: {
            show: false,
          },
          axisPointer: {
            show: false,
          },
          data: xArr,
        },
      ],
      yAxis: [
        {
          type: 'value',
          axisLabel: {
            formatter: function (value) {
              if(value >= 100000000) {
                return `${parseFloat((value / 100000000).toFixed(2))}亿`
              }
              if(value >= 10000000) {
                return `${parseFloat((value / 10000000).toFixed(2))}千万`
              }
              if(value >= 1000000) {
                return `${parseFloat((value / 1000000).toFixed(2))}百万`
              }
              if(value >= 10000) {
                return `${parseFloat((value / 10000).toFixed(2))}万`
              }
              return value
            },
          },
        },
      ],

      series: [
        {
          symbol: 'none',
          type: 'line',
          smooth: true,
          data: dataArr,
        },
      ],
    }
    chart.setOption(option)
    return chart
  }

}


export function originEcFn (list) {
  return function (canvas, width, height, dpr) {
    const chart = echarts.init(canvas, null, {
      width: width,
      height: height,
      devicePixelRatio: dpr, // new
    })
    canvas.setChart(chart)
    const option = {
      color: ['rgb(240, 0 ,52)', 'rgb(244, 99 ,123)','rgb(250, 199 ,209)'],
      legend: {
        left: '0',
        top: 'center',
        orient: 'vertical',
        icon: 'circle',
        formatter (name) {
          return name
        },
      },
      series: [
        {
          type: 'pie',
          radius: ['55%', '70%'],
          center: ['70%', '50%'],
          label: {
            show: false,
            position: 'center',
          },
          labelLine: {
            show: false,
          },
          data: list,
        },
      ],
    }
    chart.setOption(option)
    return chart
  }

}



