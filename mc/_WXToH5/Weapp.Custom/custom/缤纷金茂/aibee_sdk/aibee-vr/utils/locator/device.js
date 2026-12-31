const devices = [
    {
      manufacturer: "Xiaomi",
      market_name: "Redmi 6 Pro",
      model: "Redmi 6 Pro",
    },
    {
      manufacturer: "Samsung",
      market_name: "Galaxy S9",
      model: "SM-G9600",
    },
    {
      manufacturer: "Huawei",
      market_name: "HUAWEI P30",
      model: "ELE-AL00",
    },
    {
      manufacturer: "Xiaomi",
      market_name: "MI 9 SE",
      model: "MI 9 SE",
    },
    {
      manufacturer: "Oppo",
      market_name: "Oppo R17",
      model: "PBEM00",
    },
    {
      manufacturer: "Oppo",
      market_name: "Oppo R9sk",
      model: "OPPO R9sk",
    },
    {
      manufacturer: "Huawei",
      market_name: "Honor 8X",
      model: "JSN-AL00a",
    },
    {
      manufacturer: "Xiaomi",
      market_name: "MI6",
      model: "MI 6",
    },
    {
      manufacturer: "Oppo",
      market_name: "Oppo Reno",
      model: "PCAM00",
    },
    {
      manufacturer: "OnePlus",
      market_name: "OnePlus 7",
      model: "GM1905",
    },
    {
      manufacturer: "Oppo",
      market_name: "Oppo A57",
      model: "OPPO A57",
    },
    {
      manufacturer: "OnePlus",
      market_name: "OnePlus 3",
      model: "ONEPLUS A3000",
    },
    {
      manufacturer: "Oppo",
      market_name: "Oppo R15",
      model: "PACM00",
    },
    {
      manufacturer: "Samsung",
      market_name: "Galaxy S7",
      model: "SM-G9300",
    },
    {
      manufacturer: "Huawei",
      market_name: "P8 Lite",
      model: "HUAWEI ALE-CL00",
    },
    {
      manufacturer: "Huawei",
      market_name: "Honor 8C",
      model: "BKK-AL10",
    },
    {
      manufacturer: "Huawei",
      market_name: "Honor V9",
      model: "DUK-AL20",
    },
    {
      manufacturer: "Samsung",
      market_name: "Galaxy A5",
      model: "SM-A5000",
    },
    {
      manufacturer: "Xiaomi",
      market_name: "HM Note 2",
      model: "Redmi Note 2",
    },
    {
      manufacturer: "Oppo",
      market_name: "Oppo A37",
      model: "OPPO A37m",
    },
  
    {
      manufacturer: "Apple",
      market_name: "iPhone 6s Plus",
      model: "iPhone 6s Plus<iPhone8,2>",
    },
    {
      manufacturer: "Apple",
      market_name: "iPhone 8",
      model: "iPhone 8 (GSM+CDMA)<iPhone10,1>",
    },
    {
      manufacturer: "Apple",
      market_name: "iPhone 8 Plus",
      model: "iPhone 8 Plus (GSM+CDMA)<iPhone10,2>",
    },
    {
      manufacturer: "Apple",
      market_name: "iPhone X",
      model: "iPhone X (GSM+CDMA)<iPhone10,3>",
    },
    {
      manufacturer: "Apple",
      market_name: "iPhone 11 Pro",
      model: "iPhone 11 Pro<iPhone12,3>",
    },
    {
      manufacturer: "Apple",
      market_name: "iPhone XS Max",
      model: "iPhone XS Max China-exclusive<iPhone11,6>",
    },
  ];
  
  function getCellphoneMarketName(model) {
    for (let device of devices) {
      if (device.model === model) {
        let name = device.market_name.replace(/\s+/g, "");
        if (name) {
          return name;
        }
      }
    }
    const reg = /^([^_\-<(\[{$]*)(.*)$/;
    return model.replace(reg, "$1").replace(/\s+/g, "");
  }
  
  module.exports = {
    getCellphoneMarketName,
  };
  