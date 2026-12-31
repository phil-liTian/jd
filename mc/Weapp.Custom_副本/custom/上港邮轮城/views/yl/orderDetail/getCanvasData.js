export default function ( width, height) {
  const {qrCodeUrl, barCodeUrl, detailInfo: {stShipCode,stIeFlag,voyage,stDate,nameCh,nationality,certificateType,cardNo,mobile,roomNo,stShipType}} = this.data
  const bg = {
    type: 'image',
    // 2 始发港  1是到达港
    url: +stIeFlag === 2 ? 'https://i1.mallcoo.cn/sp_mall/74h9ia9f-d8c3-47b5-b449-fa8467970806.png' : 'https://i1.mallcoo.cn/sp_mall/7ah2if67-24e1-4f3d-8553-5288fab635b0.png',
    x: 0,
    y: 0,
    style: {
      width,
      height,
    },
  }
  /* 二维码 */
  const qrCode = {
    type: 'image',
    url: qrCodeUrl,
    x: 117.5,
    y: 223,
    style: {
      width: 140,
      height: 140,
    },
  }
  const barCode = {
    type: 'image',
    url: barCodeUrl,
    x: 140,
    y: 638,
    style: {
      width: 207,
      height: 44,
    },
  }
  const infoImg = {
    type: 'image',
    // 1 国内 2国际
    url: +stShipType === 1 ? 'https://i1.mallcoo.cn/sp_mall/7bh2h8b2-3db8-431c-ac20-ea79e9bae36b.png' : 'https://i1.mallcoo.cn/sp_mall/78h3hb2d-b771-4dee-bcf0-e092468eaf8d.png',
    x: 24,
    y: 758,
    style: {
      width: 327,
      height: 255,
    },
  }
  const setTexts = function (list) {
    return list.map(({text, x, y, color, fontSize, lineHeight}) => ({
      type: 'text',
      text,
      x,
      y,
      style: {
        lineClamp: 1,
        width: 200,
        height: 13,
        fontSize: fontSize || 13,
        lineHeight: lineHeight || 13,
        color: color || '#222',
        fontWeight: 'bold',
        // fontFamily: 'Arial, sans-serif',
      },
    }))
  }
  return {
    list: [bg, qrCode, barCode, infoImg, ...setTexts([
      // {text: stShipCode, x: 24, y: 531 },{text: stIePort, x: 123, y: 531 },{text: stDate, x: 242, y: 531 },
      {text: stShipCode, x: 24, y: 475 }, {text: voyage, x: 242, y: 475},
      {text: '上海港国际客运中心', x: 24, y: 520 },{text: stDate, x: 242, y: 520 },
      {text: nameCh, x: 24, y: 565 },{text: nationality, x: 120, y: 565 },{text: mobile, x: 242, y: 565 },
      {text: certificateType, x: 24, y: 610 },{text: cardNo, x: 242, y: 610 },
      {text: roomNo, x: 24, y: 650, color: '#6E47B8', fontSize: 26, lineHeight: 26 },
    ])],
  }
}
